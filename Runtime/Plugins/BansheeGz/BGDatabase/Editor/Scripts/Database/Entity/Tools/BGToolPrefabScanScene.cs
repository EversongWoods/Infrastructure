/*
<copyright file="BGToolPrefabScanScene.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// This utility scans opened scenes and add rows for each prefabs  
    /// </summary>
    public class BGToolPrefabScanScene : BGEntityTool
    {
        public override string Title => "Prefabs tools/Scan opened scene prefabs";

        protected override Vector2 Size => new Vector2(400, 200);

        protected override bool RequireWindow => true;
        public override string Description => "This utility scans opened scene prefabs and add a row for each found prefab if the row for this prefab does not exists";
        private BGFieldUnityPrefab field;

        public override void Ui()
        {
            //field
            ShowField(Meta, field, f => field = (BGFieldUnityPrefab)f, f => f is BGFieldUnityPrefab, "Prefab field");
        }

        public override void DoIt()
        {
            if (field == null) throw new Exception("Field is not selected");

            BGAssetLoaderManagerA manager;
            switch (field.AssetLoader)
            {
                case BGAssetLoaderResources _:
                    manager = new BGAssetLoaderManagerResources();
                    break;
                case BGAssetLoaderAddressables _:
                    manager = new BGAssetLoaderManagerAddressables();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            var processed = new HashSet<string>();
            Meta.ForEachEntity(entity =>
            {
                var value = field.GetStoredValue(entity.Index);
                processed.Add(value);
            });

            var gos = UnityEngine.Object.FindObjectsOfType<GameObject>();
            var count = 0;
            foreach (var go in gos)
            {
                // if(!PrefabUtility.IsAnyPrefabInstanceRoot(go)) continue;
                var asset = PrefabUtility.GetCorrespondingObjectFromSource(go);
                if (asset == null) continue;
                var path = manager.ResolvePath(field.AssetLoader, asset);
                if (path == null) continue;
                if (!processed.Add(path)) continue;
                var entity = Meta.NewEntity();
                field.SetStoredValue(entity.Index, path); 
                count++;
            }

            EditorUtility.DisplayDialog("Info", $"Finished ok! Added {count} rows", "ok");
        }
    }
}