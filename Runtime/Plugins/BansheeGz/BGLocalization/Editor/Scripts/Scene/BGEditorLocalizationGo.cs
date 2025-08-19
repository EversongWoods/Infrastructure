/*
<copyright file="BGEditorLocalizationGo.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    [CustomEditor(typeof(BGLocalizationGoA), true)]
    public partial class BGEditorLocalizationGo : BGEditorEntityGo
    {
        protected override void OnEnable()
        {
            if (delegateEditor == null) delegateEditor = new BGEditorEntityGoLocalization(new BGEditorEntityGoDefault.BGEditorEntityGoContext((BGEntityGo)target, serializedObject, Repaint));
        }
    }
}