/*
<copyright file="BGAddressablesLoader.cs" company="Origine">
    Copyright (c) 2018-2020 All Rights Reserved
</copyright>
*/


using System.Collections.Generic;
using UnityEngine.AddressableAssets;

namespace Origine.BGDatabase
{
    /// <summary>
    /// loader for loading assets from Addressables system, using asset address
    /// </summary>
    public class BGAddressablesLoader : BGAssetLoaderAddressables.AddressablesLoader
    {
        public T Load<T>(string path) where T : UnityEngine.Object
        {
            var op = Addressables.LoadAssetAsync<T>(path);
            var result = op.WaitForCompletion();
            return result;
        }

        public IList<T> LoadAll<T>(string path) where T : UnityEngine.Object
        {
            var op = Addressables.LoadAssetAsync<IList<T>>(path);
            var val = op.WaitForCompletion();
            if (val == null || val.Count == 0) return null;
            return val;
        }
    }
}