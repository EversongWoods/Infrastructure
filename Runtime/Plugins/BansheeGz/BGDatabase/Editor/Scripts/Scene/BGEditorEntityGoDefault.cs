/*
<copyright file="BGEditorEntityGoDefault.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEditorEntityGoDefault
    {
        private static GUIStyle numberLabelStyle;

        protected static GUIStyle NumberLabelStyle
        {
            get
            {
                if (numberLabelStyle != null) return numberLabelStyle;
                numberLabelStyle = new GUIStyle
                {
                    alignment = TextAnchor.MiddleCenter,
                    stretchWidth = true
                };
                if (BGStyle.GuiSkin == BGGuiSkin.Dark) numberLabelStyle.normal.textColor = BGStyleDark.LabelColor;
                return numberLabelStyle;
            }
        }

        protected readonly BGEntityGo entityGo;
        protected readonly SerializedObject serializedObject;
        protected readonly Action repaint;

        private BGId listenToEntityId;
        private BGId listenToMetaId;

        public virtual BGTreeViewMeta.TreeConfig MetaTreeConfig => null;

        public BGEditorEntityGoDefault(BGEditorEntityGoContext context)
        {
            entityGo = context.EntityGo;
            serializedObject = context.SerializedObject;
            repaint = context.Repaint;
            // BGStyle.Init();
            numberLabelStyle = null;

            BGRepo.DefaultEvents.On = true;
            entityGo.OnEntityChange.AddListener(AttachListener);
            AttachListener(entityGo);
        }

        public void Dispose()
        {
            if (entityGo != null && entityGo.OnEntityChange != null) entityGo.OnEntityChange.RemoveListener(AttachListener);

            RemoveListener();
        }

        //======================================================================================
        //                                    Listeners
        //======================================================================================
        private void AttachListener(BGEntityGo entityGo)
        {
            RemoveListener();
            BGRepo.DefaultEvents.OnAnyChange += RepaintWindow;
            var newEntity = entityGo.Entity;
            if (newEntity != null)
            {
                newEntity.Meta.AddEntityUpdatedListener(newEntity.Id, EntityChanged);
                listenToEntityId = newEntity.Id;
                listenToMetaId = newEntity.MetaId;
            }
        }

        private void RemoveListener()
        {
            BGRepo.DefaultEvents.OnAnyChange -= RepaintWindow;
            if (listenToEntityId != BGId.Empty)
            {
                var meta = BGRepo.I.GetMeta(listenToMetaId);
                meta?.RemoveEntityUpdatedListener(listenToEntityId, EntityChanged);
            }
        }

        protected virtual void EntityChanged(object sender, BGEventArgsEntityUpdated e)
        {
            if (!BGEditorPrefs.EntityAutosave) return;
            if (EditorApplication.isPlaying) return;
            Save();
            if (BGRepoWindow.Active) BGEditorUtility.InvokeDelayed(1, () => BGRepoWindow.Instance.MarkRepoSaved(), null);
        }

        private void RepaintWindow(object sender, BGEventArgsAnyChange e) => repaint();


        public virtual void Gui() => EntityGui();


        //======================================================================================
        //                                    BGEntityGo editor
        //======================================================================================

        public virtual void EntityGui()
        {
            if (!BGRepo.DefaultRepoLoaded) BGRepo.Load();
            if (!BGRepo.Ok || !BGSettingsEditor.OkWithLoad)
            {
                BGEditorUtility.Label("There was an error while loading database or editor's settings. Open BGDatabase window to fix them.");
                return;
            }

            /*
             //this can not happen anymore
            var disconnected = BGRepo.I.Addons.Has<BGAddonLazyLoad>() && BGRepo.I.Addons.Get<BGAddonLazyLoad>().DisconnectEntity;
            if (disconnected)
            {
                BGEditorUtility.HelpBox("Entity is disconnected from database, due to LazyLoad addon settings.", MessageType.Warning);
                if (GUILayout.Button("Connect", BGStyle.Button)) BGRepo.I.LazyLoad();

                return;
            }
            */

            serializedObject.Update();
            var meta = entityGo.Meta;
            var entity = entityGo.Entity;

            BGEditorUtility.UniformStyle(() =>
            {
                GUILayout.Label("Entity", BGStyle.TableName);
                BGEditorUtility.Vertical(BGStyle.TableBack, () =>
                {
                    //==================================================================
                    //                                Meta
                    //==================================================================
                    var labelWidth = GUILayout.Width(EditorGUIUtility.labelWidth);

                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Meta", labelWidth);
                        using (BGUsingEditor.DisableGUI(entityGo.MetaConstraint != null))
                        {
                            if (BGEditorUtility.Button(meta == null ? "None" : meta.Name))
                            {
                                var tree = new BGTreeViewMeta(MetaTreeConfig)
                                {
                                    UseScrollView = true,
                                    HeightProvider = () => 500,
                                };

                                BGPopup.Popup("Select meta", 450, 500, popup => { tree.Gui(); }, popup =>
                                {
                                    tree.OnSelect = m =>
                                    {
                                        var newMeta = (BGMetaEntity)m;
                                        Change(serializedObject, "metaIdString", property =>
                                        {
                                            entityGo.Meta = newMeta;
                                            property.stringValue = newMeta.Id.ToString();
                                            SetEntityId(serializedObject, null);
                                        });
                                        popup.Close();
                                    };
                                });
                            }
                        }
                    });

                    //==================================================================
                    //                                Entity
                    //==================================================================
                    // ------------ Init with first entity
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Init with first", labelWidth);
                        var initWithFirst = GUILayout.Toggle(entityGo.InitWithFirst, "", BGStyle.Editor_toggle);
                        if (initWithFirst != entityGo.InitWithFirst)
                        {
                            Change(serializedObject, "initWithFirst", property =>
                            {
                                if (initWithFirst) SetEntityId(serializedObject, null);
                                property.boolValue = initWithFirst;
                            });
                            EditorApplication.RepaintHierarchyWindow();
                            GUIUtility.ExitGUI();
                        }
                    });
