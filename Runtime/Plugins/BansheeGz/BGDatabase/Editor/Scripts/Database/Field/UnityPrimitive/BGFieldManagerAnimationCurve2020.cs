/*
<copyright file="BGFieldManagerAnimationCurve2020.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerAnimationCurve2020 : BGFieldManagerUnityClassInlinedA<AnimationCurve>
    {
        protected override AnimationCurve Edit(Rect position, AnimationCurve value) => EditorGUI.CurveField(position, value);
    }
}