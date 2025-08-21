/*
<copyright file="BGFieldManagerCalcAction.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerCalcAction : BGFieldManagerCalcA<BGFieldCalcActionValue>
    {
        protected override BGCalcGraphTypeEnum ContextType => BGCalcGraphTypeEnum.Action;

        protected override void ShowValue(BGFieldCalcActionValue value) => EditorGUILayout.TextField(value.Action==null ? "[None]" : "some action", BGStyle.Editor_textField);
    }
}