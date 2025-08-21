/*
<copyright file="BGFieldModelSOCalculated.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldModelSOCalculated : BGRepoModelSO.FieldModel
    {
        public BGFieldModelSOCalculated(BGRepoModelSO.MetaModel metaModel, BGField field, bool fetchTypes) 
            : base(metaModel, field, fetchTypes)
        {
        }
        public override void Copy(ScriptableObject asset, BGField field, int entityIndex)
        {
            //can not copy value to DB
        }
    }
}