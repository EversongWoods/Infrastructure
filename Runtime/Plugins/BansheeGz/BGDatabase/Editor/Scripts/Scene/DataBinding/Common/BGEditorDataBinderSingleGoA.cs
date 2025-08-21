/*
<copyright file="BGEditorDataBinderSingleGoA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGEditorDataBinderSingleGoA<T> : BGEditorDataBinderGoA where T : BGDBA, new()
    {
        protected abstract Type TargetType { get; }

        protected BGDataBinderSingleGoA<T> dataBinderSingleGo;

        protected override void OnEnableInternal() => dataBinderSingleGo = (BGDataBinderSingleGoA<T>)target;

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();

            BGEditorUtility.UniformStyle(() =>
            {
                //            GUILayout.Space(4);
                BGEditorUtility.TabPanel("Target", () =>
                {
                    InspectorTarget();

                    //------------------------- include private
                    BGEditorUtility.EditorToggle("includePrivate", dataBinderSingleGo.IncludePrivate, value =>
                    {
                        Undo.RecordObject(dataBinderSingleGo, "includePrivate change");
                        dataBinderSingleGo.IncludePrivate = value;
                        var member = dataBinderSingleGo.TargetAsMember;
                        if (member == null) ClearTarget();
                    });

                    //------------------------- Field/property
                    if (TargetType == null) EditorGUILayout.LabelField("Field", "Select target type first", BGStyle.RedText);
                    // else if (myTargets.Count == 0) EditorGUILayout.LabelField("Field", "No field/property found with selected type", BGStyle.RedText);
                    else
                    {
                        BGEditorUtility.WithLabel("Field/Property", () =>
                        {
                            var member = dataBinderSingleGo.TargetAsMember;
                            var targetAsString = dataBinderSingleGo.TargetAsString;
                            var noValue = member == null;
                            if (!GUILayout.Button(noValue ? new GUIContent(targetAsString ?? "[None]") : new GUIContent(targetAsString, targetAsString),
                                noValue ? BGStyle.CellButtonInvalid : BGStyle.Button)) return;

                            var myTargets = new BGEditorDataBinderTargets();
                            myTargets.Update(dataBinderSingleGo.gameObject, TargetType, dataBinderSingleGo.IncludePrivate,
                                dataBinderSingleGo.TargetComponent, dataBinderSingleGo.TargetFieldName, dataBinderSingleGo.Path);
                            myTargets.ShowAsDropDownMenu(option =>
                            {
                                Undo.RecordObject(dataBinderSingleGo, "target change");
                                if (option == null) ClearTarget();
                                else
                                {
                                    dataBinderSingleGo.Path = option.Path;
                                    dataBinderSingleGo.TargetComponent = option.Component;
                                    dataBinderSingleGo.TargetFieldName = option.Field;
                                    dataBinderSingleGo.IsTargetProperty = option.IsProperty;
                                }
                            });
                        });
                    }
                });

//            GUILayout.Space(4);
                BGEditorUtility.TabPanel("Source", () =>
                {
                    //------------------------- method
                    SourceMethod();

                    InspectorSource();
                });

                //------------------------- Result
//            GUILayout.Space(4);
                BGEditorUtility.TabPanel("Result", () =>
                {
                    var error = dataBinderSingleGo.Error;
                    if (error != null) BGEditorUtility.HelpBox(error, MessageType.Error);
                    else
                    {
                        InspectorResult();
                        BindButtons();
                    }
                });


                IgnoreErrors();
            });


        }

        protected void ClearTarget()
        {
            dataBinderSingleGo.Path = new List<BGDataBinderGoA.PathItem>();
            dataBinderSingleGo.TargetComponent = null;
            dataBinderSingleGo.TargetFieldName = null;
            dataBinderSingleGo.IsTargetProperty = false;
        }

        protected override void BeforeBind()
        {
            if (dataBinderSingleGo.Error != null) return;
            Undo.RecordObject(dataBinderSingleGo.TargetComponent, "before binding");
        }

        protected override void BeforeReverseBind()
        {
            if (dataBinderSingleGo.Error != null) return;
            Undo.RecordObject(dataBinderSingleGo, "before reverse binding");
        }

        protected abstract void InspectorResult();

        protected abstract void InspectorSource();

        protected abstract void InspectorTarget();
    }
}