/*
<copyright file="BGLayoutPane.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGLayoutPane : BGView
    {
        protected readonly List<BGView> Children = new List<BGView>();

        public override int ChildrenCount => Children.Count;

        public BGLayoutPane Add<T>(T child) where T : BGView
        {
            Children.Add(child);
            return this;
        }

        public BGLayoutPane Add<T>(T child, int index) where T : BGView
        {
            Children.Insert(index, child);
            return this;
        }

        public void Clear()
        {
            Children.Clear();
        }

        public BGView this[int i] => Children[i];
    }
}