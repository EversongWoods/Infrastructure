/*
<copyright file="BGMergeFieldAdded.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeFieldAdded : BGMergeFieldA
    {
        public override OperationEnum Operation => OperationEnum.Added;

        public BGMergeFieldAdded(BGRepo repo, BGField field) : base(repo, field.Meta.Repo, field)
        {
        }

        public override string Details
        {
            get
            {
                var descriptor = BGUtil.GetAttribute<BGField.FieldDescriptor>(Field.GetType());
                return descriptor != null ? descriptor.Name : Field.GetType().Name;
            }
        }

        public override void Apply()
        {
            BGMergeMetaA.Check(Field, "field");
            var meta = Repo.GetMeta(Field.MetaId);
            BGEditorUtility.Throw(meta == null, "Can not add field: meta $ is not found", Field.MetaName);
            BGEditorUtility.Throw(meta.HasField(Field.Name), "Can not add field: field with name $ already exists", Field.Name);
            meta.CheckFieldName(Field.Name);
            BGEditorUtility.Throw(meta.HasField(Field.Id), "Can not add field: field with id $ already exists", Field.Id);
            CheckNotSystem(Field);


            switch (Field)
            {
                case BGFieldNested nested:
                    BGMergeMetaA.CloneNestedField(meta, nested);
                    break;
                case BGRelationI relation:
                {
                    var relationRelatedMeta = relation.RelatedMeta;
                    BGEditorUtility.Throw(relationRelatedMeta == null, "Can not add field: related meta is null");
                    BGEditorUtility.Throw(!meta.Repo.HasMeta(relationRelatedMeta.Id), "Can not add field: related meta $ with id $ does not exist in target repo!",
                        relationRelatedMeta.Name, relationRelatedMeta.Id);
                    break;
                }
                case BGManyTablesRelationI manyRelation:
                {
                    var relatedMetas = manyRelation.RelatedMetas;
                    foreach (var relatedMeta in relatedMetas)
                        BGEditorUtility.Throw(!meta.Repo.HasMeta(relatedMeta.Id), "Can not add field: related meta $ with id $ does not exist in target repo!",
                            relatedMeta.Name, relatedMeta.Id);
                    break;
                }
            }

            //nested field is cloned above
            if(!(Field is BGFieldNested)) Field.CloneTo(meta, true);
        }
    }
}