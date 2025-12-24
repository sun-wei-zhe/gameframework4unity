// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 事件模块
// @Date: 2022-11-29
// ==================================================

using System;
using System.Collections.Generic;
using GameFramework.GameCore;
using GameFramework.Utils;

namespace GameFramework.Event
{
    public class EventModule : GameModule
    {
        #region NoParam Message

        private Dictionary<string, Delegate> _messageHandlers = new Dictionary<string, Delegate>();
        public delegate void NoParamMessageHandler();

        /// <summary>
        /// 监听一个无参数的消息
        /// </summary>
        /// <param name="eventEnum">要监听的消息枚举</param>
        /// <param name="onNotifyHandler">消息触发时的回调</param>
        public void Subscribe(EventEnum eventEnum, NoParamMessageHandler onNotifyHandler)
        {
            var messageTopic = eventEnum.ToString();
            var handlers = _messageHandlers.ContainsKey(messageTopic) ? _messageHandlers[messageTopic] : null;
#if DEBUG
            if (handlers != null && !(handlers is NoParamMessageHandler))
                Log.Error($"args published by message topic [{messageTopic}] changed! now it's bound to a no param message handler!");
#endif
            _messageHandlers[messageTopic] = Delegate.Combine(handlers, onNotifyHandler) as NoParamMessageHandler;
        }

        /// <summary>
        /// 取消监听一个无参数的消息
        /// </summary>
        /// <param name="eventEnum">要取消监听的消息枚举</param>
        /// <param name="onNotifyHandler">要移除的回调</param>
        public void Unsubscribe(EventEnum eventEnum, NoParamMessageHandler onNotifyHandler)
        {
            var messageTopic = eventEnum.ToString();
            if (_messageHandlers.TryGetValue(messageTopic, out var handlers))
            {
                var newHandlers = Delegate.Remove(handlers, onNotifyHandler);
                _messageHandlers[messageTopic] = newHandlers;
            }
        }

        /// <summary>
        /// 发送一个无参数的消息
        /// </summary>
        /// <param name="eventEnum">要发送的消息的名称</param>
        public void Publish(EventEnum eventEnum)
        {
            var messageTopic = eventEnum.ToString();
            var handlers = _messageHandlers.ContainsKey(messageTopic) ? _messageHandlers[messageTopic] as NoParamMessageHandler : null;
            handlers?.DynamicInvoke();
        }

        #endregion

        #region OneParma Message

        public delegate void OneParamMessageHandler<T>(T param);

        /// <summary>
        /// 监听一个传出一个参数的消息
        /// </summary>
        /// <typeparam name="T">传出参数的类型</typeparam>
        /// <param name="eventEnum">要监听的消息枚举</param>
        /// <param name="onNotifyHandler">消息触发时的回调</param>
        public void Subscribe<T>(EventEnum eventEnum, OneParamMessageHandler<T> onNotifyHandler)
        {
            var messageTopic = eventEnum.ToString();
            Delegate handlers = _messageHandlers.ContainsKey(messageTopic) ? _messageHandlers[messageTopic] : null;
#if DEBUG
            if (handlers != null && !(handlers is OneParamMessageHandler<T>)) throw new TypeAccessException(string.Format("message topic {0} does not publish current type variables: {1}", messageTopic, typeof(T)));
#endif
            _messageHandlers[messageTopic] = Delegate.Combine(handlers, onNotifyHandler);
        }

        /// <summary>
        /// 取消监听一个传出一个参数的消息
        /// </summary>
        /// <typeparam name="T">传出参数的类型</typeparam>
        /// <param name="eventEnum">要取消监听的消息枚举</param>
        /// <param name="onNotifyHandler">取消监听的回调</param>
        public void Unsubscribe<T>(EventEnum eventEnum, OneParamMessageHandler<T> onNotifyHandler)
        {
            var messageTopic = eventEnum.ToString();
            if (_messageHandlers.TryGetValue(messageTopic, out var handlers))
            {
                var newHandlers = Delegate.Remove(handlers, onNotifyHandler);
                _messageHandlers[messageTopic] = newHandlers;
            }
        }

        /// <summary>
        /// 取消该消息的所有监听
        /// </summary>
        /// <param name="eventEnum"></param>
        public void Unsubscribe(EventEnum eventEnum)
        {
            var messageTopic = eventEnum.ToString();
            _messageHandlers.Remove(messageTopic);
        }

