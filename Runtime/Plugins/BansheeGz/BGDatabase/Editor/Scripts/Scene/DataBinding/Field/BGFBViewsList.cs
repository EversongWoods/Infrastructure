using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    internal class BGFBViewsList : BGFBCloseableList<BGMetaView>
    {
        private readonly BGFBFilter<BGMetaView> filter = new BGFBFilter<BGMetaView>((meta, s) => meta.Name.IndexOf(s, StringComparison.OrdinalIgnoreCase) != -1);

        public BGFBViewsList(BGMetaView selected, Predicate<BGMetaView> viewFilter = null) : base("Meta", null, selected)
        {
            Provider = () =>
            {
                var views = BGRepo.I.FindViews(null, viewFilter);
                views = filter.DoFilter(views);
                views.Sort((m1, m2) => string.CompareOrdinal(m1.Name, m2.Name));
                return views;
            };
            CustomNameProvider = MetaNameProvider;
            Selected = selected;
            HeightProvider = () => BGEditorDataBinderFieldGo.DefaultListHeight;
        }

        private static string MetaNameProvider(BGMetaView t) => t == null ? "None" : t.Name;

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