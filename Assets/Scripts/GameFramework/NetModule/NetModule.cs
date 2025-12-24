// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 网络模块
// @Date: 2024-2-2
// ==================================================

using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Enums;
using GameFramework.Data;
using GameFramework.Event;
using GameFramework.GameCore;
using GameFramework.Save;
using GameFramework.Utils;
using Gameplay.Common;
using Google.Protobuf;
using Mirror;
using Ret;
using UnityEngine;
using UnityEngine.Networking;

namespace GameFramework.Net
{
    [Serializable]
    public class HttpRespJsonVO
    {
        public int Ret;
        public HttpRespDataJsonVO Data;
    }

    [Serializable]
    public class HttpRespDataJsonVO
    {
        public ulong PlatID;
        public string PlatToken;
        public string GateAddr;
        public string GateToken;
        public int LoginType;
        public string PhoneToken;
        public string RefreshToken;
    }

    /// <summary>
    /// 网络模块
    /// </summary>
    public class NetModule : GameModule
    {
        #region Attributes

        public bool IsConnecting => NetworkClient.isConnecting;
        public bool IsConnected => NetworkClient.isConnected;
        public bool IsReconnecting { get; private set; }
        public bool IsAuthenticated { get; private set; }

        private const float RECONNECT_INTERVAL = 5;
        private const float RECONNECT_TIMEOUT = 10;
        private const int MAX_RECONNECT_COUNT = 5;

        private bool _enableReconnect;
        private bool _isQuitting;
        private CancellationTokenSource _cts;
        private INetServie[] _netServices;

        #endregion

        #region Public Methods

        public void Init()
        {
            NetworkClient.OnConnectedEvent += OnConnected;
            NetworkClient.OnDisconnectedEvent += OnDisconnected;
            NetworkClient.RegisterReturnCodeHandler(RetCodeUtil.HandleRetCode);

            _enableReconnect = false;
            _isQuitting = false;
            _cts = new CancellationTokenSource();

            _netServices = new INetServie[]
            {
                new HeartbeatService(this),
            };
            foreach (var service in _netServices)
            {
                service.Init();
            }
        }

        public override void OnUpdate()
        {
            if (!_netServices.IsNullOrEmpty())
            {
                foreach (var service in _netServices)
                {
                    service.OnUpdate();
                }
            }
        }

        public override void OnPause()
        {
            if (!_netServices.IsNullOrEmpty())
            {
                foreach (var service in _netServices)
                {
                    service.OnPause();
                }
            }
        }

        public override void Shutdown()
        {
            _isQuitting = true;
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
        }

        public async void Send<T>(MsgID protoId, T message)
            where T : IMessage<T>, new()
        {
            if (_enableReconnect) //登录过，检查连接是否断开，断开则重连
            {
                await TryReconnect();
            }

            Log.Debug($"send net msg, protoId:{protoId}, message:{message}", LogTag.Net);
            NetworkClient.Send((int)protoId, message);
        }

        public async UniTask<NetRespMsg<RESP>> SendAsync<REQ, RESP>(MsgID protoId, REQ message)
            where REQ : IMessage<REQ>, new()
            where RESP : IMessage<RESP>, new()
        {
            try
            {
                bool isReceived = false;
                NetRespMsg<RESP> ret = null;

                void RespHandler(NetRespMsg<RESP> resp)
                {
                    isReceived = true;
                    ret = resp;
                }

                RegisterHandler<RESP>(protoId, RespHandler);
                Send(protoId, message);
                await UniTask.WaitUntil(() => isReceived, cancellationToken: _cts.Token);
                UnregisterHandler<RESP>(protoId, RespHandler);
                return ret;
            }
            catch (OperationCanceledException)
            {
                return null;
            }
        }

        public void RegisterHandler<T>(MsgID protoId, Action<NetRespMsg<T>> handler)
            where T : IMessage<T>, new()
        {
            NetworkClient.RegisterHandler((int)protoId, handler);
        }

        public void UnregisterHandler<T>(MsgID protoId, Action<NetRespMsg<T>> handler)
            where T : IMessage<T>, new()
        {
            NetworkClient.UnregisterHandler((int)protoId, handler);
        }

        public void SetAuthenticated(bool isAuthenticated)
        {
            IsAuthenticated = isAuthenticated;
        }

