/*
<copyright file="BGToolAsset2Row.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// This utility scans selected folder, which should be located under Resources folder to find any asset, which can be assigned to selected field and
    /// insert a row to the selected table if asset is not already present in this table as a row. Optionally remove rows with null value
    /// </summary>
    public class BGToolAsset2Row : BGEntityTool
    {
        private int fieldIndex;
        private bool deleteRowsWithNullValue;
        private bool includeSubfolders;
        private BGToolAsset2RowWorker worker;

        public static string folder;
        
        public override string Title => "Asset to row";

        protected override Vector2 Size => new Vector2(400, 300);

        public override string Description => "This utility scans selected folder to find any asset, which can be assigned to selected field and " +
                                              "insert a row to the selected table if asset is not already present in this table as a row. Optionally remove rows with null value";

        protected override bool RequireWindow => true;

        public override void Ui()
        {
            //field
            var meta = Meta;
            var fieldList = new List<BGField> { null };
            meta.ForEachField(field => fieldList.Add(field), f => f is BGAssetLoaderA.WithLoaderI);

            BGEditorUtility.Popup("Asset Field", fieldIndex, fieldList.ConvertAll(f => f == null ? "No field" : f.Name).ToArray(), newVal =>
            {
                worker = null;
                fieldIndex = newVal;
                if (fieldIndex != 0)
                {
                    var field = fieldList[fieldIndex];
                    if (!(field is BGAssetLoaderA.WithLoaderI loaderI))
                    {
                        BGEditorUtility.Exit("Please, choose the valid field");
                        return;
                    }

                    switch (loaderI.AssetLoader)
                    {
                        case BGAssetLoaderResources _:
                            worker = new BGToolAsset2RowWorkerResources(field, Owner);
                            break;
                        case BGAssetLoaderAddressables _:
                            worker = new BGToolAsset2RowWorkerAddressables(field, Owner);
                            break;
                        default:
                            throw new Exception($"This asset loader- [{loaderI.AssetLoader.Name}] is not supported");
                    }
                }
            });

            BGEditorUtility.Toggle(new GUIContent("Delete rows with null value", "Turning this toggle on will result in removing all rows, which have null value."),
                deleteRowsWithNullValue, newVal => deleteRowsWithNullValue = newVal);

            BGEditorUtility.Toggle(new GUIContent("Include Subfolders", "Search for assets in all subfolders."), includeSubfolders, newVal => includeSubfolders = newVal);

            BGEditorUtility.Horizontal(() =>
            {
                using (BGUsingEditor.DisableGUI(true)) EditorGUILayout.TextField("Folder :", folder, BGStyle.Editor_textField);

                if (GUILayout.Button("Choose", BGStyle.Button, GUILayout.Width(80)))
                {
                    BGEditorUtility.ExitIf(worker==null, "Please, choose the field first");
                    BGEditorUtility.OpenFolderInProject("Choose folder:", null, newVal =>
                    {
                        folder = newVal;
                        worker.IsValid();
                    });
                }
            });
        }

        public override void DoIt()
        {
//            throw new Exception("This tool is under redesign");

            BGEditorUtility.ExitIf(worker == null, "Please, choose the field");
            BGEditorUtility.ExitIf(folder == null, "Please, choose the folder");
            worker.IsValid();
            var repoProtection = BGAddonManagerModding.RepoProtection;
            BGEditorUtility.ExitIf(repoProtection != null && repoProtection.IsAddDisabled(Meta.Id), "Adding to this table is prohibited by data protection");

            //count
            var addedCount = 0;

            //existent values
            var meta = Meta;
            var field = worker.field;
            var fieldStorable = (BGStorable<string>)field;
            var existingValues = new HashSet<string>();
            meta.ForEachEntity(entity =>
            {
                var val = fieldStorable.GetStoredValue(entity.Index);
                if (string.IsNullOrEmpty(val)) return;
                existingValues.Add(GetSafeVal(val));
            });

            //scan
            Scan(ref addedCount, field, existingValues, new DirectoryInfo(folder));

            var toRemove = new HashSet<BGEntity>();
            if (deleteRowsWithNullValue)
            {
                var allEntities = meta.FindEntities(null);

                if (allEntities != null)
                    foreach (var entity in allEntities)
                    {
                        if (repoProtection != null && repoProtection.IsDeleteDisabled(entity.MetaId, entity.Id)) continue;
                        if (field.GetValue(entity.Index) == null) toRemove.Add(entity);
                    }

                if (toRemove.Count > 0) meta.DeleteEntities(toRemove);
            }

            BGEditorUtility.ExitOk("Import completed. $ rows added, $ rows deleted. " +
                                   "Review the changes in BGDatabase window and confirm the changes by pressing 'Save' or revert them by pressing 'Reload'.", addedCount, toRemove.Count);
        }

        private void Scan(ref int addedCount, BGField field, HashSet<string> existingValues, DirectoryInfo di)
        {
            var files = di.GetFiles();
            foreach (var fileInfo in files)
            {
                var extension = fileInfo.Extension;
                if (string.Equals(".meta", extension)) continue;
                if (worker.Process(fileInfo, existingValues)) addedCount++;
            }

            if (!includeSubfolders) return;

            //recursive scan
            var folders = di.GetDirectories();
            foreach (var directoryInfo in folders) Scan(ref addedCount, field, existingValues, directoryInfo);
        }

        private static string GetSafeVal(string val) => val.Replace('/', '*').Replace('\\', '*');

        internal abstract class BGToolAsset2RowWorker
        {
            public readonly BGField field;
            protected readonly BGStorable<string> fieldStorable;
            protected readonly BGAssetLoaderA loader;

            protected readonly Func<BGEntity> factory;

            protected BGToolAsset2RowWorker(BGField field, BGEntity owner)
            {
                this.field = field;
                fieldStorable = (BGStorable<string>)field;
                loader = ((BGAssetLoaderA.WithLoaderI)field).AssetLoader;
                factory = () => field.Meta.NewEntity();
                if (field.Meta is BGMetaNested nested && owner != null) factory = () => nested.NewEntity(owner);
            }

            public virtual void IsValid()
            {
            }

            public abstract bool Process(FileInfo fileInfo, HashSet<string> existingValues);
        }

        internal class BGToolAsset2RowWorkerResources : BGToolAsset2RowWorker
        {
            private readonly MethodInfo loadMethod;

            public BGToolAsset2RowWorkerResources(BGField field, BGEntity owner) : base(field, owner)
            {
                loadMethod = typeof(BGAssetLoaderA).GetMethod("Load", new[] { typeof(string) }).MakeGenericMethod(field.ValueType);
            }

            private static string GetRelativePath(DirectoryInfo di)
            {
                var pathUnderResources = "";
                while (di != null)
                {
                    if (di.FullName.Equals(Application.dataPath)) break;
                    if (di.Name.Equals("Resources")) return pathUnderResources;

                    if (pathUnderResources.Length > 0) pathUnderResources = Path.DirectorySeparatorChar + pathUnderResources;
                    pathUnderResources = di.Name + pathUnderResources;
                    di = di.Parent;
                }

                return null;
            }

            public override void IsValid() => BGEditorUtility.ExitIf(GetRelativePath(new DirectoryInfo(folder)) == null, "Path should be under Resources folder");

            public override bool Process(FileInfo fileInfo, HashSet<string> existingValues)
            {
                var relativePath = GetRelativePath(fileInfo.Directory);
                if (relativePath == null) return false;

                var nameWithoutExtension = Path.GetFileNameWithoutExtension(fileInfo.Name);
                var assetPathRelative = Path.Combine(relativePath, nameWithoutExtension);
                if (existingValues.Contains(GetSafeVal(assetPathRelative))) return false;

                var asset = loadMethod.Invoke(loader, new object[] { assetPathRelative }) as Object;
                if (asset == null) return false;

                var newEntity = factory();
                newEntity.Name = nameWithoutExtension;
                fieldStorable.SetStoredValue(newEntity.Index, assetPathRelative);
                return true;
            }
        }

        internal class BGToolAsset2RowWorkerAddressables : BGToolAsset2RowWorker
        {
            private readonly MethodInfo setAssetMethod;
            private readonly BGAssetLoaderManagerAddressables manager = new BGAssetLoaderManagerAddressables();
            public BGToolAsset2RowWorkerAddressables(BGField field, BGEntity owner) : base(field, owner)
            {
                //public static void SetAsset<T>(this BGFieldUnityAssetA<T> field, int entityIndex, T value) where T : Object
                setAssetMethod = typeof(BGEditorAssemblyExtensions).GetMethod("SetAsset").MakeGenericMethod(new[] { field.ValueType });
            }

            public override bool Process(FileInfo fileInfo, HashSet<string> existingValues)
            {
                try
                {
                    var relativePath = BGEditorUtility.GetRelativePath(fileInfo.FullName);
                    if (relativePath == null) return false;
                    var asset = AssetDatabase.LoadAssetAtPath(relativePath, field.ValueType);
                    if (asset == null) return false;
                    var path = manager.ResolvePath(loader, asset);
                    if (path == null) return false;
                    if (existingValues.Contains(GetSafeVal(path))) return false;
                    
                    var newEntity = factory();
                    newEntity.Name = Path.GetFileNameWithoutExtension(fileInfo.FullName);
                    fieldStorable.SetStoredValue(newEntity.Index, path);
                    return true;
                }
                catch (Exception e)
                {
                    //ignore
                    return false;
                }
            }
        }
    }
}