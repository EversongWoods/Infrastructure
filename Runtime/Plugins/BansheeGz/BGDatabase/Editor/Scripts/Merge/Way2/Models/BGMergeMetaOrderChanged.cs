/*
<copyright file="BGMergeMetaOrderChanged.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGMergeMetaOrderChanged : BGMergeOrderChangedA<BGMetaEntity>
    {
        public override SourceEnum Source => SourceEnum.Metas;

        public BGMergeMetaOrderChanged(BGRepo repo, BGRepo repo2) : base(repo, repo2)
        {
        }


        protected override void SwapObjects(int index, int index2)
        {
            Repo.SwapMetas(index, index2);
        }

        protected override BGMetaEntity Get(BGId id)
        {
            return Repo.GetMeta(id);
        }

        protected override BGMetaEntity Get2(int index)
        {
            return Repo2.GetMeta(index);
        }

        protected override int Count2 => Repo2.CountMeta;
    }
}