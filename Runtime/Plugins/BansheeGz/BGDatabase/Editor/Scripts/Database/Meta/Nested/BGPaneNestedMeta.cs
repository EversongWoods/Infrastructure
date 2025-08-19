/*
<copyright file="BGPaneNestedMeta.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneNestedMeta : BGPaneEntityMeta
    {
        protected override bool DuplicateSupported => false;

        public BGPaneNestedMeta(BGMetaNested meta) : base(meta)
        {
        }

        protected override void AddMetaTools(GenericMenu menu)
        {
            menu.AddItem(new GUIContent("Sort rows, according to parent row index"), false, () =>
            {
                var entities = Meta.FindEntities(null);
                var nestedMeta = (BGMetaNested)Meta;
                var relation = nestedMeta.OwnerRelation;
                entities.Sort((e1, e2) =>
                {
                    var parent1 = relation[e1.Index];
                    var parent2 = relation[e2.Index];
                    if (parent1 == null && parent2 == null) return e1.Index.CompareTo(e2.Index);
                    if (parent1 == null) return -1;
                    if (parent2 == null) return 1;
                    if (parent1.Index == parent2.Index) return e1.Index.CompareTo(e2.Index);
                    return parent1.Index.CompareTo(parent2.Index);
                });
                for (var i = 0; i < entities.Count; i++)
                {
                    var entity = entities[i];
                    if(entity.Index != i) Meta.SwapEntities(entity.Index, i);
                }

                BGEditorUtility.ShowInfo("$ rows are sorted successfully", entities.Count);
            });
        }
    }
}