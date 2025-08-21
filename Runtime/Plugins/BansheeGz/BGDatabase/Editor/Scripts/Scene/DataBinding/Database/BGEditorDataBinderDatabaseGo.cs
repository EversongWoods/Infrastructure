/*
<copyright file="BGEditorDataBinderDatabaseGo.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [CustomEditor(typeof(BGDataBinderDatabaseGo))]
    public class BGEditorDataBinderDatabaseGo : BGEditorDataBinderGoA
    {
        private BGDataBinderDatabaseGo Binder => (BGDataBinderDatabaseGo)dataBinderGo;

        //----------------- Listeners
        protected override void OnEnableInternal()
        {
        }


        //----------------- Controls
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            serializedObject.Update();

            BGEditorUtility.UniformStyle(() =>
            {
                BGEditorUtility.TabPanel("Parameters", () =>
                {
                    SourceMethod();

                    PropertyField("debugMode");
                    PropertyField("liveUpdate");
                });

                BGEditorUtility.TabPanel("Mapped", () =>
                {
                    ShowBinderData(BGDataBinderDatabaseGo.BinderConfigMB, "MonoBehaviour");
                });
            });

//            IgnoreErrors();

            if (GUI.changed) serializedObject.ApplyModifiedProperties();
        }

        private void ShowBinderData(BGDataBinderDatabaseGo.BinderConfigurationA binder, string name)
        {
            var typeCount = 0;
            var objectsCount = 0;
            binder.ForEach((info, type) =>
            {
                typeCount++;
                var objects = binder.Find(type);
                objectsCount += objects?.Length ?? 0;
            });
            BGEditorUtility.Label(name + " types: " + typeCount);
            BGEditorUtility.Label(name + " objects loaded: " + objectsCount);

            if (typeCount == 0)
                BGEditorUtility.HelpBox("BGDataBinderDatabaseGo uses naming convention to find objects in opened scenes, which have "
                                        + BGDataBinderDatabaseGo.IdFieldName + " string field with valid database id. All fields/properties with same names " +
                                        "and types will be injected with values from database", MessageType.Info);
            else BindButtons();
        }
    }
}