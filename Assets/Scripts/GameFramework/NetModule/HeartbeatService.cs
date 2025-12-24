using Cg;
using Enums;
using GameFramework.Data;
using GameFramework.GameCore;
using GameFramework.Utils;
using Mirror;
using UnityEngine;

namespace GameFramework.Net
{
    public class HeartbeatService : INetServie
    {
        private const float HEARTBEAT_INTERVAL = 60;
        private readonly C2G_HeartbeatReq _heartbeatReq = new C2G_HeartbeatReq();
        private float _lastHeartbeat = 0;
        private NetModule _netModule;

        public HeartbeatService(NetModule netModule)
        {
            _netModule = netModule;
        }

        public void Init()
        {
            Game.Net.RegisterHandler<C2G_HeartbeatResp>(MsgID.C2GHeartbeat, OnC2GHeartbeatResp);
        }

        public void OnUpdate()
        {
            TrySendHeartbeat();
        }

        public void OnPause()
        {
        }

        private void TrySendHeartbeat()
        {
            if (Time.time - _lastHeartbeat <= HEARTBEAT_INTERVAL)
            {
                return;
            }
            _lastHeartbeat = Time.time;

            if (!Game.Net.IsConnected || !Game.Net.IsAuthenticated || !LoginNetCtrl.IsLogin)
            {
                Log.Debug($"Heartbeat skipped. isConnect:{Game.Net.IsConnected}, isAuth:{Game.Net.IsAuthenticated}, isLogin:{LoginNetCtrl.IsLogin}", LogTag.Net);
                return;
            }

            Game.Net.Send(MsgID.C2GHeartbeat, _heartbeatReq);
        }

        private void OnC2GHeartbeatResp(NetRespMsg<C2G_HeartbeatResp> resp)
        {
        }
    }
}