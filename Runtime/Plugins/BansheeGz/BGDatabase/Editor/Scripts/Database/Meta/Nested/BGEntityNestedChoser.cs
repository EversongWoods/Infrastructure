/*
<copyright file="BGEntityNestedChoser.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGEntityNestedChoser : BGMetaManagerA.EntityChoser
    {
        private Action<BGEntity> onSelect;
        private readonly BGMetaNestedContract meta;
        private MetaChain metaChain;
        private MetaList metaList;
        private bool flattenHierarchy;

        public override Action<BGEntity> OnSelect
        {
            set => onSelect = value;
        }

        public override BGEntity Selected
        {
            set
            {
                if (flattenHierarchy) metaList.Selected = value;
                else metaChain.Selected = value;
            }
        }

        public override Predicate<BGEntity> Filter
        {
            set
            {
                if (flattenHierarchy) metaList.Filter = value;
                else metaChain.Filter = value;
            }
        }

        public BGEntityNestedChoser(BGMetaEntity meta)
        {
            this.meta = (BGMetaNestedContract)meta;
            flattenHierarchy = BGEditorPrefs.FlattenNestedHierarchy;
            Init();
        }

        private void Init()
        {
            void OnSelected(BGEntity e) => onSelect?.Invoke(e);
            if (flattenHierarchy)
            {
                var entity = metaChain?.Selected;
                metaChain = null;
                metaList = new MetaList(meta, OnSelected, () => SwitchHierarchy(false));
                if (entity != null) metaList.Selected = entity;
            }
            else
            {
                var entity = metaList?.Selected;
                metaList = null;
                metaChain = new MetaChain(meta, OnSelected, () => SwitchHierarchy(true));
                if (entity != null) metaChain.Selected = entity;
            }
        }

        private void SwitchHierarchy(bool value)
        {
            flattenHierarchy = value;
            BGEditorPrefs.FlattenNestedHierarchy = value;
            Init();
            GUIUtility.ExitGUI();
        }

        public override void Gui()
        {
            if (flattenHierarchy) metaList.Gui();
            else metaChain.Gui();
        }

        private class MetaList : BGView
        {
            public Predicate<BGEntity> Filter;
            private readonly BGMetaNestedContract meta;
            private readonly BGEntityList list;
            private readonly List<BGEntity> entities = new List<BGEntity>();
            private readonly BGPager<BGEntity> pager;
            private readonly Action<BGEntity> onSelected;
            private readonly Action switchFlattenHierarchy;

            public BGEntity Selected
            {
                get => list.Selected;
                set
                {
                    list.InitSelected(value);
                    pager.Sync(value, ProviderNoPager());
                }
            }

            public MetaList(BGMetaNestedContract meta, Action<BGEntity> onSelected, Action switchFlattenHierarchy)
            {
                this.meta = meta;
                this.onSelected = onSelected;
                this.switchFlattenHierarchy = switchFlattenHierarchy;
                pager = new BGPager<BGEntity>();
                list = new BGEntityList((BGMetaEntity)meta, Provider)
                {
                    CustomNameProvider = NameProvider,
                    OnSelect = onSelected
                };
            }

            private string NameProvider(BGEntity entity)
            {
                var counter = 0;
                var builder = new StringBuilder(BGEditorUtility.GetEntityName(entity));
                while (entity.Meta is BGMetaNestedContract nestedMeta && counter++ < 1000)
                {
                    var owner = nestedMeta.OwnerRelation[entity.Index];
                    builder.Insert(0, "→");
                    if (owner == null)
                    {
                        builder.Insert(0, "[ORPHANED]");
                        break;
                    }

                    builder.Insert(0, BGEditorUtility.GetEntityName(owner));
                    entity = owner;
                }

                return builder.ToString();
            }

            private List<BGEntity> Provider() => pager.Filter(ProviderNoPager());

            private List<BGEntity> ProviderNoPager()
            {
                var result = meta.EntitiesToList(entities);
                if (Filter != null) result = result.Where(e => Filter(e)).ToList();
                return result;
            }

            public override void Gui()
            {
                BGEditorUtility.Horizontal(() =>
                {
                    GUILayout.FlexibleSpace();
                    BGEditorUtility.Toggle("Flatten hierarchy", true, b => switchFlattenHierarchy(), GUILayout.Width(125));
                    if (BGEditorUtility.Button("Clear value", 80)) onSelected(null);
                });

                BGEditorUtility.Horizontal(BGStyle.TableBack,() =>
                {
                    pager.Gui();
                    GUILayout.FlexibleSpace();
                });

                list.Gui();
            }
        }

        private class MetaChain : BGView
        {
            public Predicate<BGEntity> Filter;

            private readonly BGEntityList list;
            private readonly BGPager<BGEntity> pager;
            private readonly BGMetaNestedContract meta;
            private readonly List<BGMetaEntity> pathToTarget = new List<BGMetaEntity>();
            private readonly BGEntity[] currentPath;
            private readonly List<BGEntity> entities = new List<BGEntity>();
            private readonly Action<BGEntity> onSelected;
            private readonly Action switchFlattenHierarchy;

            private int currentPathIndex;

            public BGEntity Selected
            {
                get => list.Selected;
                set
                {
                    if (value == null) return;
                    if (value.MetaId != meta.Id) throw new BGException("Wrong meta");

                    var currentEntity = value;
                    for (var i = pathToTarget.Count - 1; i > 0; i--)
                    {
                        var owner = ((BGMetaNestedContract)pathToTarget[i]).GetOwner(currentEntity);
                        currentPath[i - 1] = owner;
                        currentEntity = owner;
                    }

                    currentPathIndex = pathToTarget.Count - 1;
                    InitList();
                    list.InitSelected(value);
                }
            }

            public MetaChain(BGMetaNestedContract meta, Action<BGEntity> onSelected, Action switchFlattenHierarchy)
            {
                this.meta = meta;
                this.onSelected = onSelected;
                this.switchFlattenHierarchy = switchFlattenHierarchy;
                pathToTarget.Add((BGMetaEntity)meta);

                //find root
                var currentMeta = meta.Owner;
                pathToTarget.Insert(0, currentMeta);
                while (currentMeta is BGMetaNestedContract nested)
                {
                    currentMeta = nested.Owner;
                    pathToTarget.Insert(0, currentMeta);
                    if (pathToTarget.Count > 100) throw new BGException("Recursive check: more than 100 nested metas");
                }

                currentPath = new BGEntity[pathToTarget.Count - 1];
                list = new BGEntityList((BGMetaEntity)meta, null);
                pager = new BGPager<BGEntity>();
                InitList();
            }

            private void InitList()
            {
                list.ClearSelected();

                var currentMeta = pathToTarget[currentPathIndex];
                list.Name = currentMeta.Name;
                if (currentPathIndex == 0)
                    list.Provider = () =>
                    {
                        var result = currentMeta.EntitiesToList(entities);
                        if (Filter != null) result = result.Where(e => Filter(e)).ToList();
                        return pager.Filter(result);
                    };
                else
                    list.Provider = () =>
                    {
                        var result = ((BGMetaNestedContract)currentMeta).GetNested(currentPath[currentPathIndex - 1]);
                        if (Filter != null) result = result.Where(e => Filter(e)).ToList();
                        return pager.Filter(result);
                    };

                if (currentPathIndex == pathToTarget.Count - 1)
                {
                    list.ExitGuiOnSelect = false;
                    list.OnSelect = e => onSelected(e);
                }
                else
                {
                    list.ExitGuiOnSelect = true;
                    list.OnSelect = e =>
                    {
                        currentPath[currentPathIndex] = e;
                        currentPathIndex++;
                        InitList();
                        GUIUtility.ExitGUI();
                    };
                }

                if (BGEditorUtility.IsMetaHasCustomNameField(currentMeta)) list.CustomNameProvider = BGEditorUtility.GetEntityName;
                else list.CustomNameProvider = null;
            }

            public override void Gui()
            {
                BGEditorUtility.Horizontal(() =>
                {
                    if (currentPathIndex > 0)
                    {
                        if (GUILayout.Button("Go back to " + BGEditorUtility.GetEntityName(currentPath[currentPathIndex - 1]), BGStyle.Button, GUILayout.ExpandWidth(true)))
                        {
                            //go back
                            currentPathIndex--;
                            InitList();
                            GUIUtility.ExitGUI();
                        }
                    }
                    else
                    {
                        GUILayout.Label("Choose parent object first", BGStyle.Attention);
                        GUILayout.FlexibleSpace();
                    }

                    BGEditorUtility.Toggle("Flatten hierarchy", false, b => switchFlattenHierarchy(), GUILayout.Width(125));
                    if (BGEditorUtility.Button("Clear value", 80))
                        //clear value
                        onSelected(null);
                });

                BGEditorUtility.Horizontal(BGStyle.TableBack,() =>
                {
                    pager.Gui();
                    GUILayout.FlexibleSpace();
                });

                list.Gui();
            }
        }
    }
}