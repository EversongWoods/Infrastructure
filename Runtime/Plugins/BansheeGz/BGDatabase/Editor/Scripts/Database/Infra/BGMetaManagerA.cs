/*
<copyright file="BGMetaManagerA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGMetaManagerA
    {
        //================================================================================================
        //                                              Static
        //================================================================================================
        private static readonly Dictionary<Type, BGMetaManagerA> type2Manager = new Dictionary<Type, BGMetaManagerA>();

        private static readonly List<Type> topLevelMetas = new List<Type>();

        private static Dictionary<Type, BGMetaManagerA> Type2Manager
        {
            get
            {
                if (type2Manager.Count == 0) BGEditorUtility.LoadManagers<BGMetaManagerA, BGMetaEntity.MetaDescriptor>(BGMetaEntity.MetaTypes, type2Manager);
                return type2Manager;
            }
        }

        public static List<Type> TopLevelMetas
        {
            get
            {
                if (topLevelMetas.Count == 0) topLevelMetas.AddRange(BGMetaEntity.MetaTypes.FindAll(type => !BGUtil.GetAttribute<BGMetaEntity.MetaDescriptor>(type, true).SkipInList));
                return topLevelMetas;
            }
        }

        public static bool IsTopLevel(BGMetaEntity meta) => !(meta is BGMetaNestedContract);

        public static BGMetaManagerA GetManager(Type metaType)
        {
            return BGUtil.Get(Type2Manager, metaType);
        }

        public static void ForEachManager(Action<BGMetaManagerA> action)
        {
            foreach (var pair in Type2Manager) action(pair.Value);
        }

        //================================================================================================
        //                                              Methods
        //================================================================================================
        //-------- for meta
        public virtual string MetaTypeName => "Custom";

        public virtual string CanBeDeleted => null;

        public abstract BGPaneMeta GetMetaView(BGMetaEntity meta);

        public virtual AddHandler GetAddHandler()
        {
            return null;
        }

        //-------- for entity
        public abstract BGView GetEntityView(BGMetaEntity meta, BGEntityViewContext entityViewContext);


        public virtual void ChoseObject(BGMetaEntity meta, Action<BGEntity> action)
        {
            var objectChoser = GetEntityChoser(meta);
            BGPopup.Popup("Choose entity",  BGSettingsEditor.Model.SRWidthProp, BGSettingsEditor.Model.SRHeightProp, popup => objectChoser.Gui(), popup =>
            {
                objectChoser.OnSelect = e =>
                {
                    popup.Close();
                    action(e);
                    GUIUtility.ExitGUI();
                };
            });
        }

        public virtual EntityChoser GetEntityChoser(BGMetaEntity meta) => new BGEntityChoser(meta);

        public virtual void PostProcess(BGTreeViewMeta tree)
        {
        }

        /*
        public void PostProcess(List<BGMetaEntity> metas)
        {
        }
        */

        public class MetaStructureChanged : Exception
        {
            public BGMetaEntity SelectedMeta;
        }

        public abstract class EntityChoser
        {
            public abstract Action<BGEntity> OnSelect { set; }
            public abstract BGEntity Selected { set; }
            public abstract Predicate<BGEntity> Filter { set; }
            public bool ClearValueDisabled { get; set; }

            public abstract void Gui();
        }

        public abstract class AddHandler
        {
            public abstract void OnGui();
            public abstract BGMetaEntity AddMeta(string name);
        }

        public static void SelectEntity(Action<BGEntity> setter, Predicate<BGMetaEntity> metaFilter = null, BGMetaEntity currentMeta = null, BGEntity currentEntity = null)
        {
            BGTreeViewMeta tree = null;
            var meta = currentMeta;
            BGMetaEntity entityChooserMeta = null;
            EntityChoser entityChooser = null;
            var window = BGPopup.GetPopup("Choose an entity", popup =>
            {
                if (tree == null)
                    tree = new BGTreeViewMeta(new BGTreeViewMeta.TreeConfig
                    {
                        metaFilter = metaFilter
                    })
                    {
                        OnSelect = m =>
                        {
                            meta = (BGMetaEntity)m;
                            GUIUtility.ExitGUI();
                        },
                        UseScrollView = true
                    };

                if (meta == null)
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        GUILayout.FlexibleSpace();
                        if (GUILayout.Button("Clear value", BGStyle.Button))
                        {
                            setter(null);
                            popup.Close();
                        }
                    });

                    tree.Gui();
                }
                else
                {
                    if (entityChooser == null || !Equals(entityChooserMeta, meta))
                    {
                        entityChooserMeta = meta;
                        entityChooser = GetManager(meta.GetType()).GetEntityChoser(meta);
                        entityChooser.Selected = currentEntity;
                        entityChooser.OnSelect = e =>
                        {
                            setter(e);
                            popup.Close();
                        };
                    }

                    if (GUILayout.Button("<< Back to meta selection", BGStyle.Button))
                    {
                        meta = null;
                        tree.Selected = null;
                    }

                    entityChooser.Gui();
                }
            },  null, w => BGEditorUtility.SaveWindowPosition(w, BGEditorPrefs.WindowPositionRelationSingleKey) );
            BGEditorUtility.ShowWindowWithPosition(window, BGEditorPrefs.WindowPositionRelationSingleKey, BGSettingsEditor.Model.SRWidthProp, BGSettingsEditor.Model.SRHeightProp);
        }
    }
}