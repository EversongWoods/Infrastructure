/*
<copyright file="BGFBMetasList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    internal class BGFBMetasList : BGFBCloseableList<BGMetaEntity>
    {
        private readonly BGFBFilter<BGMetaEntity> filter = new BGFBFilter<BGMetaEntity>((meta, s) => meta.Name.IndexOf(s, StringComparison.OrdinalIgnoreCase) != -1);

        public BGFBMetasList(BGMetaEntity selected, Predicate<BGMetaEntity> metaFilter = null) : base("Meta", null, selected)
        {
            Provider = () =>
            {
                var metas = BGRepo.I.FindMetas(null, metaFilter);
                metas = filter.DoFilter(metas);
                metas.Sort((m1, m2) => string.CompareOrdinal(m1.Name, m2.Name));
                return metas;
            };
            CustomNameProvider = MetaNameProvider;
            Selected = selected;
            HeightProvider = () => BGEditorDataBinderFieldGo.DefaultListHeight;
        }

        private static string MetaNameProvider(BGMetaEntity t) => t == null ? "None" : t.Name;

        public override void Gui()
        {
            using (BGUsingEditor.DisableGUI(Selected == null))
            {
                if (GUILayout.Button("Clear value", BGStyle.Button)) Selected = null;
            }

            filter.Gui();

            base.Gui();
        }
    }
}