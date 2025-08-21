/*
<copyright file="BGMergeMetaAdded.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeMetaAdded : BGMergeMetaA
    {
        protected Predicate<BGField> FieldFilter;
        protected Action<BGField> OnAfterFieldCreated;

        public override OperationEnum Operation => OperationEnum.Added;

        public BGMergeMetaAdded(BGRepo repo, BGMetaEntity meta) : base(repo, meta.Repo, meta)
        {
        }

        public override void Apply()
        {
            Check(Meta, "meta");
            // BGEditorUtility.Throw(Repo.HasMeta(Meta.Name), "Can not add meta: meta with name $ already exists", Meta.Name);
            Repo.ErrorIfMetaNameIsNotUnique(Meta.Name);
            BGEditorUtility.Throw(Repo.HasMeta(Meta.Id), "Can not add meta: meta with id $ already exists", Meta.Id);
            BGEditorUtility.Throw(Meta is BGMetaNestedContract, "Can not add meta: nested meta do not support add/remove- merge corresponding nested field instead");
            CheckNotSystem(Meta);
            CloneMeta(Repo, Meta, FieldFilter, OnAfterFieldCreated);
        }
    }
}