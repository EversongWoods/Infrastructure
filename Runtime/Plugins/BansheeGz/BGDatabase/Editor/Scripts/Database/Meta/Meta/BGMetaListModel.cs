/*
<copyright file="BGMetaListModel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaListModel
    {
        private readonly BGMetaListViewModel model;

        private readonly List<MetaListItemModel> metas = new List<MetaListItemModel>();
        // private readonly Dictionary<BGId, List<SeparatorModel>> meta2SeparatorList = new Dictionary<BGId, List<SeparatorModel>>();

        private readonly bool skipHidden;

        public bool IsDefault => model == null;

        public List<MetaListItemModel> Metas => metas;

        public void Sort()
        {
            if (BGSettingsEditor.Model.MetasOrder == BGSettingsEditorModel.MetaOrderEnum.Alphabetical) metas.Sort((e1, e2) => string.CompareOrdinal(e1.Meta.Name, e2.Meta.Name));
            else if (BGSettingsEditor.Model.MetasOrder == BGSettingsEditorModel.MetaOrderEnum.Physical) metas.Sort((e1, e2) => e1.Meta.Index.CompareTo(e2.Meta.Index));
        }

        public BGMetaListModel(BGMetaListViewModel model, bool skipHidden)
        {
            this.model = model;
            this.skipHidden = skipHidden;
            if (model == null)
            {
                BGRepo.I.ForEachMeta(meta => metas.Add(new MetaListItemModel(meta)), BGMetaManagerA.IsTopLevel);
                Sort();
            }
            else
            {
                var processedMetas = new HashSet<BGMetaEntity>();
                if (model.Objects != null)
                {
                    foreach (var value in model.Objects)
                    {
                        if (string.IsNullOrEmpty(value)) continue;

                        var id = BGId.Parse(value);
                        if (!id.IsEmpty)
                        {
                            var meta = BGRepo.I.GetMeta(id);
                            if (meta == null || processedMetas.Contains(meta)) continue;
                            if (!BGMetaManagerA.IsTopLevel(meta)) continue;
                            var isHidden = model.IsHidden(meta);
                            if (skipHidden && isHidden) continue;
                            processedMetas.Add(meta);
                            metas.Add(new MetaListItemModel(meta) { Hidden = isHidden });
                        }
                        else
                        {
                            if (value.Length < 2 || !value.StartsWith("S.", StringComparison.Ordinal)) continue;
                            metas.Add(new MetaListItemModel(value.Length == 2 ? "No name" : value.Substring(2)));
                        }
                    }
                }

                //add metas, which are not in model.Object 
                BGRepo.I.ForEachMeta(meta => metas.Add(new MetaListItemModel(meta)),
                    meta => BGMetaManagerA.IsTopLevel(meta) && !processedMetas.Contains(meta) && (!skipHidden || !model.IsHidden(meta)));
            }
        }

        /*
        public void SetHidden(BGMetaEntity meta, bool hidden)
        {
            if (IsDefault) return;
            model.Hidden = model.Hidden ?? new List<string>();
            model.Hidden.RemoveAll(s => string.Equals(s, meta.Id.ToString()));
            if (hidden) model.Hidden.Add(meta.Id.ToString());
            BGSettingsEditor.FireChange();
        }
        */

        public void Flush()
        {
            //just in case
            if (!IsDefault && skipHidden) throw new Exception("Can not do it because hidden metas was skipped");

            if (!IsDefault)
            {
                model.Objects = new List<string>();
                model.Hidden = new List<string>();
                foreach (var meta in metas)
                {
                    if (meta.IsSeparator) model.Objects.Add(meta.SeparatorNameForModel);
                    else
                    {
                        var metaId = meta.Meta.Id.ToString();
                        model.Objects.Add(metaId);
                        if (meta.Hidden) model.Hidden.Add(metaId);
                    }
                }

                BGSettingsEditor.FireChange();
            }
        }

        public MetaListItemModel Get(BGId metaId) => Metas.Find(item => !item.IsSeparator && item.Meta.Id == metaId);

        public class MetaListItemModel : BGObject, BGListView<MetaListItemModel>.BGListViewItemSelectable
        {
            public string SeparatorName;
            public readonly BGMetaEntity Meta;
            public bool IsSeparator => Meta == null;

            public bool Hidden;

            public MetaListItemModel(BGMetaEntity meta) : base(meta.Id) => Meta = meta;

            public MetaListItemModel(string separatorName) : base(BGId.NewId) => SeparatorName = separatorName;

            public string SeparatorNameForModel => SeparatorName == null ? "S." : "S." + SeparatorName;

            public void SetHidden(bool hidden)
            {
                Hidden = hidden;
                BGSettingsEditor.FireChange();
            }

            public bool CanBeSelected(MetaListItemModel t) => !IsSeparator;
        }
    }
}