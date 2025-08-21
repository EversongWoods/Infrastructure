using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGSearchAnywhereResult
    {
        private readonly List<BGSearchAnywhereMetaSummary> metas = new List<BGSearchAnywhereMetaSummary>();
        private SearchRequest lastRequest;
        public bool Empty => metas.Count == 0;
        private readonly BGScrollView.DefaultScrollView scrollView;
        private BGSearchAnywhereMetaDetails detailsMeta;
        private static Texture2D texture;

        private static Texture HighlightTexture => BGEditorUtility.Texture1X1(ref texture, () => new Color(0,1,0,0.1f));


        
        public BGSearchAnywhereResult()
        {
            scrollView = new BGScrollView.DefaultScrollView(() =>
            {
                foreach (var meta in metas)
                {
                    meta.Gui();
                    GUILayout.Space(4);
                }
            }, false, false);
        }

        public void RefreshIfNotValid()
        {
            var valid = metas.All(model => model.IsValid);
            if (valid) return;
            if (lastRequest == null)
            {
                metas.Clear();
                detailsMeta = null;
            }
            else Search(lastRequest);
        }

        public void Search(SearchRequest request)
        {
            lastRequest = request;
            metas.Clear();
            BGRepo.I.ForEachMeta(meta =>
            {
                BGSearchAnywhereMetaSummary metaResult = null;
                meta.ForEachEntity(entity =>
                {
                    if (!request.Comply(entity)) return;
                    
                    metaResult = metaResult ?? new BGSearchAnywhereMetaSummary(meta, SwitchToDetails, FieldDecorator);
                    metaResult.Add(entity);
                });
                if (metaResult != null) metas.Add(metaResult);
            });
            if (detailsMeta != null)
            {
                var targetSummary = metas.FirstOrDefault(summary => summary.Meta.Id == detailsMeta.Meta.Id);
                detailsMeta = targetSummary == null ? null : new BGSearchAnywhereMetaDetails(targetSummary, SwitchToSummary, FieldDecorator);
            }
        }

        private void FieldDecorator(Rect rect, BGEntity entity, BGField field, BGEntityListTable.ColumnType fieldType)
        {
            if (!BGEditorUtility.EventIsRepaint) return;
            var highlight = false;
            switch (fieldType)
            {
                case BGEntityListTable.ColumnType.Field:
                    if (lastRequest.Comply(entity, field)) highlight = true;
                    break;
                case BGEntityListTable.ColumnType.Id:
                    if (lastRequest.Comply(entity.Id)) highlight = true;
                    break;
            }
            if(highlight) GUI.DrawTexture(rect, HighlightTexture);
        }


        private void SwitchToDetails(BGSearchAnywhereMetaSummary meta) => detailsMeta = new BGSearchAnywhereMetaDetails(meta, SwitchToSummary, FieldDecorator);
        private void SwitchToSummary(BGSearchAnywhereMetaDetails meta) => detailsMeta = null;

        public void Gui()
        {
            if (!BGRepo.DefaultRepoLoaded) BGRepo.Load();
            if (!BGRepo.Ok) BGEditorUtility.HelpBox("It looks like the database can not be loaded. See more details in BGDatabase window", MessageType.Error);
            else
            {
                RefreshIfNotValid();
                if (Empty)
                {
                    if(lastRequest==null)BGEditorUtility.HelpBox("This utility searches for the provided value in all tables. " +
                                                                 "Enter the filter value and press the 'Search' button. " +
                                                                 "Click on the entity to navigate to it in the BGDatabase window.", MessageType.Info);
                    else
                    {
                        BGEditorUtility.HelpBox($"No rows were found using '{lastRequest.Filter}' filter value", MessageType.Warning);
                    }
                }
                else
                {
                    if (detailsMeta == null) scrollView.Gui();
                    else detailsMeta.Gui();
                    GUILayout.FlexibleSpace();
                }
            }
        }

        public class SearchRequest
        {
            private readonly string filter;
            private readonly bool skipIds;
            private readonly bool skipNames;
            private readonly bool skipNonStringFields;
            private readonly bool skipRelationFields;
            private readonly bool caseSensitive;

            public string Filter => filter;

            public SearchRequest(string filter, bool caseSensitive, bool skipIds, bool skipNames, bool skipNonStringFields, bool skipRelationFields)
            {
                this.filter = filter;
                this.caseSensitive = caseSensitive;
                this.skipIds = skipIds;
                this.skipNames = skipNames;
                this.skipNonStringFields = skipNonStringFields;
                this.skipRelationFields = skipRelationFields;
            }

            private StringComparison Culture => caseSensitive ? StringComparison.InvariantCulture : StringComparison.InvariantCultureIgnoreCase;

            public bool Comply(BGEntity entity)
            {
                if (Comply(entity.Id)) return true;
                var count = entity.Meta.CountFields;
                for (var i = 0; i < count; i++)
                {
                    var field = entity.Meta.GetField(i);
                    if (Comply(entity, field)) return true; 
                }

                return false;
            }

            public bool Comply(BGId entityId) => !skipIds && entityId.ToString().Contains(filter, caseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase);

            public bool Comply(BGEntity entity, BGField field)
            {
                switch (field)
                {
                    case BGFieldEntityNameContract nameField:
                    {
                        if (skipNames) return false;
                        break;
                    }
                    case BGFieldStringAContract stringField: break;
                    case BGAbstractRelationI relationField:
                    {
                        if (skipRelationFields || skipNonStringFields) return false;
                        break;
                    }
                    default:
                    {
                        if (skipNonStringFields) return false;
                        break;
                    }
                }

                var value = field.ToString(entity.Index);
                if (value == null) return false;
                if (!value.Contains(filter, Culture)) return false;
                
                return true;
            }
        }
    }
}