        /// <summary>
        /// 发送一个传出一个参数的消息
        /// </summary>
        /// <typeparam name="T">传出参数的类型</typeparam>
        /// <param name="eventEnum">要发送的消息名称</param>
        /// <param name="param">传出的参数</param>
        public void Publish<T>(EventEnum eventEnum, T param)
        {
            var messageTopic = eventEnum.ToString();
            var handlers = _messageHandlers.ContainsKey(messageTopic) ? _messageHandlers[messageTopic] as OneParamMessageHandler<T> : null;
            handlers?.DynamicInvoke(param);
        }

        #endregion

        #region TwoParams Message

        public delegate void TwoParamMessageHandler<T1, T2>(T1 param1, T2 param2);

        /// <summary>
        /// 监听一个传出两个参数的消息
        /// </summary>
        /// <typeparam name="T1">传出的第一个参数的类型</typeparam>
        /// <typeparam name="T2">传出的第二个参数的类型</typeparam>
        /// <param name="eventEnum">要监听的消息枚举</param>
        /// <param name="onNotifyHandler">消息被传出时要执行的回调</param>
        public void Subscribe<T1, T2>(EventEnum eventEnum, TwoParamMessageHandler<T1, T2> onNotifyHandler)
        {
            var messageTopic = eventEnum.ToString();
            Delegate handlers = _messageHandlers.ContainsKey(messageTopic) ? _messageHandlers[messageTopic] : null;
#if DEBUG
            if (handlers != null && !(handlers is TwoParamMessageHandler<T1, T2>)) throw new TypeAccessException(string.Format("message topic {0} does not publish current type variables: {1}, {2}", messageTopic, typeof(T1), typeof(T2)));
#endif
            _messageHandlers[messageTopic] = Delegate.Combine(handlers, onNotifyHandler) as TwoParamMessageHandler<T1, T2>;
        }
        
        /// <summary>
        /// 取消监听一个传出两个参数的消息
        /// </summary>
        /// <typeparam name="T1">传出的第一个参数的类型</typeparam>
        /// <typeparam name="T2">传出的第二个参数的类型</typeparam>
        /// <param name="eventEnum">要取消要监听的消息枚举</param>
        /// <param name="onNotifyHandler">要取消监听的回调</param>
        public void Unsubscribe<T1, T2>(EventEnum eventEnum, TwoParamMessageHandler<T1, T2> onNotifyHandler)
        {
            var messageTopic = eventEnum.ToString();
            if (_messageHandlers.TryGetValue(messageTopic, out var handlers))
            {
                var newHandlers = Delegate.Remove(handlers, onNotifyHandler);
                _messageHandlers[messageTopic] = newHandlers;
            }
        }

        /// <summary>
        /// 发送一个有两个传出参数的消息
        /// </summary>
        /// <typeparam name="T1">传出的第一个参数的类型</typeparam>
        /// <typeparam name="T2">传出的第二个参数的类型</typeparam>
        /// <param name="eventEnum">要传出的消息名称</param>
        /// <param name="param1">传出的第一个参数</param>
        /// <param name="param2">传出的第二个参数</param>
        public void Publish<T1, T2>(EventEnum eventEnum, T1 param1, T2 param2)
        {
            var messageTopic = eventEnum.ToString();
            var handlers = _messageHandlers.ContainsKey(messageTopic) ? _messageHandlers[messageTopic] as TwoParamMessageHandler<T1, T2> : null;
            handlers?.DynamicInvoke(param1, param2);
        }

        #endregion

        #region ThreeParams Message

        public delegate void ThreeParamMessageHandler<T1, T2, T3>(T1 param1, T2 param2, T3 param3);

        /// <summary>
        /// 监听一个传出三个参数的消息
        /// </summary>
        /// <typeparam name="T1">传出的第一个参数的类型</typeparam>
        /// <typeparam name="T2">传出的第二个参数的类型</typeparam>
        /// <typeparam name="T3">传出的第三个参数的类型</typeparam>
        /// <param name="eventEnum">要监听的消息枚举</param>
        /// <param name="onNotifyHandler">消息传出时, 要执行的回调</param>
        public void Subscribe<T1, T2, T3>(EventEnum eventEnum, ThreeParamMessageHandler<T1, T2, T3> onNotifyHandler)
        {
            var messageTopic = eventEnum.ToString();
            Delegate handlers = _messageHandlers.ContainsKey(messageTopic) ? _messageHandlers[messageTopic] : null;
#if DEBUG
            if (handlers != null && !(handlers is ThreeParamMessageHandler<T1, T2, T3>)) throw new TypeAccessException(string.Format("message topic {0} does not publish current type variables: {1}, {2}, {3}", messageTopic, typeof(T1), typeof(T2), typeof(T3)));
#endif
            _messageHandlers[messageTopic] = Delegate.Combine(handlers, onNotifyHandler) as ThreeParamMessageHandler<T1, T2, T3>;
        }

