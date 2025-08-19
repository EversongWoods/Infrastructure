/*
<copyright file="BGMetaListModel.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaListModel
    {
        private readonly BGMetaListViewModel model;
        private readonly List<BGMetaEntity> metas = new List<BGMetaEntity>();
        private readonly Dictionary<BGId, List<SeparatorModel>> meta2SeparatorList = new Dictionary<BGId, List<SeparatorModel>>();

        private readonly bool skipHidden;

        public bool IsDefault => model == null;

        public List<BGMetaEntity> Metas => metas;

        public BGMetaListModel(BGMetaListViewModel model, bool skipHidden)
        {
            this.model = model;
            this.skipHidden = skipHidden;
            if (model == null)
            {
                BGRepo.I.ForEachMeta(meta => metas.Add(meta), BGMetaManagerA.IsTopLevel);
                SortAlphabetically(metas);
            }
            else
            {
                var processedMetas = new HashSet<BGMetaEntity>();
                var separatorsList = new List<SeparatorModel>();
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
                            if (skipHidden && model.IsHidden(meta)) continue;
                            processedMetas.Add(meta);
                            metas.Add(meta);
                            if (separatorsList.Count != 0)
                            {
                                meta2SeparatorList.Add(meta.Id, new List<SeparatorModel>(separatorsList));
                                separatorsList.Clear();
                            }
                        }
                        else
                        {
                            var separator = GetSeparatorModel(value);
                            if (separator == null) continue;
                            separatorsList.Add(separator);
                        }
                    }

                    if (separatorsList.Count != 0) meta2SeparatorList.Add(BGId.Empty, new List<SeparatorModel>(separatorsList));
                }

                BGRepo.I.ForEachMeta(meta => metas.Add(meta), meta => BGMetaManagerA.IsTopLevel(meta) && !processedMetas.Contains(meta) && (!skipHidden || !model.IsHidden(meta)));
            }
        }

        public bool IsHidden(BGMetaEntity meta)
        {
            return !IsDefault && model.IsHidden(meta);
        }

        public void SetHidden(BGMetaEntity meta, bool hidden)
        {
            if (IsDefault) return;
            model.Hidden = model.Hidden ?? new List<string>();
            model.Hidden.RemoveAll(s => string.Equals(s, meta.Id.ToString()));
            if (hidden) model.Hidden.Add(meta.Id.ToString());
            BGSettingsEditor.FireChange();
        }

        public List<SeparatorModel> GetSeparators(BGMetaEntity meta)
        {
            if (meta2SeparatorList.Count == 0) return null;
            var metaId = meta?.Id ?? BGId.Empty;
            if (!meta2SeparatorList.TryGetValue(metaId, out var separators)) return null;
            return separators;
        }

        public void Flush()
        {
            //just in case
            if (!IsDefault && skipHidden) throw new Exception("Can not do it cause hidden metas was skipped");

            if (!IsDefault)
            {
                model.Objects = new List<string>();
                foreach (var meta in metas)
                {
                    AddSeparators(GetSeparators(meta));

                    model.Objects.Add(meta.Id.ToString());
                }

                AddSeparators(GetSeparators(null));

                BGSettingsEditor.FireChange();
            }
        }

        private void AddSeparators(List<SeparatorModel> separators)
        {
            if (separators == null) return;

            foreach (var separator in separators) model.Objects.Add(GetSeparator(separator));
        }

        public void FromList(List<BGObject> objects)
        {
            metas.Clear();
            meta2SeparatorList.Clear();
            var separators = new List<SeparatorModel>();
            foreach (var o in objects)
                if (o is SeparatorModel separatorModel) separators.Add(separatorModel);
                else
                {
                    var meta = (BGMetaEntity)o;
                    if (separators.Count != 0)
                    {
                        meta2SeparatorList.Add(meta.Id, new List<SeparatorModel>(separators));
                        separators.Clear();
                    }

                    metas.Add(meta);
                }

            if (separators.Count != 0) meta2SeparatorList.Add(BGId.Empty, new List<SeparatorModel>(separators));
        }

        private static SeparatorModel GetSeparatorModel(string value)
        {
            if (value == null || value.Length < 2) return null;
            if (!value.StartsWith("S.", StringComparison.Ordinal)) return null;
            if (value.Length == 2) return new SeparatorModel("No name");
            return new SeparatorModel(value.Substring(2));
        }

        private static string GetSeparator(SeparatorModel value)
        {
            if (value == null) return "S.";
            return "S." + value.Name;
        }

        private static void SortAlphabetically(List<BGMetaEntity> list)
        {
            if (list.Count > 1) list.Sort((e1, e2) => string.CompareOrdinal(e1.Name, e2.Name));
        }

        public class SeparatorModel : BGObject, BGObjectWithNameI
        {
            public string Name { get; set; }

            public SeparatorModel(string name) : base(BGId.NewId)
            {
                Name = name;
            }
        }

        public void AddSeparator(BGMetaEntity meta, string value)
        {
            var separators = GetSeparators(meta);
            if (separators == null)
            {
                separators = new List<SeparatorModel>();
                meta2SeparatorList.Add(meta.Id, separators);
            }

            separators.Add(new SeparatorModel(value));
        }
    }
}