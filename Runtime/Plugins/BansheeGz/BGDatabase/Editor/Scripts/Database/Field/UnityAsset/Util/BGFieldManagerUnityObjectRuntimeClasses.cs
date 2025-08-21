using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerUnityObjectRuntimeClasses
    {
        private const int Height = 600;

        public static void Show(Action<Type> setter, string selected)
        {
            var runtimeClasses = BGEditorUtility.GetRuntimeTypes(type => type.IsClass &&
                                                                         !type.IsAbstract &&
                                                                         typeof(Object).IsAssignableFrom(type) &&
                                                                         !type.IsGenericType &&
                                                                         !typeof(Component).IsAssignableFrom(type)
            );
            var types = runtimeClasses.Select(runtimeClass => Tuple.Create(runtimeClass.FullName, runtimeClass)).ToList();
            types.Sort((t1, t2) => string.CompareOrdinal(t1.Item1, t2.Item1));
            var selectedType = string.IsNullOrEmpty(selected) ? null : types.Find(tuple => string.Equals(tuple.Item1, selected, StringComparison.Ordinal));
            var list = new TypesList(types, selectedType);
            BGPopup2.Popup("Select type", 400, Height, popup =>
            {
                if (list.OnSelect == null)
                    list.OnSelect = tuple =>
                    {
                        setter(tuple.Item2);
                        popup.Close();
                    };
                list.Gui();
            });
        }

        private class TypesList : BGListView<Tuple<string, Type>>
        {
            private string filter;
            private BGTableFocusController.TransferFocus focus = new BGTableFocusController.TransferFocus();

            public TypesList(List<Tuple<string, Type>> types, Tuple<string, Type> selected) : base("Types", null, null)
            {
                ExitGuiOnSelect = false;
                this.selected = selected;
                Provider = () =>
                {
                    if (string.IsNullOrEmpty(filter)) return types;
                    return types.Where(tuple => tuple.Item1.IndexOf(filter, StringComparison.OrdinalIgnoreCase) != -1).ToList();
                };
                customNameProvider = tuple => tuple.Item1;
                HeightProvider = () => Height;
            }

            public override void Gui()
            {
                using (BGUsingEditor.LabelWidth(100))
                {
                    focus.Start();
                    filter = EditorGUILayout.TextField("Filter", filter, BGStyle.Editor_textField);
                    focus.End();
                }

                base.Gui();
            }
        }
    }
}