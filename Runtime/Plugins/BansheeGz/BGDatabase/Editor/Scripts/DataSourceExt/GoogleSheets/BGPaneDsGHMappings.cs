/*
<copyright file="BGPaneDsGHMappings.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneDsGHMappings : BGTabbedViewCompact
    {
        private readonly BGDsGoogleSheets ds;
        private readonly BGSyncNameMapConfigEditor nameMapConfigEditor = new BGSyncNameMapConfigEditor(true);
        private readonly BGSyncIdConfigEditor idConfigEditor = new BGSyncIdConfigEditor(true);
        private readonly BGSyncRelationsConfigEditor relationsEditor = new BGSyncRelationsConfigEditor(true);
        private readonly BGSyncHeaderRowConfigEditor headerRowsEditor = new BGSyncHeaderRowConfigEditor();

        public BGPaneDsGHMappings(BGDsGoogleSheets ds) : base(Array.Empty<string>(), Array.Empty<BGView>())
        {
            this.ds = ds;
            ExpandHeight = true;
            
            Add("Names mappings", new DefaultView(() =>
            {
                if (ds.NameMapConfigEnabled && ds.NameMapConfig == null) ds.NameMapConfig = new BGSyncNameMapConfig();
                nameMapConfigEditor.Gui(ds.NameMapConfig, ds.NameMapConfigEnabled, b =>
                {
                    ds.NameMapConfigEnabled = b;
                    BGSettingsEditor.FireChange();
                });
            }));
            Add("Rows mappings", new DefaultView(() =>
            {
                if (ds.IdConfigEnabled && ds.IdConfig == null) ds.IdConfig = new BGSyncIdConfig();
                idConfigEditor.Gui(ds.IdConfig, ds.IdConfigEnabled, b =>
                {
                    ds.IdConfigEnabled = b;
                    BGSettingsEditor.FireChange();
                });
            }));
            Add("References", new DefaultView(() =>
            {
                if (ds.RelationsConfigEnabled && ds.RelationsConfig == null) ds.RelationsConfig = new BGSyncRelationsConfig();
                relationsEditor.Gui(ds.RelationsConfig, ds.IdConfig, ds.RelationsConfigEnabled, b =>
                {
                    ds.RelationsConfigEnabled = b;
                    BGSettingsEditor.FireChange();
                    BGEditorUtility.ExitGui();
                });
            }));
            Add("Header rows", new DefaultView(() =>
            {
                if (ds.HeaderRowConfigEnabled && ds.HeaderRowConfig == null) ds.HeaderRowConfig = new BGSyncHeaderRowConfig();
                headerRowsEditor.Gui(ds.HeaderRowConfig, ds.HeaderRowConfigEnabled, b =>
                {
                    ds.HeaderRowConfigEnabled = b;
                    BGSettingsEditor.FireChange();
                    BGEditorUtility.ExitGui();
                });
            }));
        }
    }
}