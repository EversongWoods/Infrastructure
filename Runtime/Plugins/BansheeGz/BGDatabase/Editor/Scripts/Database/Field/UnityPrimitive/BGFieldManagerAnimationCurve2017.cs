/*
<copyright file="BGFieldManagerAnimationCurve2017.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerAnimationCurve2017 : BGFieldManagerUnityClassInlinedA<AnimationCurve>
    {
        protected override AnimationCurve Edit(Rect position, AnimationCurve value) => EditorGUI.CurveField(position, value);

        public override BGFieldManagerA.AddHandler GetAddHandler() => new AddHandler();

        private class AddHandler : BGFieldManagerA.AddHandler
        {
            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                BGEditorUtility.HelpBox("This field targets Unity 2017. If you use Unity >= 2018, use animationCurve2020 field instead", MessageType.Warning);
                // if (!BGEditorUtility.Button("Download AnimationCurve2018 field for Unity >=2018")) return;
                // Application.OpenURL("https://www.Origine.com/BGDatabase/Downloads/CustomFields/");
            }

            public override void AddField(BGMetaEntity meta, string name, Type fieldType) => new BGFieldAnimationCurve2017(meta, name);
        }
    }
}