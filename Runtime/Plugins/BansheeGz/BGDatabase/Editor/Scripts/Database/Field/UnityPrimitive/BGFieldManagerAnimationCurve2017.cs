/*
<copyright file="BGFieldManagerAnimationCurve2017.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerAnimationCurve2017 : BGFieldManagerUnityClassInlinedA<AnimationCurve>
    {
        protected override AnimationCurve Edit(Rect position, AnimationCurve value)
        {
            return EditorGUI.CurveField(position, value);
        }

        public override BGFieldManagerA.AddHandler GetAddHandler()
        {
            return new AddHandler();
        }

        private class AddHandler : BGFieldManagerA.AddHandler
        {
            public override void OnGui(BGMetaEntity meta, Type fieldType)
            {
                BGEditorUtility.HelpBox("This field targets Unity 2017. If you use Unity >= 2018, download updated field from the link below", MessageType.Warning);
                if (!BGEditorUtility.Button("Download AnimationCurve2018 field for Unity >=2018")) return;
                Application.OpenURL("www.Origine.com/BGDatabase/Downloads#customFields");
            }

            public override void AddField(BGMetaEntity meta, string name, Type fieldType)
            {
                new BGFieldAnimationCurve2017(meta, name);
            }
        }
    }
}