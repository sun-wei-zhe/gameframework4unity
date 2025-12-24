// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 控制基类
// @Date: 2024-4-7
// ==================================================

namespace GameFramework.Data
{
    public class EmptyModel : BaseModel
    {
        public static EmptyModel Instance { get; } = new EmptyModel();
    }
    public class EmptyNetCtrl : BaseNetCtrl
    {
        public static EmptyNetCtrl Instance { get; } = new EmptyNetCtrl();
    }

    public class BaseCtrl
    {
        public virtual BaseModel[] Models { get; }
        public virtual BaseNetCtrl[] NetCtrls { get; }

        public virtual void Init() { }
    }

    public class BaseCtrl<TModel, TNetCtrl> : BaseCtrl
        where TModel : BaseModel, new()
        where TNetCtrl : BaseNetCtrl, new()
    {
        public TModel Model => Models[0] as TModel;
        public TNetCtrl Net => NetCtrls[0] as TNetCtrl;
        public override BaseModel[] Models { get; } = new BaseModel[]
        {
            typeof(TModel) == typeof(EmptyModel) ? EmptyModel.Instance : new TModel()
        };
        public override BaseNetCtrl[] NetCtrls { get; } = new BaseNetCtrl[]
        {
            typeof(TNetCtrl) == typeof(EmptyNetCtrl) ? EmptyNetCtrl.Instance : new TNetCtrl()
        };
    }
}