/*
                    BGEditorUtility.Toggle("Init with first", entityGo.InitWithFirst, b =>
                    {
                        Change(serializedObject, "initWithFirst", property =>
                        {
                            if (b) SetEntityId(serializedObject, null);
                            property.boolValue = b;
                        });
                        GUIUtility.ExitGUI();
                    });
*/

                    // ------------ Entity Id
                    using (BGUsingEditor.DisableGUI(entityGo.InitWithFirst))
                    {
                        BGEditorUtility.Horizontal(() =>
                        {
                            BGEditorUtility.Label("Entity Id", labelWidth);
                            var eId = entity == null ? "" : entity.Id.ToString();
                            var fWidth = EditorGUIUtility.fieldWidth - 82;
                            var rect = GUILayoutUtility.GetRect(fWidth, 17);
                            var newId = EditorGUI.DelayedTextField(rect, eId, BGStyle.Editor_textField);
                            if (!string.Equals(newId, eId)) SetEntityId(newId, meta);
                            /*
                            BGEditorUtility.DelayedTextField("Entity Id", entity == null ? "" : entity.Id.ToString(), v =>
                            {
                                SetEntityId(v, meta, entityGo);
                            });
*/

                            using (BGUsingEditor.DisableGUI(entity == null))
                            {
                                if (GUILayout.Button("Copy", BGStyle.Button, GUILayout.Width(44))) BGEditorUtility.CopyToClipboard(entity.Id.ToString());
                            }

                            if (GUILayout.Button("Paste", BGStyle.Button, GUILayout.Width(46)))
                            {
                                var clipboardValue = BGEditorUtility.GetClipboardValue();
                                BGEditorUtility.ExitIf(clipboardValue == null || clipboardValue.Length != 22, "Clipboard does not have valid id value");
                                var id = BGId.Parse(clipboardValue);
                                BGEditorUtility.ExitIf(id.IsEmpty, "Clipboard does not have valid id value");
                                SetEntityId(clipboardValue, meta);
                            }
                        });
                    }

                    // ------------ Entity
                    using (BGUsingEditor.DisableGUI(entityGo.Meta == null || entityGo.InitWithFirst))
                    {
                        BGEditorUtility.Horizontal(() =>
                        {
                            EditorGUILayout.LabelField("Entity", labelWidth);

                            if (GUILayout.Button(entity == null ? "None" : BGEditorUtility.GetEntityName(entity), entity == null ? BGStyle.ButtonNoValue : BGStyle.Button))
                            {
                                if (BGEntityNavigation.OnNavigationButtonPressed(entity, BGEntityNavigation.EffectOrigin.Inspector)) return;
                                BGMetaManagerA.GetManager(entityGo.Meta.GetType()).ChoseObject(entityGo.Meta, newEntity => ChangeEntity(entityGo, serializedObject, newEntity));
                            }

                            var oldEnabled = GUI.enabled;
                            GUI.enabled = true;
                            BGEntityDragNDrop.DragArea(GUILayoutUtility.GetLastRect(), newEntity =>
                            {
                                var metaChanged = entityGo.Meta == null || entityGo.Meta.Id != newEntity.MetaId;
                                if (metaChanged)
                                {
                                    if (entityGo.MetaConstraint != null && entityGo.MetaConstraint.Id != newEntity.MetaId)
                                    {
                                        BGEditorUtility.ShowInfo("Can not set entity because it has the wrong table(meta)!");
                                        return;
                                    }

                                    BGEditorDataBinderGoA.Change(serializedObject, new[] { "metaIdString", "entityIdString", "initWithFirst" }, properties =>
                                    {
                                        properties[0].stringValue = newEntity.MetaId.ToString();
                                        properties[1].stringValue = newEntity.Id.ToString();
                                        properties[2].boolValue = false;
                                    });
                                }
                                else
                                    BGEditorDataBinderGoA.Change(serializedObject, new[] { "entityIdString", "initWithFirst" }, properties =>
                                    {
                                        properties[0].stringValue = newEntity.Id.ToString();
                                        properties[1].boolValue = false;
                                    });

                                EditorApplication.RepaintHierarchyWindow();
                            });
                            GUI.enabled = oldEnabled;
                        });

                        BGEditorUtility.Horizontal(() =>
                        {
                            BGEditorUtility.Label("", labelWidth);

                            var index = entity == null ? -1 : entity.Meta.FindEntityIndex(e => e.Id == entity.Id);
                            using (BGUsingEditor.DisableGUI(index < 0))
                            {
                                if (GUILayout.Button(BGBinaryResources.BGPrevious.Texture, BGStyle.Button, BGEditorUtility.GetOptions(28, 16)))
                                    if (entity != null)
                                        ChangeEntity(entityGo, serializedObject, entity.Meta[index > 0 ? index - 1 : entity.Meta.CountEntities - 1]);
                            }

                            var message = entity == null || index < 0 ? "No data" : index + 1 + " of " + entity.Meta.CountEntities;
                            GUILayout.Label(message, NumberLabelStyle);

                            using (BGUsingEditor.DisableGUI(index < 0))
                            {
                                if (GUILayout.Button(BGBinaryResources.BGNext.Texture, BGStyle.Button, BGEditorUtility.GetOptions(28, 16)))
                                    if (entity != null)
                                        ChangeEntity(entityGo, serializedObject, entity.Meta[index == entity.Meta.CountEntities - 1 ? 0 : index + 1]);
                            }
                        });
                    }
                });


                //==================================================================
                //                                Fields
                //==================================================================
                ShowFields(entity);

                BGEntityNavigation.ProcessEffect(BGEntityNavigation.EffectOrigin.Inspector);
            });
        }

        protected virtual void ShowFields(BGEntity entity)
        {
            GUILayout.Space(4);
            if (entity == null)
                BGEditorUtility.Vertical(BGStyle.TableBack, () => { BGEditorUtility.HelpBox("Entity is not identified. Choose entity to be able to edit fields.", MessageType.Info); });
            else
            {
                GUILayout.Label("Fields", BGStyle.TableName);
                BGEditorUtility.Vertical(BGStyle.TableBack, () =>
                {
                    // ----- save
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Toggle("Autosave (slow)", BGEditorPrefs.EntityAutosave, b => BGEditorPrefs.EntityAutosave = b);
                        using (BGUsingEditor.DisableGUI(BGEditorPrefs.EntityAutosave))
                        {
                            if (BGEditorUtility.Button("Save database", FieldValueWidth))
                            {
                                if (!EditorApplication.isPlaying || BGEditorPrefs.DisableRuntimeWarningsOnSave) Save();
                                else BGEditorUtility.Confirm("Do you want to save runtime changes to database? All changes to database will be saved, not only changes for this entity.", Save);
                            }
                        }
                    });

                    //----------- save warning
                    if (!BGEditorPrefs.EntityAutosaveWarning)
                        BGEditorUtility.Horizontal(() =>
                        {
                            BGEditorUtility.HelpBox("You save the whole database, not a single row", MessageType.Warning);
                            if (BGEditorUtility.Button("Ok"))
                            {
                                BGEditorPrefs.EntityAutosaveWarning = true;
                                GUIUtility.ExitGUI();
                            }
                        });

                    // ----- fields
                    var context = Context;
                    var fieldContext = FieldContext;
                    var labelOptions = LabelOptions;
                    var first = true;
                    entity.Meta.ForEachField(field =>
                    {
                        if (entity.Meta.EmptyName && field is BGFieldEntityName) return;

                        BGEditorUtility.Horizontal(() =>
                        {
                            GUILayout.Label(field.Name + (field is BGFieldNested ? " \u2192" : ""), first ? BGStyle.CellHeader : BGStyle.CellHeaderLRB, labelOptions);
                            BGFieldManagerA.GetManager(field.GetType()).Edit(context, field, entity, fieldContext);
                        });

                        first = false;
                    });
                    if (!BGEditorPrefs.NoBackwardRelationNavigation)
                    {
                        var relations = BGReverseRelationColumn.GetReverseRelations(entity.Meta);
                        foreach (var relation in relations)
                        {
                            BGEditorUtility.Horizontal(() =>
                            {
                                GUILayout.Label(relation.FullName + " \u21D2", BGStyle.CellHeaderLRB, labelOptions);
                                new BGReverseRelationColumn(entity.Meta, relation, context, null).OnGui(entity, fieldContext);
                            });
                        }
                    }
                });
            }
        }

        private void SetEntityId(string entityId, BGMetaEntity meta)
        {
            BGEntity newEntity = null;
            var id = BGId.Empty;
            try
            {
                id = new BGId(entityId.Trim());
            }
            catch
            {
                // ignored
            }

            if (BGId.Empty != id)
            {
                if (meta != null) newEntity = meta[id];
                if (newEntity == null) newEntity = BGRepo.I.GetEntity(id);
            }

            Change(serializedObject, "entityIdString", property =>
            {
                if (newEntity != null)
                {
                    if (entityGo.MetaId != newEntity.MetaId) SetMetaId(serializedObject, newEntity.MetaId.ToString());
                    entityGo.Entity = newEntity;
                    property.stringValue = newEntity.Id.ToString();
                }
                else
                {
                    entityGo.Entity = null;
                    property.stringValue = null;
                }
            });
        }

        //======================================================================================
        //                                    Static
        //======================================================================================

        private static void SetEntityId(SerializedObject serializedObject, string value)
        {
            serializedObject.FindProperty("entityIdString").stringValue = value;
        }

        private static void SetMetaId(SerializedObject serializedObject, string value)
        {
            serializedObject.FindProperty("metaIdString").stringValue = value;
        }

        private static void ChangeEntity(BGEntityGo entityGo, SerializedObject serializedObject, BGEntity newEntity)
        {
            Change(serializedObject, "entityIdString", property =>
            {
                property.stringValue = newEntity?.Id.ToString();
                entityGo.Entity = newEntity;
            });
            EditorApplication.RepaintHierarchyWindow();
        }

        protected static void Change(SerializedObject serializedObject, string name, Action<SerializedProperty> action)
        {
            Undo.RecordObject(serializedObject.targetObject, "entity changed");
            var property = serializedObject.FindProperty(name);
            action(property);
            serializedObject.ApplyModifiedProperties();
        }

        public static void Save()
        {
            BGRepoSaver.SaveRepo();
            if (BGRepoWindow.Active) BGRepoWindow.Instance.MarkRepoSaved();
        }

        //IS IT USED ANYMORE???
        public void EntityEditor(string propertyName, string labelName, BGMetaEntity meta)
        {
            var property = serializedObject.FindProperty(propertyName);
            BGEditorUtility.Horizontal(() =>
            {
                EditorGUILayout.LabelField(labelName, BGStyle.Editor_label, GUILayout.Width(EditorGUIUtility.labelWidth));

                var entityMessage = "None";
                if (!string.IsNullOrEmpty(property.stringValue))
                {
                    var id = BGId.Empty;
                    try
                    {
                        id = new BGId(property.stringValue);
                    }
                    catch
                    {
                        //ignore
                    }

                    if (id != BGId.Empty)
                    {
                        var entity = meta[id];
                        if (entity != null) entityMessage = entity.Name;
                    }
                }

                if (GUILayout.Button(entityMessage, BGStyle.CellButton, GUILayout.ExpandWidth(true)))
                    BGMetaManagerA.GetManager(meta.GetType())
                        .ChoseObject(meta, entity => Change(serializedObject, propertyName, p => p.stringValue = entity?.Id.ToString()));
            });
        }

        public static int FieldValueWidth => (int)(EditorGUIUtility.currentViewWidth - EditorGUIUtility.labelWidth) - 54;

        public static BGEntityViewContext Context => new BGEntityViewContext(BGEntityViewContext.ModeEnum.Editor, null);

        public static BGFieldViewContext FieldContext => new BGFieldViewContext(FieldValueWidth, BGEditorUtility.MinRowHeight, 0, 1);

        public static GUILayoutOption[] LabelOptions
        {
            get { return new[] { GUILayout.Width(EditorGUIUtility.labelWidth + 4), GUILayout.Height(BGEditorUtility.MinRowHeight) }; }
        }

        public class BGEditorEntityGoContext
        {
            private BGEntityGo entityGo;
            private SerializedObject serializedObject;
            private Action repaint;

            public BGEntityGo EntityGo
            {
                get => entityGo;
                set => entityGo = value;
            }

            public SerializedObject SerializedObject
            {
                get => serializedObject;
                set => serializedObject = value;
            }

            public Action Repaint
            {
                get => repaint;
                set => repaint = value;
            }

            public BGEditorEntityGoContext(BGEntityGo entityGo, SerializedObject serializedObject, Action repaint)
            {
                this.entityGo = entityGo;
                this.serializedObject = serializedObject;
                this.repaint = repaint;
            }
        }
    }
}