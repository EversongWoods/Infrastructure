/*
<copyright file="BGMetaCustomToolProviderLocalization.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaCustomToolProviderLocalization : BGMetaCustomToolProvider
    {
        public override BGMetaCustomTool[] GetTools(BGMetaEntity meta)
        {
            switch (meta)
            {
                case BGMetaLocalizationSingleValue localeS:
                    if (localeS.FieldType == typeof(BGFieldLocaleString)) return new BGMetaCustomTool[] { new BGMetaCustomToolLocaleSString2Text(localeS) };
                    if (localeS.FieldType == typeof(BGFieldLocaleText)) return new BGMetaCustomTool[] { new BGMetaCustomToolLocaleSText2String(localeS) };
                    break;
                case BGMetaLocalization locale:
                    if (locale.FieldType == typeof(BGFieldLocaleString)) return new BGMetaCustomTool[] { new BGMetaCustomToolLocaleString2Text(locale) };
                    if (locale.FieldType == typeof(BGFieldLocaleText)) return new BGMetaCustomTool[] { new BGMetaCustomToolLocaleText2String(locale) };
                    break;
            }

            return null;
        }
    }

    abstract class BGMetaCustomToolA : BGMetaCustomTool
    {
        protected readonly BGMetaLocalizationA meta;
        protected readonly BGAddonLocalization addon;

        protected abstract Type TargetFieldType { get; }

        public BGMetaCustomToolA(BGMetaLocalizationA meta) : base(meta)
        {
            this.meta = meta;
            this.addon = meta.Repo.Addons.Get<BGAddonLocalization>();
        }

        public override void Run()
        {
            if (!BGEditorUtility.Confirm("Are you sure you want to convert table's field type?")) return;
            BGEditorUtility.CatchException(() => meta.Repo.Transaction(RunInternal));
        }

        protected abstract void RunInternal();

        protected BGField<string> CreateLocaleField(Type fieldType, string fieldName, BGId id)
        {
            // var field = BGUtil.Create<BGField>(fieldType, true, meta, localeName);
            // field.System = true;

            var field = BGField.Create(meta, fieldType.AssemblyQualifiedName, id, fieldName, (string)null, true, null, null, false);
            return (BGField<string>)field;
        }

        //keep all string values
        protected List<LocaleData> LoadStringValues()
        {
            var list = new List<LocaleData>();
            var allLocales = addon.Locales;
            foreach (var locale in allLocales)
            {
                var field = meta.GetField<string>(locale.Name);
                if (!BGLocalizationReposCache.IsLoaded(locale.Name)) BGLocalizationReposCache.Load((BGFieldLocaleA<string>)field);
                var localeData = new LocaleData(locale, field);
                list.Add(localeData);

                meta.ForEachEntity(entity =>
                {
                    localeData.values[entity.Index] = field[entity.Index];
                    localeData.rowIds[entity.Index] = entity.Id;
                });
            }

            return list;
        }

        //change meta field type
        protected void ChangeFieldType() => BGPrivate.SetProperty(meta, "FieldType", TargetFieldType);

        //delete old field and create new field with different type
        protected void RecreateFields(List<LocaleData> list)
        {
            //recreate locale field
            foreach (var localeData in list)
            {
                localeData.field.Delete();
                CreateLocaleField(TargetFieldType, localeData.locale.Name, localeData.field.Id);
            }

            //recreate delegate metas
            BGLocalizationReposCache.ForEachLoadedLocale((locale, localeRepo) =>
            {
                var field = meta.GetField(locale);
                localeRepo.GetMeta(meta.Id)?.Delete();
                BGLocalizationSaveManager.Sync(localeRepo, field);
            });
        }

        protected class LocaleData
        {
            public readonly BGEntity locale;
            public readonly BGField field;
            public readonly string[] values;
            public readonly BGId[] rowIds;

            public LocaleData(BGEntity locale, BGField field)
            {
                this.locale = locale;
                this.field = field;
                values = new string[field.Meta.CountEntities];
                rowIds = new BGId[field.Meta.CountEntities];
            }
        }
    }

    abstract class BGMetaCustomToolLocaleS : BGMetaCustomToolA
    {
        public BGMetaCustomToolLocaleS(BGMetaLocalizationSingleValue meta) : base(meta)
        {
        }

        protected override void RunInternal()
        {
            //gather data
            var list = LoadStringValues();

            ChangeFieldType();

            RecreateFields(list);

            //set data
            foreach (var localeData in list)
            {
                var field = meta.GetField<string>(localeData.locale.Name);
                var values = localeData.values;
                for (var i = 0; i < values.Length; i++) field[i] = values[i];
            }
        }
    }

    class BGMetaCustomToolLocaleSString2Text : BGMetaCustomToolLocaleS
    {
        public BGMetaCustomToolLocaleSString2Text(BGMetaLocalizationSingleValue meta) : base(meta)
        {
        }

        public override string Name => "Convert field type [string->text]";
        protected override Type TargetFieldType => typeof(BGFieldLocaleText);
    }

    class BGMetaCustomToolLocaleSText2String : BGMetaCustomToolLocaleS
    {
        public BGMetaCustomToolLocaleSText2String(BGMetaLocalizationSingleValue meta) : base(meta)
        {
        }

        public override string Name => "Convert field type [text->string]";
        protected override Type TargetFieldType => typeof(BGFieldLocaleString);
    }


    abstract class BGMetaCustomToolLocale : BGMetaCustomToolA
    {
        protected abstract Type TargetLocalizedFieldType { get; }

        protected BGMetaCustomToolLocale(BGMetaLocalization meta) : base(meta)
        {
        }

        protected override void RunInternal()
        {
            //ID values
            var inboundLocaleRelations2Ids = new List<Tuple<BGFieldLocalizedA<string>, BGId[], string[]>>();
            var inboundRelations2CloneWithValues = new List<Tuple<BGAbstractRelationI, BGAbstractRelationI>>();
            var relations = meta.RelationsInbound;
            foreach (var relation in relations)
            {
                if (relation is BGFieldLocalizedI localized)
                {
                    if(!(relation is BGFieldLocalizedA<string> field)) continue;
                    var values = new BGId[field.Meta.CountEntities];
                    var names = new string[field.Meta.CountEntities];
                    field.Meta.ForEachEntity(entity =>
                    {
                        //make sure the related row is initialized
                        names[entity.Index] = field.GetTo(entity.Index).Name;
                        values[entity.Index] = field.GetStoredValue(entity.Index);
                    });

                    inboundLocaleRelations2Ids.Add(new Tuple<BGFieldLocalizedA<string>, BGId[], string[]>(field, values, names));
                }
                else
                {
                    var relationField = ((BGField)relation);
                    var clonedRelation = relationField.Meta.CloneTo(new BGRepo(), null, f => f.Id == relationField.Id, true).GetField(relationField.Id);
                    inboundRelations2CloneWithValues.Add(new Tuple<BGAbstractRelationI, BGAbstractRelationI>(relation, (BGAbstractRelationI) clonedRelation));
                }
            }

            //gather data
            var list = LoadStringValues();


            ChangeFieldType();

            RecreateFields(list);

            //restore localized field
            foreach (var tuple in inboundLocaleRelations2Ids)
            {
                var field = tuple.Item1;
                //this will also delete the related rows
                var relatedMeta = field.Meta;
                field.Delete();
                //create new field
                var newField = (BGFieldLocalizedA<string>)BGField.Create(relatedMeta, TargetLocalizedFieldType.AssemblyQualifiedName, field.Id, field.Name, field.ConfigToString(), field.System, null,
                    null, false);
                var values = tuple.Item2;
                var names = tuple.Item3;
                for (var i = 0; i < values.Length; i++)
                {
                    newField.SetStoredValue(i, values[i]);
                    //make sure the row is created
                    newField.GetTo(i).Name = names[i];
                }
            }
            
            // restore relations
            foreach (var tuple in inboundRelations2CloneWithValues)
            {
                var targetField = (BGField)tuple.Item1;
                var sourceField = (BGField)tuple.Item2;
                targetField.Meta.ForEachEntity(targetEntity =>
                {
                    var sourceEntity = sourceField.Meta.GetEntity(targetEntity.Id);
                    if (sourceEntity == null) return;
                    targetField.CopyValue(sourceField, sourceEntity.Id, sourceEntity.Index, targetEntity.Id);
                });
            }

            //restore string data
            foreach (var localeData in list)
            {
                var field = meta.GetField<string>(localeData.locale.Name);
                var values = localeData.values;
                var ids = localeData.rowIds;
                for (var i = 0; i < values.Length; i++) field[ids[i]] = values[i];
            }
        }
    }

    class BGMetaCustomToolLocaleString2Text : BGMetaCustomToolLocale
    {
        public BGMetaCustomToolLocaleString2Text(BGMetaLocalization meta) : base(meta)
        {
        }

        public override string Name => "Convert field type [string->text]";
        protected override Type TargetFieldType => typeof(BGFieldLocaleText);
        protected override Type TargetLocalizedFieldType => typeof(BGFieldLocalizedText);
    }

    class BGMetaCustomToolLocaleText2String : BGMetaCustomToolLocale
    {
        public BGMetaCustomToolLocaleText2String(BGMetaLocalization meta) : base(meta)
        {
        }

        public override string Name => "Convert field type [text->string]";
        protected override Type TargetFieldType => typeof(BGFieldLocaleString);
        protected override Type TargetLocalizedFieldType => typeof(BGFieldLocalizedString);
    }
}