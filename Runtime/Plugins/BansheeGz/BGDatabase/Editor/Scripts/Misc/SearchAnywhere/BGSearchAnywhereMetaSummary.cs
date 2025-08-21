using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGSearchAnywhereMetaSummary
    {
        private const int SummaryListCount = 3;

        
        internal readonly BGMetaEntity Meta;
        internal readonly List<BGEntity> Entities = new List<BGEntity>();
        private readonly BGEntityListTable table;
        private readonly Action<BGSearchAnywhereMetaSummary> onSwitchRequest;
        internal readonly List<BGEntity> SummaryList = new List<BGEntity>();

        public BGSearchAnywhereMetaSummary(BGMetaEntity meta, Action<BGSearchAnywhereMetaSummary> onSwitchRequest, 
            Action<Rect, BGEntity, BGField, BGEntityListTable.ColumnType> fieldDecorator)
        {
            this.onSwitchRequest = onSwitchRequest;
            Meta = meta;
            table = new BGEntityListTable(meta, true);
            table.FieldDecorator = fieldDecorator;
            table.Provider = () =>
            {
                if (Entities.Count <= 3) return Entities;
                SummaryList.Clear();
                SummaryList.AddRange(Entities.GetRange(0, SummaryListCount));
                return SummaryList;
            };
            table.UseScrollView = false;
            table.OnSelect = Locate;
        }

        public bool IsValid => !Meta.IsDeleted && Entities.All(entity => !entity.IsDeleted);
        public void Add(BGEntity entity) => Entities.Add(entity);

        public void Gui()
        {
            BGEditorUtility.Horizontal(() =>
            {
                GUILayout.Label(Meta.Name, BGStyle.TableName);
                if (Entities.Count > SummaryListCount)
                {
                    if(GUILayout.Button($"Showing {SummaryListCount} out of {Entities.Count}. See more >>", BGStyle.ButtonError)) onSwitchRequest?.Invoke(this);
                }
                GUILayout.FlexibleSpace();
            });
            table.Gui();
        }
        
        public static void Locate(BGEntity entity)
        {
            if (!BGRepoWindow.Active)
            {
                BGRepoWindow.Open();
                BGEditorUtility.InvokeDelayed(5, () => Navigate(entity), null);
            }
            else
            {
                BGRepoWindow.Instance.Focus();
                Navigate(entity);
            }
        }

        private static void Navigate(BGEntity entity)
        {
            BGEntityNavigation.RowPointer pointer;
            if (entity.Meta is BGMetaNestedContract nested)
            {
                var owner = nested.OwnerRelation[entity.Index];
                pointer = new BGEntityNavigation.NestedPointer(entity.MetaId, owner?.Id ?? BGId.Empty){EntityId = entity.Id};
            }
            else pointer = new BGEntityNavigation.RowPointer(entity.MetaId, entity.Id);
            BGRepoWindow.Instance.TabbedView.SelectedTab = 0;
            BGRepoWindow.Instance.TabbedView.PaneDatabase.Select(pointer);
        }
    }
}