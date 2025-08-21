/*
<copyright file="BGPaneDsGoogleSheets.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [DS(DataSourceType = typeof(BGDsGoogleSheets))]
    public partial class BGPaneDsGoogleSheets : BGPaneDs
    {
        private BGTabbedViewCompact tabbedView;

        private BGSyncDisabledConfigEditor disabledConfigEditor;

        public override void Gui()
        {
            var ds = (BGDsGoogleSheets)model.DataSource;

            if (tabbedView == null)
            {
                disabledConfigEditor = new BGSyncDisabledConfigEditor(ds.DisabledConfig ?? (ds.DisabledConfig = new BGSyncDisabledConfig()), BGSettingsEditor.FireChange);
 
                tabbedView = new BGTabbedViewCompact(new[] { "Main", "JSON view", "Mappings", "Disabled config", "Misc" },
                    new BGView[]
                    {
                        new BGPaneDsGHMain(ds),
                        GetJsonView(ds),
                        new BGPaneDsGHMappings(ds),
                        new DefaultView(() => disabledConfigEditor.Gui()),
                        new BGPaneDsGHMisc(ds),
                    }
                )
                {
                    ExpandHeight = true
                };
            }
            GUILayout.Space(6);
            tabbedView.Gui();
        }
    }
}