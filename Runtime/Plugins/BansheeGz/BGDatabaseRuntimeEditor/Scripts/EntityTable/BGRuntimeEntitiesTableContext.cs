/*
<copyright file="BGRuntimeEntitiesTableContext.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using System.IO;

namespace Origine.BGDatabase
{
    public class BGRuntimeEntitiesTableContext
    {
        public readonly BGRuntimeEditorTableSettings simpleSettings;
        public readonly BGRuntimeDatabaseEditor.SettingsMode mode;
        public readonly BGRuntimeEditorHideGui hideGui;
        public readonly BGRuntimeDatabaseWindow.BGWindowParameters windowParameters;
        public readonly BGGUICustomization guiCustomization;
        public string file;
        public int defaultPageSize;

        public BGRuntimeEditorTableSettings SimpleSettings => simpleSettings;

        public BGRuntimeDatabaseWindow.BGWindowParameters WindowParameters => windowParameters;

        public BGRuntimeDatabaseEditor.SettingsMode Mode => mode;

        public BGRuntimeEntitiesTableContext(BGRuntimeDatabaseEditor.SettingsMode settingsMode,
            BGRuntimeEditorTableSettings simpleSettings,
            string file,
            string defaultSettings,
            BGRuntimeEditorHideGui hideGui, BGRuntimeDatabaseWindow.BGWindowParameters windowParameters,
            int defaultPageSize, BGGUICustomization guiCustomization)
        {
            mode = settingsMode;
            this.simpleSettings = simpleSettings;
            this.hideGui = hideGui;
            this.file = file;
            this.windowParameters = windowParameters;
            this.guiCustomization = guiCustomization;
            this.defaultPageSize = Math.Max(1, defaultPageSize);
            
            switch (mode)
            {
                case BGRuntimeDatabaseEditor.SettingsMode.Simple:
                    break;
                case BGRuntimeDatabaseEditor.SettingsMode.EditorFormat:
                    BGRuntimeEFSettings.Init(file, defaultSettings);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public TableFieldSettingsI GetFieldContext(BGId metaId, BGId fieldId)
        {
            switch (mode)
            {
                case BGRuntimeDatabaseEditor.SettingsMode.Simple:
                    return new TableFieldSettingsSimple(simpleSettings.Get(metaId), fieldId);
                case BGRuntimeDatabaseEditor.SettingsMode.EditorFormat:
                    return new TableFieldSettingsEditor(metaId, fieldId);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public void SetMetaState(string metaName, BGRuntimeEditorItemStateEnum state)
        {
            switch (mode)
            {
                case BGRuntimeDatabaseEditor.SettingsMode.Simple:
                    var meta = BGRepo.I[metaName];
                    if (meta == null) throw new Exception("Can not find meta with name [" + metaName + "]");
                    simpleSettings.Ensure(meta.Id).State = state;
                    simpleSettings.FireOnChange();
                    break;
                case BGRuntimeDatabaseEditor.SettingsMode.EditorFormat:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

        }

        public void SetFieldState(string metaName, string fieldName, BGRuntimeEditorItemStateEnum state)
        {
            switch (mode)
            {
                case BGRuntimeDatabaseEditor.SettingsMode.Simple:
                    var meta = BGRepo.I[metaName];
                    if (meta == null) throw new Exception("Can not find meta with name [" + metaName + "]");
                    var field = meta.GetField(fieldName);
                    simpleSettings.Ensure(meta.Id).Set(field.Id, new BGRuntimeEditorFieldSettings {State = state});
                    simpleSettings.FireOnChange();
                    break;
                case BGRuntimeDatabaseEditor.SettingsMode.EditorFormat:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public bool IsMetaHidden(BGId metaId)
        {
            switch (mode)
            {
                case BGRuntimeDatabaseEditor.SettingsMode.Simple:
                    var metaSettings = simpleSettings.Get(metaId);
                    return metaSettings != null && metaSettings.State == BGRuntimeEditorItemStateEnum.Hidden;
                case BGRuntimeDatabaseEditor.SettingsMode.EditorFormat:
                    return false;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        public int GetPageSize(BGId metaId)
        {
            switch (mode)
            {
                case BGRuntimeDatabaseEditor.SettingsMode.Simple:
                    return defaultPageSize;
                case BGRuntimeDatabaseEditor.SettingsMode.EditorFormat:
                    return BGRuntimeEFSettings.Model.EntityPagerSize;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        public void SetPageSize(BGId metaId, int pageSize)
        {
            switch (mode)
            {
                case BGRuntimeDatabaseEditor.SettingsMode.Simple:
                    defaultPageSize = pageSize;
                    break;
                case BGRuntimeDatabaseEditor.SettingsMode.EditorFormat:
                    BGRuntimeEFSettings.Model.EntityPagerSize = pageSize;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }


        public interface TableFieldSettingsI
        {
            float GetWidth();
            void SetWidth(float width);
            bool IsHidden { get; set; }
            bool IsDisabled { get;}
        }

        private class TableFieldSettingsSimple : TableFieldSettingsI
        {
            private readonly BGRuntimeEditorMetaSettings metaSettings;
            private readonly BGId fieldId;
            private float width=100;

            public TableFieldSettingsSimple(BGRuntimeEditorMetaSettings metaSettings, BGId fieldId)
            {
                this.metaSettings = metaSettings;
                this.fieldId = fieldId;
            }

            public float GetWidth()
            {
                return width;
            }

            public void SetWidth(float width)
            {
                this.width = width;
            }

            public bool IsHidden
            {
                get
                {
                    var fieldSettings = metaSettings?.Get(fieldId);
                    if (fieldSettings != null && fieldSettings.State == BGRuntimeEditorItemStateEnum.Hidden) return true;
                    return false;
                }
                set
                {
                    //not supported
                }
            }

            public bool IsDisabled
            {
                get
                {
                    if (metaSettings == null) return false;
                    var fieldSettings = metaSettings.Get(fieldId);

                    if (metaSettings.State == BGRuntimeEditorItemStateEnum.Disabled && (fieldSettings == null || fieldSettings.State != BGRuntimeEditorItemStateEnum.Enabled)) return true;
                    if (fieldSettings != null && fieldSettings.State == BGRuntimeEditorItemStateEnum.Disabled) return true;
                    return false;
                }
            }
        }

        private class TableFieldSettingsEditor : TableFieldSettingsI
        {
            private readonly BGId metaId;
            private readonly BGId fieldId;
            private float width;
            private bool hidden;

            public TableFieldSettingsEditor(BGId metaId, BGId fieldId)
            {
                this.metaId = metaId;
                this.fieldId = fieldId;
                width = BGRuntimeEFSettings.Model.GetColumnWidth(metaId, fieldId);
                var hiddenFieldsList = BGRuntimeEFSettings.Model.GetHiddenFieldsList(metaId);
                hidden = hiddenFieldsList!=null && hiddenFieldsList.Contains(fieldId);
            }

            public float GetWidth()
            {
                return (int) width;
            }

            public void SetWidth(float width)
            {
                this.width = width;
                BGRuntimeEFSettings.Model.SetColumnWidth(metaId, fieldId, width);
            }

            public bool IsHidden
            {
                get
                {
                    return hidden;
                }
                set
                {
                    hidden = value;
                    if (hidden) BGRuntimeEFSettings.Model.AddHiddenField(metaId, fieldId);
                    else BGRuntimeEFSettings.Model.RemoveHiddenField(metaId, fieldId);
                }
            }

            public bool IsDisabled => false;
        }


    }
}