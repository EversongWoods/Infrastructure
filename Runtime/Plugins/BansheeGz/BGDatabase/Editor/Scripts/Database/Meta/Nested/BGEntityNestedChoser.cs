/*
<copyright file="BGEntityNestedChoser.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGEntityNestedChoser : BGMetaManagerA.EntityChoser
    {
        private Action<BGEntity> selected;
        private readonly MetaChain metaChain;

        public override Action<BGEntity> OnSelect
        {
            set => selected = value;
        }

        public override BGEntity Selected
        {
            set => metaChain.Selected = value;
        }

        public override Predicate<BGEntity> Filter
        {
            set => metaChain.Filter = value;
        }

        public BGEntityNestedChoser(BGMetaEntity meta)
        {
            metaChain = new MetaChain((BGMetaNested)meta, e =>
            {
                selected?.Invoke(e);
            });
        }

        public override void Gui()
        {
            metaChain.Gui();
        }

        private class MetaChain : BGVerticalPane
        {
            public Predicate<BGEntity> Filter;

            private readonly BGEntityList list;
            private readonly BGPager<BGEntity> pager;
            private readonly BGMetaNested meta;
            private readonly List<BGMetaEntity> pathToTarget = new List<BGMetaEntity>();
            private readonly BGEntity[] currentPath;
            private readonly List<BGEntity> entities = new List<BGEntity>();
            private readonly Action<BGEntity> onSelected;

            private int currentPathIndex;

            public BGEntity Selected
            {
                set
                {
                    if (value == null) return;
                    if (value.MetaId != meta.Id) throw new BGException("Wrong meta");

                    var currentEntity = value;
                    for (var i = pathToTarget.Count - 1; i > 0; i--)
                    {
                        var owner = ((BGMetaNested)pathToTarget[i]).GetOwner(currentEntity);
                        currentPath[i - 1] = owner;
                        currentEntity = owner;
                    }

                    currentPathIndex = pathToTarget.Count - 1;
                    InitList();
                    list.InitSelected(value);
                }
            }

            public MetaChain(BGMetaNested meta, Action<BGEntity> onSelected)
            {
                this.meta = meta;
                this.onSelected = onSelected;
                pathToTarget.Add(meta);

                //find root
                var currentMeta = meta.Owner;
                pathToTarget.Insert(0, currentMeta);
                while (currentMeta is BGMetaNested nested)
                {
                    currentMeta = nested.Owner;
                    pathToTarget.Insert(0, currentMeta);
                    if (pathToTarget.Count > 100) throw new BGException("Recursive check: more than 100 nested metas");
                }

                currentPath = new BGEntity[pathToTarget.Count - 1];
                list = new BGEntityList(meta, null);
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
                        var result = ((BGMetaNested)currentMeta).GetNested(currentPath[currentPathIndex - 1]);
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
                        if (BGEditorUtility.Button("Go back to " + BGEditorUtility.GetEntityName(currentPath[currentPathIndex - 1])))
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

                    if (BGEditorUtility.Button("Clear", 60))
                        //clear value
                        onSelected(null);
                });

                pager.Gui();
                list.Gui();
            }
        }
    }
}