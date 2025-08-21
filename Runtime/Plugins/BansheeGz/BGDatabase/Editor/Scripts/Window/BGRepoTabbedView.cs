/*
<copyright file="BGRepoTabbedView.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGRepoTabbedView : BGTabbedView
    {
        private readonly BGSplitPaneDatabase paneDatabase;
        private readonly BGSplitPaneMeta paneConfig;
        private readonly BGMergeMasterPane mergePane;
        private bool eventHandlersAdded;
        private CurrentMetaChangeRequest changeMetaRequest;

        public BGSplitPaneDatabase PaneDatabase => paneDatabase;

        public BGSplitPaneMeta PaneConfig => paneConfig;

        private bool doNotSyncActiveTable;

        public bool DoNotSyncActiveTable
        {
            set => doNotSyncActiveTable = value;
        }

        public BGRepoTabbedView() : base(new[] { "Database", "Configuration", "Scene Explorer", "Merge Tool", "Export/Import", "Plugins", "Addons", "Settings" }, new BGView[8])
        {
            var count = 0;
            Views[count++] = paneDatabase = new BGSplitPaneDatabase();
            Views[count++] = paneConfig = new BGSplitPaneMeta();
            Views[count++] = new BGSplitPaneSceneExplorer();
            Views[count++] = mergePane = new BGMergeMasterPane();
            Views[count++] = new BGSplitPaneSync();
            Views[count++] = new BGSplitPanePlugins();
            Views[count++] = new BGSplitPaneAddon();
            Views[count] = new BGSplitPaneSettings();

            OnChange += TabChanged;
            paneDatabase.OnChange += DatabaseMetaChanged;
            paneConfig.OnChange += ConfigMetaChanged;

            doNotSyncActiveTable = BGEditorPrefs.DoNotSyncActiveTable;
        }

        private void OnRepoChange(object sender, BGEventArgsMeta e)
        {
            paneConfig.ResetRequest();
        }

        private void OnBatch(object sender, BGEventArgsBatch e)
        {
            if (!e.StructureChange) return;
            paneConfig.ResetRequest();
        }

        private void TabChanged()
        {
            if (doNotSyncActiveTable) return;
            switch (SelectedTab)
            {
                case 0:
                {
                    if (changeMetaRequest?.isConfig == true)
                    {
                        var meta = BGRepo.I.GetMeta(changeMetaRequest.metaId);
                        if (meta != null)
                        {
                            var tries = 0;
                            while (meta is BGMetaNestedContract nested && tries++ < 1000) meta = nested.Owner;
                            if(!(meta is BGMetaNestedContract)) paneDatabase.Select(new BGEntityNavigation.RowPointer(meta.Id));
                        }
                    }
                    changeMetaRequest = null;
                    break;
                }
                case 1:
                    if (changeMetaRequest?.isConfig == false)
                    {
                        var meta = BGRepo.I.GetMeta(changeMetaRequest.metaId);
                        if (meta != null) paneConfig.SelectAndNavigate(meta);
                        changeMetaRequest = null;
                        
                    }

                    break;
            }
        }

        private void ConfigMetaChanged(BGMetaObject obj)
        {
            if (doNotSyncActiveTable) return;
            if (!(obj is BGMetaEntity meta)) return;
            changeMetaRequest = new CurrentMetaChangeRequest { metaId = meta.Id, isConfig = true };
        }

        public void DatabaseMetaChanged(BGMetaEntity meta)
        {
            if (doNotSyncActiveTable) return;
            if (meta == null) changeMetaRequest = null;
            else
            {
                changeMetaRequest = new CurrentMetaChangeRequest { metaId = meta.Id };
            }
            
        }

        public override void Dispose()
        {
            base.Dispose();

            OnChange -= TabChanged;
            paneDatabase.OnChange -= DatabaseMetaChanged;
            paneConfig.OnChange -= ConfigMetaChanged;
            
            BGRepo.I.Events.OnBatchUpdate -= OnBatch;
            BGRepo.I.Events.OnRepoStructureChange -= OnRepoChange;
	        eventHandlersAdded = false;

        }

        private class CurrentMetaChangeRequest
        {
            public bool isConfig;
            public BGId metaId;
        }

        public void OnReload() => mergePane?.OnReload();

        public override void Toolbar()
        {
            if (!eventHandlersAdded)
            {
                eventHandlersAdded = true;
                BGRepo.I.Events.OnBatchUpdate += OnBatch;
                BGRepo.I.Events.OnRepoStructureChange += OnRepoChange;
            }
            base.Toolbar();
        }
    }
}