/*
<copyright file="BGTableEntitiesToolbarA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract class BGTableEntitiesToolbarA: BGFoldableToolbar
    {
        protected  readonly BGTableEntities table;
        protected readonly BGMetaEntity Meta;

        public BGTableEntitiesToolbarA(BGTableEntities table, bool folded) : base(folded, null, null)
        {
            this.table = table;
            this.Meta = table.Meta;
            setFolded = SetFolded;
            gui = MyGui;
        }

        protected abstract void MyGui();
        protected  abstract  void SetFolded(bool value);
    }
}