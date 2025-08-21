/*
<copyright file="BGUnityObjectListManager.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGUnityObjectListManager : IDisposable
    {
        private readonly BGFieldUnityObjectList field;
        private readonly BGEntity entity;
        private readonly BGField delegateField;
        private readonly List<BGEntity> data = new List<BGEntity>();
        private readonly BGFieldManagerA delegateManager;
        private readonly BGEntityViewContext entityContext;
        private readonly BGAssetLoaderManagerA loaderManager;

        public BGUnityObjectListManager(BGFieldUnityObjectList field, BGEntity entity)
        {
            this.field = field;
            this.entity = entity;
            loaderManager = BGAssetLoaderManagerA.GetShared(field.AssetLoader);

            //create field
            var repo = new BGRepo();
            var delegateMeta = new BGMetaRow(repo, "m"){EmptyName = true};
            if (field.AssetType == typeof(Sprite)) delegateField = new BGFieldUnitySprite(delegateMeta, "f"){AssetLoader = field.AssetLoader};
            else
            {
                var f = new BGFieldUnityObject(delegateMeta, "f"){AssetLoader = field.AssetLoader};
                if (field.AssetType != null) f.AssetType = field.AssetType;
                f.AllowSubclasses = field.AllowSubclasses;
                delegateField = f;
            }
            
            delegateManager = BGFieldManagerA.GetManager(delegateField.GetType(), true);
            entityContext = new BGEntityViewContext(BGEntityViewContext.ModeEnum.Table, null);
            
            //create rows
            var values = field.GetStoredValue(entity.Index);
            if (values != null && values.Count > 0)
            {
                var storable = (BGStorable<string>)delegateField;
                foreach (var value in values)
                {
                    var delegateEntity = delegateMeta.NewEntity();
                    storable.SetStoredValue(delegateEntity.Index, value);
                }
            }

            //attach listeners
            delegateField.Meta.AnyEntityAdded += AnyEntityChanged; 
            delegateField.Meta.AnyEntityDeleted += AnyEntityChanged; 
            delegateField.Meta.AnyEntityUpdated += AnyEntityChanged; 
            delegateField.Meta.EntitiesOrderChanged += EntitiesOrderChanged;
            delegateField.Repo.Events.OnBatchUpdate += OnBatch; 
            repo.Events.On = true;
        }

        //======================== listeners
        private void EntitiesOrderChanged(object sender, BGEventArgsEntitiesOrder e)=> Commit();
        private void OnBatch(object sender, BGEventArgsBatch e) => Commit();
        private void AnyEntityChanged(object sender, BGEventArgsAnyEntity e) => Commit();

        public void Dispose()
        {
            delegateField.Meta.AnyEntityAdded -= AnyEntityChanged; 
            delegateField.Meta.AnyEntityDeleted -= AnyEntityChanged; 
            delegateField.Meta.AnyEntityUpdated -= AnyEntityChanged; 
            delegateField.Meta.EntitiesOrderChanged -= EntitiesOrderChanged; 
            delegateField.Repo.Events.OnBatchUpdate -= OnBatch;
            delegateField.Repo.Clear();
        }

        //======================== methods
        private void Commit()
        {
            var delegateCount = delegateField.Meta.CountEntities;
            var list = new List<string>(delegateCount);
            // if (list.Count != delegateCount)
            // {
            //     if (list.Count < delegateCount) list.AddRange(Enumerable.Repeat<string>(null, delegateCount - list.Count));
            //     else list.RemoveRange(delegateCount, list.Count -delegateCount);
            // }

            var storable = (BGStorable<string>)delegateField;
            for (var i = 0; i < delegateCount; i++) list.Add(storable.GetStoredValue(i));
            field.SetStoredValue(entity.Index, list);
            BGRepoWindow.RepaintInstance();
        }

        public List<BGEntity> Provider()
        {
            delegateField.Meta.FindEntities(null, data);
            return data;
        }

        public void Button(BGFieldViewContext context, BGEntity row)
        {
            delegateManager.Edit(entityContext, delegateField, row, context);
        }
        
        public void ProcessAddArea()
        {
            GUILayout.Space(8);
            
            //caption
            var captionTexture = BGBinaryResources.BGDragHere.Texture;

            //area
            const int offset = 10;
            var dropArea = GUILayoutUtility.GetRect(captionTexture.width + offset * 2, 16);
            GUI.Box(dropArea, "", BGStyle.TableName);

            var captionArea = new Rect(dropArea){x = dropArea.x + offset, width =captionTexture.width};

            GUI.DrawTexture(captionArea, captionTexture);

            BGEditorUtility.DragAreaMulti<Object>(dropArea, list =>
            {
                if (field.AssetType == typeof(Sprite))
                {
                    BGEditorUtility.ShowInfo("Sprite list field does not currently support adding sprites with drag'n'drop. Use 'plus' icon to add new entries.");
                    return;
                }
                
                var errors = 0;
                var valuesToAdd = new List<string>(); 
                foreach (var obj in list)
                {
                    if (CanBeAssigned(obj)!=null) errors++;
                    else
                    {
                        string assetPath = null;
                        try
                        {
                            assetPath = loaderManager.ResolvePath(field.AssetLoader, obj);
                        }
                        catch (Exception e)
                        {
                            Debug.LogException(e);
                            errors++;
                            continue;
                        }

                        if (CheckIfAvailable(assetPath) != null)
                        {
                            errors++;
                            continue;
                        }
                        valuesToAdd.Add(assetPath);
                    }
                }

                if (valuesToAdd.Count > 0)
                {
                    var storable = (BGStorable<string>)delegateField;
                    delegateField.Meta.Repo.Events.Batch(() =>
                    {
                        foreach (var value in valuesToAdd)
                        {
                            var newEntity = delegateField.Meta.NewEntity();
                            storable.SetStoredValue(newEntity.Index, value);
                        }
                    });
                }

                if (errors > 0) BGEditorUtility.ShowInfo($"{errors} objects were skipped because they can not be loaded properly with following settings: " +
                                                         $" loader={field.AssetLoader.Name}, object type={GetObjectType()}");

            });
        }

        private string GetObjectType()
        {
            if (field.AssetType == null) return "UnityEngine.Object";
            return field.AssetType.FullName;
        }

        internal string CanBeAssigned(Object o)
        {
            var objectType = field.AssetType;
            if (objectType == null) return null;

            if (objectType != o.GetType())
            {
                if (!field.AllowSubclasses) return "Assets of type " + o.GetType().FullName + " can not be assigned to this field. This field accepts type " + objectType.FullName + " only";

                if (!o.GetType().IsSubclassOf(objectType))
                    return "Assets of type " + o.GetType().FullName + " can not be assigned to this field. This field accepts type " + objectType.FullName
                           + " and all it's subclasses only";
            }

            return null;
        }
        private string CheckIfAvailable(string newPath)
        {
            //try to resolve as chosen type
            Object obj;
            switch (delegateManager)
            {
                case BGFieldManagerUnityObject uo:
                {
                    obj = uo.Load(loaderManager, field.AssetLoader, newPath);
                    break;
                }
                case BGFieldManagerUnitySprite s:
                {
                    obj = s.Load(loaderManager, field.AssetLoader, newPath);
                    break;
                }
                default:
                    throw new Exception("Unsupported type " + delegateManager.GetType().FullName);
            }
            if (obj == null) return $"Value was set, however chosen asset can not be resolved with chosen field loader [{field.AssetLoader.GetType().Name}] ";
            return null;
        }

        public BGEntity New() => delegateField.Meta.NewEntity();

        public void Delete(BGEntity val) => val.Delete();
    }
}