/*
<copyright file="BGRuntimeEntityTool.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    public abstract class BGRuntimeEntityTool
    {
        public BGRuntimeEntitiesTable Table;
        
        public virtual bool Enabled => true;
        public abstract string Name { get; }
        public abstract void OnChoose();

        public virtual void Init()
        {
        }

        public abstract bool IsHidden(BGRuntimeEditorHideGui hideGui);
    }
}