        public async UniTask BeginTcpConnect()
        {
            var gateAddr = await RequestServerAlloc();
            if (gateAddr == string.Empty)
            {
                Log.Error("RequestServerAlloc Failed, gateAddr is Empty", LogTag.Net);
                Game.UI.OpenMsgPopup("网络异常, 请稍后重试");
                return;
            }

            var ipPort = gateAddr.Split(':');
            Log.Debug($"Connect Gateway: {ipPort[0]}:{ipPort[1]}", LogTag.Net);
            await RequestConnectGateway(ipPort[0], ushort.Parse(ipPort[1]));
            _enableReconnect = true;
        }

        #endregion

        #region Private Methods

        private void OnConnected()
        {
            Log.Debug("OnConnected", LogColor.Green, LogTag.Net);

            IsReconnecting = false;
            Game.Event.Publish(EventEnum.OnConnected);
        }

        private void OnDisconnected()
        {
            Log.Error("OnDisconnected", LogTag.Net);

            IsAuthenticated = false;
            Game.Event.Publish(EventEnum.OnDisconnected);
        }

        private async UniTask<string> RequestServerAlloc()
        {
            var url = Const.LoginServerDomain + "/server/alloc";
            using (var request = UnityWebRequest.PostWwwForm(url, string.Empty))
            {
                await request.SendWebRequest();

                if (request.error != null)
                {
                    Log.Error(request.error);
                    return string.Empty;
                }

                Log.Debug($"RequestServerAlloc Resp: {request.downloadHandler.text}", LogTag.Net);

                var resp = JsonHelper.FromJson<HttpRespJsonVO>(request.downloadHandler.text);
                if (resp.Ret != (int)RET.Success)
                {
                    Log.Error($"request server alloc failed|ret:{resp.Ret}");
                    return string.Empty;
                }

                return resp.Data.GateAddr;
            }
        }

        private async UniTask RequestConnectGateway(string ip, ushort port)
        {
            NetworkManager.singleton.networkAddress = ip;
            (NetworkManager.singleton.transport as TelepathyTransport).port = port;
            NetworkManager.singleton.StartClient();
            await UniTask.WaitUntil(() => NetworkClient.isConnected, cancellationToken: _cts.Token);
        }

        private bool CheckReconnect()
        {
            if (IsConnecting || IsConnected || IsReconnecting)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 尝试重连
        /// 网络异常有多方面原因, 1.心跳包超时 2.网络连接断开
        /// </summary>
        private async UniTask TryReconnect()
        {
            if (!CheckReconnect() || _isQuitting)
            {
                return;
            }

            IsReconnecting = true;

            try
            {
                await ReconnectInternal();
            }
            catch (OperationCanceledException)
            {
                // 异步取消, 不做处理
                Log.Error("Reconnect Canceled", LogTag.Net);
            }
            catch (Exception e)
            {
                if (_isQuitting)
                {
                    return;
                }

                Log.Error($"Reconnect Exception: {e}", LogTag.Net);
            }
            finally
            {
                IsReconnecting = false;
            }
        }

        private async UniTask ReconnectInternal()
        {
            bool reconnectFailed = false;
            string failedReason = string.Empty;
            int reconnectCount = 0;
            var loginCtrl = Game.Data.GetCtrl<LoginCtrl>();

            while (!IsConnected)
            {
                if (_isQuitting)
                {
                    break;
                }

                float lastReconnectTime = Time.time;
                reconnectCount++;
                Log.Debug($"Try Reconnect: 第[{reconnectCount}]次", LogColor.Green, LogTag.Net);

                if (reconnectCount > MAX_RECONNECT_COUNT)
                {
                    reconnectFailed = true;
                    failedReason = "Reconnect Count Exceed";
                    break;
                }

                // 简单处理，重新走连接流程。因为登录过，所以有token，直接用token登录
                // token有可能在重连的过程中刚好过期，这个时候需要退出重新登录
                var localToken = Game.Save.GetString(SaveKey.LocalLoginToken, "", false);
                var userStr = Game.Save.GetString(SaveKey.LoginUserID, "", false);
                var userID = ulong.Parse(userStr);
                await loginCtrl.LoginWithToken(userID, localToken);

                while (Time.time - lastReconnectTime < RECONNECT_TIMEOUT)
                {
                    Log.Debug($"Reconnecting...", LogColor.Green, LogTag.Net);
                    if (IsConnected)
                    {
                        break;
                    }

                    await UniTask.Delay(TimeSpan.FromSeconds(1), cancellationToken: _cts.Token);
                }
            }

            if (reconnectFailed)
            {
                Log.Error($"Reconnect Failed, {failedReason}", LogTag.Net);
            }
            else
            {
                Log.Debug("Reconnect Succeed", LogColor.Green, LogTag.Net);
            }
        }

        #endregion
    }
}