using Google.Protobuf;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Mirror
{
    public class NetRespMsg<T> where T : IMessage<T>, new()
    {
        public int Ret { get; set; }
        public T Data { get; set; }
    }

    // message packing all in one place, instead of constructing headers in all
    // kinds of different places
    //
    // MsgType        (4 bytes)
    // ContentLength  (4 bytes)
    // RetCode        (4 bytes)
    // Content        (ContentSize bytes)
    public static class NetworkMessages
    {
        // size of message id header in bytes
        public const int IdSize = sizeof(int);

        // max message content size (without header) calculation for convenience
        // -> Transport.GetMaxPacketSize is the raw maximum
        // -> Every message gets serialized into <<id, content>>
        // -> Every serialized message get put into a batch with a header
        public static int MaxContentSize
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => Transport.active.GetMaxPacketSize()
                - IdSize
                - Batcher.HeaderSize;
        }

        internal static Action<int> RetCodeHandler;

        // automated message id from type hash.
        // platform independent via stable hashcode.
        // => convenient so we don't need to track messageIds across projects
        // => addons can work with each other without knowing their ids before
        // => 2 bytes is enough to avoid collisions.
        //    registering a messageId twice will log a warning anyway.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ushort GetId<T>() where T : struct, NetworkMessage =>
            (ushort)(typeof(T).FullName.GetStableHashCode());

        #region  Pack

        // pack message before sending
        // -> NetworkWriter passed as arg so that we can use .ToArraySegment
        //    and do an allocation free send before recycling it.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Pack<T>(T message, NetworkWriter writer)
            where T : struct, NetworkMessage
        {
            writer.WriteUShort(GetId<T>());
            writer.Write(message);
        }

        public static void Pack<T>(int protoId, T message, NetworkWriter writer)
            where T : IMessage<T>, new()
        {
            var msgBytes = message.ToByteArray();
            // proto Id
            writer.WriteBlittable(protoId);
            // value length
            writer.WriteBlittable(msgBytes.Length);
            // ret code(default 0)
            writer.WriteBlittable(0);
            // value
            writer.WriteBytes(msgBytes, 0, msgBytes.Length);
        }

        #endregion

        #region Unpack

        [Obsolete("Unpack was renamed to UnpackId for consistency with GetId etc.")] // 2022-09-25
        public static bool Unpack(NetworkReader reader, out ushort messageId) =>
            UnpackId(reader, out messageId);

        // read only the message id.
        // common function in case we ever change the header size.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool UnpackId(NetworkReader reader, out ushort messageId)
        {
            // read message type
            try
            {
                messageId = reader.ReadUShort();
                return true;
            }
            catch (System.IO.EndOfStreamException)
            {
                messageId = 0;
                return false;
            }
        }

        public static bool UnpackProtoId(NetworkReader reader, out int protoId)
        {
            try
            {
                protoId = reader.ReadBlittable<int>();
                return true;
            }
            catch (System.IO.EndOfStreamException)
            {
                protoId = -1;
                return false;
            }
        }

        #endregion

        #region  WrapHandler

        // version for handlers with channelId
        // inline! only exists for 20-30 messages and they call it all the time.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static NetworkMessageDelegate WrapHandler<T, C>(Action<C, NetRespMsg<T>, int> handler, bool requireAuthentication)
            where T : IMessage<T>, new()
            where C : NetworkConnection
            => (conn, reader, channelId) =>
            {
                // protect against DOS attacks if attackers try to send invalid
                // data packets to crash the server/client. there are a thousand
                // ways to cause an exception in data handling:
                // - invalid headers
                // - invalid message ids
                // - invalid data causing exceptions
                // - negative ReadBytesAndSize prefixes
                // - invalid utf8 strings
                // - etc.
                //
                // let's catch them all and then disconnect that connection to avoid
                // further attacks.
                T message = default;
                int retCode = 0;
                // record start position for NetworkDiagnostics because reader might contain multiple messages if using batching
                int startPos = reader.Position;
                try
                {
                    // FIXME: 之后看看需不需要客户端本地做一次鉴权
                    //if (requireAuthentication && !conn.isAuthenticated)
                    //{
                    //    // message requires authentication, but the connection was not authenticated
                    //    Debug.LogWarning($"Closing connection: {conn}. Received message {typeof(T)} that required authentication, but the user has not authenticated yet");
                    //    conn.Disconnect();
                    //    return;
                    //}

                    //Debug.Log($"ConnectionRecv {conn} msgType:{typeof(T)} content:{BitConverter.ToString(reader.buffer.Array, reader.buffer.Offset, reader.buffer.Count)}");

                    // if it is a value type, just use default(T)
                    // otherwise allocate a new instance
                    // PS: protoId 获取msg handler之前就已经读取过了
                    var size = reader.ReadBlittable<int>();
                    retCode = reader.ReadBlittable<int>();
                    message = reader.Read<T>(size);
                }
                catch (Exception exception)
                {
                    Debug.LogError($"Closed connection: {conn}. This can happen if the other side accidentally (or an attacker intentionally) sent invalid data. Reason: {exception}");
                    conn.Disconnect();
                    return;
                }
                finally
                {
                    int endPos = reader.Position;
                    // TODO: Figure out the correct channel
                    //NetworkDiagnostics.OnReceive(message, channelId, endPos - startPos);
                }

                // user handler exception should not stop the whole server
                try
                {
                    if (retCode != 1)
                    {
                        RetCodeHandler?.Invoke(retCode);
                    }
                    else
                    {
                        handler((C)conn, new NetRespMsg<T> { Ret = retCode, Data = message }, channelId);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"Disconnecting connId={conn.connectionId} to prevent exploits from an Exception in MessageHandler: {e.GetType().Name} {e.Message}\n{e.StackTrace}");
                    
                    // 业务层的报错会导致直接断开连接, 影响太大先关掉断开连接的逻辑
                    //conn.Disconnect();
                }
            };

        // version for handlers without channelId
        // TODO obsolete this some day to always use the channelId version.
        //      all handlers in this version are wrapped with 1 extra action.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static NetworkMessageDelegate WrapHandler<T, C>(Action<C, NetRespMsg<T>> handler, bool requireAuthentication)
            where T : IMessage<T>, new()
            where C : NetworkConnection
        {
            // wrap action as channelId version, call original
            void Wrapped(C conn, NetRespMsg<T> msg, int _) => handler(conn, msg);
            return WrapHandler((Action<C, NetRespMsg<T>, int>)Wrapped, requireAuthentication);
        }

        #endregion
    }
}
