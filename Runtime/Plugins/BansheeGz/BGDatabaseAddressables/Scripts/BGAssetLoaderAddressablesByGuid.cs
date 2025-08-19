/*
<copyright file="BGAssetLoaderAddressablesByGuid.cs" company="Origine">
    Copyright (c) 2018-2020 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase
{
    /// <summary>
    /// loader for loading assets from Addressables system, using asset guid
    /// </summary>
    [AssetLoaderDescriptor(Name = "AddressablesByGuid", ManagerType = "Origine.BGDatabase.Editor.BGAssetLoaderManagerAddressables")]
    public class BGAssetLoaderAddressablesByGuid : BGAssetLoaderAddressables
    {
        public override string Name => "AddressablesByGuid";
    }
}