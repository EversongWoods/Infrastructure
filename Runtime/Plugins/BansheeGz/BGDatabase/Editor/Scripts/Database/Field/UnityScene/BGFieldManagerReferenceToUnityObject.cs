/*
<copyright file="BGFieldManagerReferenceToUnityObject.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerReferenceToUnityObject : BGFieldManagerReferenceA<BGWithId>, BGFieldManagerA.FieldPostProcessor
    {
        private static BGEditorUtility.EditorFloatingEffect effect;

        // private static readonly BGFieldManagerUnityAssetA<BGWithId>.CacheForAsset cache = new BGFieldManagerUnityAssetA<BGWithId>.CacheForAsset(3);
        //not used- needed for cache
        // private static readonly BGAssetLoaderResources loader = new BGAssetLoaderResources();

        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var typedField = (BGFieldReferenceToUnityObject)field;

            var storedValue = typedField.GetStoredValue(entity.Index);
            var value = typedField[entity.Index];
            // var value = GetByStoredValue(storedValue);
            Edit(typedField, entity, fieldContext, storedValue, value, storedValue.ToString(), () =>
            {
                EditorGUIUtility.PingObject(value.gameObject);
                Selection.activeGameObject = value.gameObject;
            });
        }

        public static void Edit<T>(BGFieldCachedA<T, BGId> typedField, BGEntity entity, BGFieldViewContext fieldContext, BGId storedValue, T value, string buttonText, Action ping)
        {
            var hasValue = !storedValue.IsEmpty;
            var omitButtons = false;
            var numberOfSmallButtons = 1;
            if (hasValue)
            {
                numberOfSmallButtons += 2;
                omitButtons = fieldContext.Width < numberOfSmallButtons * BGEditorUtility.MinRowHeight;
            }


            //select
            if (hasValue && !omitButtons)
                using (BGUsingEditor.DisableGUI(value == null))
                {
                    if (GUILayout.Button(
                        new GUIContent("S", "Click to select Game Object in Hierarchy window"),
                        BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, value != null),
                        BGEditorUtility.GetOptions(BGEditorUtility.MinRowHeight, fieldContext.Height))
                    ) ping();
                }

            //Id value
            var options = BGEditorUtility.GetOptions(omitButtons
                    ? fieldContext.Width - BGEditorUtility.MinRowHeight
                    : fieldContext.Width - BGEditorUtility.MinRowHeight * numberOfSmallButtons,
                fieldContext.Height
            );

            if (!hasValue)
                //no value
                using (BGUsingEditor.DisableGUI(true))
                {
                    GUILayout.Button("None", BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, false), options);
                }
            else
            {
                if (GUILayout.Button(new GUIContent(buttonText, "Click to copy ID to clipboard"), BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, true), options))
                {
                    BGEditorUtility.CopyToClipboard(buttonText);
                    StartEffect("Id is copied");
                }
            }

            //drag
            BGEditorUtility.DragArea<GameObject>(GUILayoutUtility.GetLastRect(), go =>
            {
                var idComponents = go.GetComponents<BGWithId>();
                if (idComponents == null || idComponents.Length==0)
                {
                    var withId = (BGWithId)Undo.AddComponent(go, typeof(BGWithId));
                    withId.Id = BGId.NewId;
                    typedField.SetStoredValue(entity.Index, withId.Id);
                    // UpdateCache();
                }
                else if (idComponents.Length == 1) typedField.SetStoredValue(entity.Index, idComponents[0].Id);
                else
                {
                    //multiple IDs support
                    var menu = new GenericMenu();
                    foreach (var item in idComponents) menu.AddItem(new GUIContent(item.Id.ToString()), false, () => typedField.SetStoredValue(entity.Index, item.Id));
                    menu.ShowAsContext();
                }
            });

            //clear
            if (hasValue && !omitButtons)
                if (GUILayout.Button(
                    new GUIContent("C", "Click to clear ID value"),
                    BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, true),
                    BGEditorUtility.GetOptions(BGEditorUtility.MinRowHeight, fieldContext.Height))
                )
                    BGEditorUtility.Confirm("Are you sure you want to clear ID value?", () =>
                    {
                        typedField.ClearValue(entity.Index);
                    });


            //Paste
            var bufferValue = BGEditorUtility.GetClipboardValue();
            var id = BGId.Parse(bufferValue);
            if (GUILayout.Button(
                new GUIContent("P", "Click to paste the value from clipboard [" + bufferValue + "] " + (id.IsEmpty ? "Value is not valid id " : "Value is valid id")),
                BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, true),
                BGEditorUtility.GetOptions(BGEditorUtility.MinRowHeight, fieldContext.Height))
            )
            {
                if (!id.IsEmpty)
                {
                    typedField.SetStoredValue(entity.Index, id);
                    StartEffect("Id is pasted");
                }
                else StartEffect("Id is not valid!!!", true);
            }
        }

        /*
        private static BGWithId GetByStoredValue(BGId storedValue)
        {
            if (cache.Obsolete) UpdateCache();

            if (!cache.Get(storedValue.ToString(), loader, out var result)) return null;
            return result;
        }

        private static void UpdateCache()
        {
            cache.Clear();
            var allObjects = Find();
            foreach (var withId in allObjects) cache.Add(loader, withId.Id.ToString(), withId);
        }
        */

        private static MethodInfo method;
        private static bool methodLoaded;

        public static BGWithId[] Find()
        {
            try
            {
                if (method == null && !methodLoaded)
                {
                    methodLoaded = true;
                    //Unity 2018 does not support it
                    // Object.FindObjectsOfType<BGWithId>(true);
                    var m = typeof(Object).GetMethod("FindObjectsOfType", new[] { typeof(bool) });
                    if (m != null) method = m.MakeGenericMethod(typeof(BGWithId));
                }

                if (method != null) return method.Invoke(null, new object[] { true }) as BGWithId[];
            }
            catch
            {
                //ignore
            }

            return FindDefault();
        }

        //fallback method http://answers.unity.com/answers/1272001/view.html 
        private static BGWithId[] FindDefault()
        {
            var results = new List<BGWithId>();
            for (var i = 0; i < SceneManager.sceneCount; i++)
            {
                var s = SceneManager.GetSceneAt(i);
                if (!s.isLoaded) continue;

                var allGameObjects = s.GetRootGameObjects();
                for (var j = 0; j < allGameObjects.Length; j++)
                {
                    var go = allGameObjects[j];
                    results.AddRange(go.GetComponentsInChildren<BGWithId>(true));
                }
            }

            return results.ToArray();
        }

        public void PostProcess()
        {
            if (effect == null) return;
            if (!effect.Process()) effect = null;
        }

        private static void StartEffect(string message, bool error = false)
        {
            effect = new BGEditorUtility.EditorFloatingEffect(BGRepoWindow.Instance, message) { Error = error };
            effect.Start(Event.current.mousePosition);
        }
    }
}