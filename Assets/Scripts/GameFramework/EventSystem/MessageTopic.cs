// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: HanDongJi
// @Maintainer: SunWeiZhe
// @Description: 事件主题
// @Date: 2022-11-29
// ==================================================


using UnityEngine;

namespace GameFramework.Event
{
    //事件基类. 请勿使用
    public interface IMessage
    {
    };

    // 测试用Message, 无任何传出参数
    public class TestMessage : IMessage
    {
    };

    // 测试用Message, 有1个int类型的传出参数
    public class Test1ParamMessage : IMessage
    {
        public int Var;
    };

    // 测试用Message, 有2个传出参数, 分别为int与string
    public class Test2ParamMessage : IMessage
    {
        public int VarI;
        public string VarStr;
    }


    #region Gameplay Related

    // 游戏开始消息
    public class GameStartMessage : IMessage
    {
    }

    // 游戏结束消息
    public class GameEndMessage : IMessage
    {
    }

    // 本地玩家初始化完毕消息
    public class LocalPlayerInitDoneMessage : IMessage
    {
        public LocalPlayerInitDoneMessage(uint eID)
        {
            entityID = eID;
        }

        public uint entityID;
    }

    // 玩家被击败死亡的消息
    public class PlayerDeadMessage : IMessage
    {
        public PlayerDeadMessage(uint eID)
        {
            entityID = eID;
        }

        public uint entityID;
    }

    // 网络连接好的消息
    public class NetworkConnectedMessage : IMessage
    {
        public NetworkConnectedMessage(bool first)
        {
            isFirstJoiner = first;
        }

        public bool isFirstJoiner;
    }


    // 网络连接好的消息
    public class SceneChangedMessage : IMessage
    {
        public SceneChangedMessage(Vector3Int[] coords)
        {
            changedCoords = coords;
        }

        public Vector3Int[] changedCoords;
    }

    // 游戏正式开局的消息
    public class GameBeginMessage : IMessage
    {
        public GameBeginMessage()
        {
        }
    }

    #endregion

    #region Pop Game Related

    // 玩家技能系统初始化消息
    public class PlayerSkillManagerInitMessage : IMessage
    {
    }

    // 释放器销毁消息
    public class DeployerDestroyedMessage : IMessage
    {
        public DeployerDestroyedMessage(uint eID, int sID)
        {
            entityID = eID;
            skillID = sID;
        }

        public uint entityID;
        public int skillID;
    }

    #endregion
}