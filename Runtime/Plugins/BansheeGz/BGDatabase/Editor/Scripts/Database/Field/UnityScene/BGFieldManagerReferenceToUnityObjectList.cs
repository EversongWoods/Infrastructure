/*
<copyright file="BGFieldManagerReferenceToUnityObjectList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerReferenceToUnityObjectList : BGFieldManagerReferenceA<List<BGWithId>>
    {
        // private static readonly CacheForAsset cache = new CacheForAsset();

        public override bool CanReceiveKeyboardFocus => false;

        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var typedField = (BGFieldReferenceToUnityObjectList)field;

            var storedValue = typedField.GetStoredValue(entity.Index);
            var value = typedField[entity.Index];
            BGFieldManagerReferenceToUnityObject.Edit<List<BGWithId>>(typedField, entity, fieldContext, storedValue, value, GetButtonText(storedValue, value), () =>
            {
                if (value == null || value.Count == 0) return;
                EditorGUIUtility.PingObject(value[0].gameObject);
                Selection.activeGameObject = value[0].gameObject;
            });
        }

        private string GetButtonText(BGId storedValue, List<BGWithId> value)
        {
            if (storedValue.IsEmpty) return "";
            return '[' + (value == null ? "0" : "" + value.Count) + "] " + storedValue.ToString();
        }

        /*
        private static List<BGWithId> GetByStoredValue(BGId storedValue)
        {
            if (cache.Obsolete) UpdateCache();

            if (!cache.Get(storedValue, out var result)) return null;
            return result;
        }

        private static void UpdateCache()
        {
            cache.Clear();
            var allObjects = BGFieldManagerReferenceToUnityObject.Find();
            foreach (var withId in allObjects) cache.Add(withId);
        }
        */

        /*
        private class CacheForAsset
        {
            private const double Period = 3;
            private Dictionary<BGId, List<BGWithId>> path2component = new Dictionary<BGId, List<BGWithId>>();
            private double lastUpdated;

            public bool Obsolete => EditorApplication.timeSinceStartup > lastUpdated + Period;

            internal bool Get(BGId id, out List<BGWithId> result)
            {
                if (Obsolete) Clear();
                List<BGWithId> data;
                return path2component.TryGetValue(id, out result);
            }

            public void Clear()
            {
                lastUpdated = EditorApplication.timeSinceStartup;
                path2component.Clear();
            }

            public void Add(BGWithId asset)
            {
                if (asset == null || asset.Id.IsEmpty) return;
                if (!path2component.TryGetValue(asset.Id, out var list))
                {
                    list = new List<BGWithId>();
                    path2component[asset.Id] = list;
                }

                list.Add(asset);
            }
        }*/
    }
}