/*
<copyright file="BGMetaToolA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMetaToolA
    {
        public Action<BGMetaEntity> RefreshStructure;
        public abstract string Name { get; }
        public virtual bool Comply(BGMetaEntity meta) => true;
        public abstract void Run(BGMetaEntity meta, Vector2 currentMousePosition);
    }
}