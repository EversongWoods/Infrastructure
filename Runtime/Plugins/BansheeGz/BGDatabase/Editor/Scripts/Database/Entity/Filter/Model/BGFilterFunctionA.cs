/*
<copyright file="BGFilterFunctionA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGFilterFunctionA : BGObjectWithNameI
    {
        [NonSerialized] public BGFilterFunctionGroup Parent;

        public abstract string Error { get; }

        private readonly BGId id;

        protected BGFilterFunctionA()
        {
            id = BGId.NewId;
        }

        public BGId Id => id;

        public abstract string Name { get; }

        public BGFilterFunctionRoot Root
        {
            get
            {
                if (this is BGFilterFunctionRoot) return this as BGFilterFunctionRoot;

                return Parent.Root;
            }
        }
    }
}