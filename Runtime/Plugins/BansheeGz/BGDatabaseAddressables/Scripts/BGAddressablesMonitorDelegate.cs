/*
<copyright file="BGAddressablesMonitorDelegate.cs" company="Origine">
    Copyright (c) 2018-2020 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Origine.BGDatabase
{
    public class BGAddressablesMonitorDelegate : BGAddressablesMonitor.BGAddressablesMonitorDelegateI
    {
        public void Unload<T>(string address, int times) where T:Object
        {
            var handle = Addressables.LoadAssetAsync<T>(address);
            var asset = handle.WaitForCompletion();
            if (asset == null) return;
            for (var i = 0; i <= times; i++) Addressables.Release(asset);
        }
        public void UnloadAll<T>(string address, int times) where T:Object
        {
            var handle = Addressables.LoadAssetAsync<IList<T>>(address);
            var assets = handle.WaitForCompletion();
            if (assets == null || assets.Count==0) return;
            for (var i = 0; i <= times; i++)
            {
                foreach (var asset in assets) Addressables.Release(asset);
            }
        }
    }
}