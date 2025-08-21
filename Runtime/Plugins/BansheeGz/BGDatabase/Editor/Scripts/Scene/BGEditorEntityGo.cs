/*
<copyright file="BGEditorEntityGo.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    [CustomEditor(typeof(BGEntityGo), true)]
    public partial class BGEditorEntityGo : UnityEditor.Editor
    {
        protected BGEditorEntityGoDefault delegateEditor;
        //======================================================================================
        //                                    Unity callback
        //======================================================================================

        protected virtual void OnEnable()
        {
        }

        public override void OnInspectorGUI()
        {
            if (delegateEditor == null) InitDelegate();
            delegateEditor.Gui();
            DrawDefault();
        }
        public virtual void OnDestroy()
        {
            if (delegateEditor == null) return;
            delegateEditor.Dispose();
            delegateEditor = null;
        }

        //======================================================================================
        //                                    Override if needed
        //======================================================================================

        public virtual void DrawDefault() => DrawDefaultInspector();

        //======================================================================================
        //                                    Utility for choosing Entity field
        //======================================================================================

        /*
        //IS IT USED ANYMORE?
        protected void EntityEditor(string propertyName, string labelName, BGMetaEntity meta)
        {
            if (delegateEditor == null) InitDelegate();
            delegateEditor.EntityEditor(propertyName, labelName, meta);
        }
        */
        //======================================================================================
        //                                    methods
        //======================================================================================
        private void InitDelegate() => delegateEditor = new BGEditorEntityGoDefault(new BGEditorEntityGoDefault.BGEditorEntityGoContext((BGEntityGo)target, serializedObject, Repaint));

    }
}