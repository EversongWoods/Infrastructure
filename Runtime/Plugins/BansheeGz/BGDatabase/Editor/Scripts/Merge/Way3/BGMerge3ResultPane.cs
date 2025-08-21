/*
<copyright file="BGMerge3ResultPane.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public class BGMerge3ResultPane : BGView
    {
        public BGMerge3ResultPane()
        {
        }

        public override void Gui()
        {
            BGEditorUtility.HelpBox("MERGED SUCCESSFULLY", MessageType.Info);
        }
    }
}