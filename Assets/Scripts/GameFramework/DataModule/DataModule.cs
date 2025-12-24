// ==================================================
// Copyright (c) CataProject. All rights reserved.
// @Author: SunWeiZhe
// @Maintainer: SunWeiZhe
// @Description: 数据模块, 管理Model和NetCtrl
// @Date: 2024-3-10
// ==================================================

using System;
using System.Collections.Generic;
using GameFramework.Utils;
using GameFramework.GameCore;
using System.Linq;
using System.Reflection;

namespace GameFramework.Data
{
    /// <summary>
    /// 数据管理模块, 负责注册业务模块中的Model和NetCtrl
    /// Ctrl关联Model和NetCtrl
    /// </summary>
    public class DataModule : GameModule
    {
        public Dictionary<Type, BaseModel> Models { get; } = new Dictionary<Type, BaseModel>();
        public Dictionary<Type, BaseNetCtrl> NetCtrls { get; } = new Dictionary<Type, BaseNetCtrl>();
        public Dictionary<Type, BaseCtrl> Ctrls { get; } = new Dictionary<Type, BaseCtrl>();

        public static List<BaseCtrl> RegisterControllers(Func<Type, bool> filter = null)
        {
            var controllers = new List<BaseCtrl>();

            try
            {
                var assemblies = AppDomain.CurrentDomain.GetAssemblies();

                foreach (var assembly in assemblies)
                {
                    try
                    {
                        var controllerTypes = assembly.GetTypes()
                            .Where(type =>
                                type.IsClass &&
                                !type.IsAbstract &&
                                type.IsSubclassOf(typeof(BaseCtrl)) &&
                                !type.ContainsGenericParameters &&
                                type.GetConstructor(Type.EmptyTypes) != null)
                            .Where(type => filter?.Invoke(type) ?? true) // 应用自定义过滤器
                            .ToArray();

                        foreach (var controllerType in controllerTypes)
                        {
                            try
                            {
                                var controller = Activator.CreateInstance(controllerType) as BaseCtrl;
                                if (controller != null)
                                {
                                    controllers.Add(controller);
                                    Log.Debug($"发现并创建Controller: {controllerType.FullName}", LogColor.Green, LogTag.Data);
                                }
                            }
                            catch (Exception ex)
                            {
                                Log.Error($"创建Controller失败: {controllerType.Name}, 错误: {ex.Message}", LogTag.Data);
                            }
                        }
                    }
                    catch (ReflectionTypeLoadException)
                    {
                        // 跳过无法加载的程序集
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Controller发现过程失败: {ex.Message}", LogTag.Data);
            }

            return controllers;
        }

        public void Init()
        {
            var baseCtrls = RegisterControllers();

            if (baseCtrls.IsNullOrEmpty())
            {
                Log.Warning("没有发现任何BaseCtrl, DataModule无法初始化", LogTag.Data);
                return;
            }

            foreach (var baseCtrl in baseCtrls)
            {
                baseCtrl.Init();
                Ctrls.Add(baseCtrl.GetType(), baseCtrl);

                var models = baseCtrl.Models;
                if (!models.IsNullOrEmpty())
                {
                    foreach (var model in models)
                    {
                        var modelType = model.GetType();
                        if (Models.ContainsKey(modelType))
                        {
                            Log.Warning($"发现重复添加的Model:{modelType}, baseCtrl:{baseCtrl}", LogTag.Data);
                            continue;
                        }

                        Models.Add(modelType, model);
                        Log.Debug($"Add model[{modelType}] Success, 所属Ctrl:{baseCtrl}", LogColor.Green, LogTag.Data);
                    }
                }

                var netCtrls = baseCtrl.NetCtrls;
                if (!netCtrls.IsNullOrEmpty())
                {
                    foreach (var netCtrl in netCtrls)
                    {
                        var netCtrlType = netCtrl.GetType();
                        if (NetCtrls.ContainsKey(netCtrlType))
                        {
                            Log.Warning($"发现重复添加的NetCtrl:{netCtrlType}, baseCtrl:{baseCtrl}", LogTag.Data);
                            continue;
                        }

                        NetCtrls.Add(netCtrl.GetType(), netCtrl);
                        Log.Debug($"Add netCtrl[{netCtrl}] Success, 所属Ctrl:{baseCtrl}", LogColor.Green, LogTag.Data);
                    }
                }
            }

            if (!Models.IsNullOrEmpty())
            {
                foreach (var model in Models.Values)
                {
                    model.Init();
                }
            }

            if (!NetCtrls.IsNullOrEmpty())
            {
                foreach (var netCtrl in NetCtrls.Values)
                {
                    netCtrl.Init();
                }
            }
        }

        public override void OnUpdate()
        {
            foreach (var model in Models.Values)
            {
                model.Update();
            }

            foreach (var netCtrl in NetCtrls.Values)
            {
                netCtrl.Update();
            }
        }

        public T GetModel<T>() where T : BaseModel
        {
            if (Models.TryGetValue(typeof(T), out var model))
            {
                return model as T;
            }

            return null;
        }

        public T GetNetCtrl<T>() where T : BaseNetCtrl
        {
            if (NetCtrls.TryGetValue(typeof(T), out var netCtrl))
            {
                return netCtrl as T;
            }

            return null;
        }

        public T GetCtrl<T>() where T : BaseCtrl
        {
            if (Ctrls.TryGetValue(typeof(T), out var ctrl))
            {
                return ctrl as T;
            }
            return null;
        }
    }
}