        /// <summary>
        /// 取消监听一个传出三个参数的消息
        /// </summary>
        /// <typeparam name="T1">传出的第一个参数的类型</typeparam>
        /// <typeparam name="T2">传出的第二个参数的类型</typeparam>
        /// <typeparam name="T3">传出的第三个参数的类型</typeparam>
        /// <param name="eventEnum">要取消监听的消息枚举</param>
        /// <param name="onNotifyHandler">要移除的回调</param>
        public void Unsubscribe<T1, T2, T3>(EventEnum eventEnum, ThreeParamMessageHandler<T1, T2, T3> onNotifyHandler)
        {
            var messageTopic = eventEnum.ToString();
            if (_messageHandlers.TryGetValue(messageTopic, out var handlers))
            {
                var newHandlers = Delegate.Remove(handlers, onNotifyHandler);
                _messageHandlers[messageTopic] = newHandlers;
            }
        }

        /// <summary>
        /// 发送一个传出三个参数的消息
        /// </summary>
        /// <typeparam name="T1">要传出的第一个参数的类型</typeparam>
        /// <typeparam name="T2">要传出的第二个参数的类型</typeparam>
        /// <typeparam name="T3">要传出的第三个参数的类型</typeparam>
        /// <param name="eventEnum">传出的消息名称</param>
        /// <param name="param1">传出的第一个参数</param>
        /// <param name="param2">传出的第二个参数</param>
        /// <param name="param3">传出的第三个参数</param>
        public void Publish<T1, T2, T3>(EventEnum eventEnum, T1 param1, T2 param2, T3 param3)
        {
            var messageTopic = eventEnum.ToString();
            var handlers = _messageHandlers.ContainsKey(messageTopic) ? _messageHandlers[messageTopic] as ThreeParamMessageHandler<T1, T2, T3> : null;
            handlers?.DynamicInvoke(param1, param2, param3);
        }

        #endregion

        #region UserdefineStruct Message

        //事件: 不要求任何返回值, 传入的参数为IMessage本身, 不同的Event则记录了各自的参数. 参数类型与参数名提前在EventTypes中约定. 我们需要为每种不同的Event创建各自的delegate
        public delegate void MessageHandler<T>(T message) where T : IMessage;
        //记录了每个Event被触发时的回调们. 不同Event对应的回调不同
        private Dictionary<Type, Delegate> messageHandlers = new Dictionary<Type, Delegate>();

        /// <summary>
        /// 监听一个特定类型的事件,当对应类型的事件触发时, 传入的回调将被调用
        /// </summary>
        /// <typeparam name="T"> 要监听的事件 </typeparam>
        /// <param name="onNotifyHandler"> 事件被触发时的回调 </param>
        public void Subscribe<T>(MessageHandler<T> onNotifyHandler) where T : IMessage
        {
            var messageType = typeof(T);
            Delegate handlers = messageHandlers.ContainsKey(messageType) ? messageHandlers[messageType] : null;
            messageHandlers[messageType] = Delegate.Combine(handlers, onNotifyHandler);
        }

        /// <summary>
        /// 取消监听一个特定类型的事件, 将不再监听时的回调传入
        /// </summary>
        /// <typeparam name="T"> 要取消监听的事件 </typeparam>
        /// <param name="onNotifyHandler"> 要取消注册的回调 </param>
        public void Unsubscribe<T>(MessageHandler<T> onNotifyHandler) where T : IMessage
        {
            var messageType = typeof(T);
            Delegate handlers;
            if (messageHandlers.TryGetValue(messageType, out handlers))
            {
                var newHandlers = Delegate.Remove(handlers, onNotifyHandler);
                messageHandlers[messageType] = newHandlers;
            }
        }

        /// <summary>
        /// 发送一个特定类型的事件, 事件发送后, 所有监听对应事件的回调将被调用
        /// </summary>
        /// <typeparam name="T"> 要发送的事件类型 </typeparam>
        /// <param name="e"> 要发送的事件 </param>
        public void Publish<T>(T message) where T : IMessage
        {
            if (message == null) throw new ArgumentNullException("Attempt to publish a null message!");

            var messageType = typeof(T);
            Delegate handlers = messageHandlers.ContainsKey(messageType) ? messageHandlers[messageType] : null;
            handlers?.DynamicInvoke(message);
        }

        #endregion
    }
}
