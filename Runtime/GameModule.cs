using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameFramework.AssetLoader.YooAssets
{
    /// <summary>
    /// 程序集的管理模块对象类
    /// </summary>
    public class GameModule : GameEngine.IHotModule
    {
        /// <summary>
        /// 初始化回调函数
        /// </summary>
        public void Startup()
        {
            //NovaFramework.AssetLoader.AssetManager.RegisterAssetModule<AssetModule>();
        }

        /// <summary>
        /// 清理回调函数
        /// </summary>
        public void Shutdown()
        {
            //NovaFramework.AssetLoader.AssetManager.UnregisterCurrentAssetModule();
        }
    }
}
