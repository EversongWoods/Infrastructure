/*
<copyright file="BGMerger3FieldManager.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMerger3FieldManager
    {
        public enum ChangeCheckResultEnum : byte
        {
            NoAction,
            ChangeAdded,
            LocalChangeAdded,
            ConflictAdded,
        }

        protected readonly BGMergeResult result;

        protected BGMerger3FieldManager(BGMergeResult result) => this.result = result;
    }

    public class BGMerger3FieldManager<T> : BGMerger3FieldManager
    {
        protected readonly T t0;
        protected readonly T t1;
        protected readonly T t2;

        public BGMerger3FieldManager(BGMergeResult result, T t0, T t1, T t2) : base(result)
        {
            this.t0 = t0;
            this.t1 = t1;
            this.t2 = t2;
        }

        public ChangeCheckResultEnum Check(Func<T, object> getValue, Func<BGMergeModelA> changeProvider, Func<BGMergeModelA> changeLocalProvider, Func<BGMergeConflictA> conflictProvider)
        {
            var value1 = getValue(t1);
            var value2 = getValue(t2);
            if (Equals(value1, value2)) return ChangeCheckResultEnum.NoAction;

            var checkResult = ChangeCheckResultEnum.NoAction;
            if (t0 != null)
            {
                var value0 = getValue(t0);
                var valueChanged1 = !Equals(value0, value1);
                var valueChanged2 = !Equals(value0, value2);
                if (valueChanged2) checkResult = valueChanged1 ? ChangeCheckResultEnum.ConflictAdded : ChangeCheckResultEnum.ChangeAdded;
                else if (valueChanged1) checkResult = ChangeCheckResultEnum.LocalChangeAdded;
            }
            else checkResult = ChangeCheckResultEnum.ConflictAdded;


            switch (checkResult)
            {
                case ChangeCheckResultEnum.ChangeAdded:
                    result.Add(changeProvider());
                    break;
                case ChangeCheckResultEnum.LocalChangeAdded:
                    result.AddLocal(changeLocalProvider());
                    break;
                case ChangeCheckResultEnum.ConflictAdded:
                    result.AddConflict(conflictProvider());
                    break;
            }

            return checkResult;
        }
    }

    public class BGMerger3FieldManager<T, TEnum> : BGMerger3FieldManager<T> where TEnum : Enum
    {
        private readonly Func<TEnum, BGMergeModelA> changeProvider;
        private readonly Func<TEnum, BGMergeModelA> changeLocalProvider;
        private readonly Func<TEnum, BGMergeConflictA> conflictProvider;

        public BGMerger3FieldManager(BGMergeResult result, T t0, T t1, T t2,
            Func<TEnum, BGMergeModelA> changeProvider,
            Func<TEnum, BGMergeModelA> changeLocalProvider,
            Func<TEnum, BGMergeConflictA> conflictProvider
        ) : base(result, t0, t1, t2)
        {
            this.changeProvider = changeProvider;
            this.changeLocalProvider = changeLocalProvider;
            this.conflictProvider = conflictProvider;
        }

        public ChangeCheckResultEnum Check(Func<T, object> getValue, TEnum name) => Check(getValue, () => changeProvider(name), () => changeLocalProvider(name),() => conflictProvider(name));
    }
}