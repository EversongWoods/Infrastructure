using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [CustomPropertyDrawer(typeof(BGViewReference))]
    public class BGViewReferenceDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) => ShowView(position, property, label, null);

        protected BGMetaView ShowView(Rect viewRect, SerializedProperty property, GUIContent label, Action onChange)
        {
            BGMetaView view = null;
            var viewProp1 = property.FindPropertyRelative("viewIdKey1");
            var viewProp2 = property.FindPropertyRelative("viewIdKey2");
            var viewId = new BGId(viewProp1.longValue, viewProp2.longValue);
            if (!viewId.IsEmpty) view = BGRepo.I.GetView(viewId);

            viewRect = EditorGUI.PrefixLabel(viewRect, label);
            if (GUI.Button(viewRect, view == null ? "[None]" : view.Name, view == null ? BGStyle.ButtonError : BGStyle.Button))
            {
                var listView = new BGFBViewsList(view);
                listView.OnSelect = newView =>
                {
                    Undo.RecordObject(property.serializedObject.targetObject, "view change");
                    if (newView == null)
                    {
                        viewProp1.longValue = 0;
                        viewProp2.longValue = 0;
                    }
                    else
                    {
                        newView.Id.ToLongKeys(out var key1, out var key2);
                        viewProp1.longValue = key1;
                        viewProp2.longValue = key2;
                    }
                    onChange?.Invoke();
                    property.serializedObject.ApplyModifiedProperties();
                    listView.Close();
                    GUIUtility.ExitGUI();
                };
                BGPopup.Popup("Choose a view", 400, BGEditorDataBinderFieldGo.DefaultListHeight, popup => listView.Gui(popup));
            }

            return view;
        }

    }
}