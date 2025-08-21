using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGObjectWithNameList<T> : BGListView<T> where T : BGObject, BGObjectWithNameI
    {
        internal const int Height = 400;
        private string filter;
        private readonly BGTableFocusController.TransferFocus focus = new BGTableFocusController.TransferFocus();

        public BGObjectWithNameList(string name, Func<List<T>> provide, T selected) : base(name, null, selected)
        {
            Provider = () =>
            {
                var list = provide();
                if (!string.IsNullOrEmpty(filter))
                {
                    for (var i = list.Count - 1; i >= 0; i--)
                    {
                        var @object = list[i];
                        if (@object.Name.IndexOf(filter, StringComparison.Ordinal) == -1) list.RemoveAt(i);
                    }
                }

                return list;
            };
            HeightProvider = () => Height;
        }

        public override void Gui()
        {
            focus.Start();
            using (BGUsingEditor.LabelWidth(80))
            {
                filter = EditorGUILayout.TextField("Filter", filter, BGStyle.Editor_textField);
            }

            focus.End();
            base.Gui();
        }

        public static void ShowSelectButton(string label, string listTitle, Func<List<T>> provide, T current, Action<T> setter)
        {
            try
            {
                EditorGUILayout.BeginHorizontal();
                BGEditorUtility.Label(label);
                var noValue = current == null || current.IsDeleted;
                var style = noValue ? BGStyle.ButtonError : BGStyle.Button;
                if (!GUILayout.Button(noValue ? "[None]" : current.Name, style)) return;
            }
            finally
            {
                EditorGUILayout.EndHorizontal();
            }
            var list = new BGObjectWithNameList<T>(listTitle, provide ,current);
            var popup = BGPopup.GetPopup("Select", window => list.Gui(), null, null);
            list.OnSelect = selectedMeta =>
            {
                setter(selectedMeta);
                popup.Close();
            };
            popup.Popup(400, BGObjectWithNameList<BGMetaEntity>.Height);
        }
    }
}