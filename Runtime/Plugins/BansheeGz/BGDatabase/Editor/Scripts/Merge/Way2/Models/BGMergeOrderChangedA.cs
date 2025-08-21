/*
<copyright file="BGMergeOrderChangedA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMergeOrderChangedA<T> : BGMergeModelA where T : BGObject, BGIndexableI
    {
        public override string SourceName => "";

        public override int Order => 40;

        public override OperationEnum Operation => OperationEnum.OrderChanged;

        protected BGMergeOrderChangedA(BGRepo repo, BGRepo repo2) : base(repo, repo2)
        {
        }

        public override void Apply()
        {
            var count = Count2;
            var cursor = 0;
            for (var i = 0; i < count; i++)
            {
                var obj2 = Get2(i);
                var obj = Get(obj2.Id);
                if (obj == null) continue;
                var index = obj.Index;
                if (index != cursor && index != -1) SwapObjects(index, cursor);
                cursor++;
            }
        }

        protected abstract void SwapObjects(int index, int index2);

        protected abstract T Get(BGId id);

        protected abstract T Get2(int index);

        protected abstract int Count2 { get; }
    }
}