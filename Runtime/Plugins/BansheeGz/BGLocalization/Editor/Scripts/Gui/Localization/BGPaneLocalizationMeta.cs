/*
<copyright file="BGPaneLocalizationMeta.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneLocalizationMeta : BGPaneEntityMeta
    {
        private readonly bool manageEntities;
        private readonly bool manageFields;
        protected override string Warning
        {
            get
            {
                if (!manageEntities && !manageFields) return null;
                return "This meta manages its own " + (manageFields ? "fields" : "") + (manageEntities ? manageFields ? " and entities":" entities" : "");
            }
        }

        protected override bool Init()
        {
            if(!base.Init()) return false;
            if(manageFields) FieldsTable.OnAdd = null;
            return true;
        }

        public BGPaneLocalizationMeta(BGMetaLocalizationA meta, bool manageEntities, bool manageFields) : base(meta)
        {
            this.manageEntities = manageEntities;
            this.manageFields = manageFields;
        }
        
        

        protected override void AdditionalFields()
        {
            base.AdditionalFields();
            using (BGUsingEditor.DisableGUI(true))
            {
                using (BGUsingEditor.LabelWidth(80))
                {
                    EditorGUILayout.DelayedTextField("Field Type", BGLocaleFieldAttribute.Get(((BGMetaLocalizationA)Meta).FieldType).Name, BGStyle.Editor_textField);
                }
            }
        }
    }
}