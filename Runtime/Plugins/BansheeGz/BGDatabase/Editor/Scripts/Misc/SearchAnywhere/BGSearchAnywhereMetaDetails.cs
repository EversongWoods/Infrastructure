using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGSearchAnywhereMetaDetails
    {
        private const int SummaryListCount = 3;
        
        private readonly Action<BGSearchAnywhereMetaDetails> onSwitchRequest;
        private readonly BGSearchAnywhereMetaSummary meta;
        private readonly BGEntityListTable table;
        private readonly BGPager<BGEntity> pager;
        internal readonly BGMetaEntity Meta;
        public BGSearchAnywhereMetaDetails(BGSearchAnywhereMetaSummary meta, 
            Action<BGSearchAnywhereMetaDetails> onSwitchRequest, Action<Rect, BGEntity, BGField, BGEntityListTable.ColumnType> fieldDecorator)
        {
            this.meta = meta;
            this.onSwitchRequest = onSwitchRequest;
            
            Meta = meta.Meta;
            pager = new BGPager<BGEntity>(() => meta.Entities.Count);
            table = new BGEntityListTable(meta.Meta, true);
            table.FieldDecorator = fieldDecorator;
            table.Provider = () => pager.Filter(meta.Entities);
            table.Provider();
            table.OnSelect = BGSearchAnywhereMetaSummary.Locate;
        }

        public void Gui()
        {
            BGEditorUtility.Horizontal(() =>
            {
                if(BGEditorUtility.Button("<< Back to summary")) onSwitchRequest?.Invoke(this);
                GUILayout.Label(Meta.Name, BGStyle.TableName);
                pager.Gui();
                GUILayout.FlexibleSpace();
            });
            table.Gui();
        }
    }
}