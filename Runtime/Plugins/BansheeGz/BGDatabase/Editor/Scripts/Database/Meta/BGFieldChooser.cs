/*
<copyright file="BGFieldChooser.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldChooser
    {
        public event Action OnChange;

        private readonly List<string> fieldNames = new List<string>();
        private readonly List<Type> fieldTypes = new List<Type>();

        private int newFieldIndex = -1;
        private BGFieldManagerA.AddHandler onAddHandler;
        private readonly BGMetaEntity meta;

        public Type FieldType
        {
            get => newFieldIndex < 0 ? null : fieldTypes[newFieldIndex];
            set
            {
                if (value == null) newFieldIndex = -1;
                else SetCurrent(fieldTypes.IndexOf(value));
            }
        }

        public BGFieldManagerA.AddHandler OnAddHandler => onAddHandler;

        public BGFieldChooser(BGMetaEntity meta, Predicate<Type> filter = null)
        {
            this.meta = meta;

            //get addable field types
            var types = BGField.FieldTypes.FindAll(type =>
            {
                if (!BGUtil.HasAttribute<BGField.FieldDescriptor>(type, false)) return false;
                var descriptor = BGEditorUtility.GetAttribute<BGField.FieldDescriptor>(type);
                if (string.IsNullOrEmpty(descriptor.Name)) return false;
                if (!string.IsNullOrEmpty(descriptor.DeprecatedNote)) return false;
                return filter == null || filter(type);
            });

            //make sure Display names are unique
            var checkUniqueNameset = new HashSet<string>();
            foreach (var type in types)
            {
                var displayName = BGAttribute.GetName(type);
                if (!checkUniqueNameset.Add(displayName)) throw new BGException("Display name ($) for field ($) is not unique", displayName, type.FullName);
            }

            //sort
            types.Sort((type, type1) => string.Compare(
                BGEditorUtility.GetAttribute<BGField.FieldDescriptor>(type).Name,
                BGEditorUtility.GetAttribute<BGField.FieldDescriptor>(type1).Name,
                StringComparison.Ordinal
            ));
            fieldTypes.AddRange(types);

            //add Folder/type name
            fieldNames.AddRange(types.ConvertAll(type =>
            {
                var folder = BGEditorUtility.GetAttribute<BGField.FieldDescriptor>(type).Folder;
                return (string.IsNullOrEmpty(folder) ? "" : folder + "/") + BGAttribute.GetName(type);
            }));
        }

        private void SetCurrent(int index)
        {
            if (newFieldIndex == index) return;

            if (index >= 0 && index < fieldTypes.Count)
            {
                newFieldIndex = index;
                WithManager(fieldTypes[newFieldIndex], manager => onAddHandler = manager.GetAddHandler());
            }
            else
            {
                newFieldIndex = -1;
                onAddHandler = null;
            }

            OnChange?.Invoke();
        }

        public void Gui(string label = null, GUIStyle style = null, GUILayoutOption[] options = null, bool showAdditional = true)
        {
            BGEditorUtility.Horizontal(() =>
            {
                if (label != null) BGEditorUtility.Label("Type", 46);
                var message = newFieldIndex >= 0 ? BGAttribute.GetName(fieldTypes[newFieldIndex]) : "[Select]";
                if (GUILayout.Button(message, style ?? BGStyle.Button, options ?? new[] { GUILayout.ExpandWidth(true) }))
                {
                    //show menu
                    var menu = new GenericMenu();
                    for (var i = 0; i < fieldNames.Count; i++)
                        menu.AddItem(new GUIContent(fieldNames[i]), newFieldIndex == i, data =>
                        {
                            SetCurrent((int)data);
                        }, i);

                    menu.ShowAsContext();
                }
            });

            if (showAdditional && newFieldIndex >= 0 && onAddHandler != null && onAddHandler.HasGUI)
            {
                //additional settings
                var fieldType = fieldTypes[newFieldIndex];
                WithManager(fieldType, manager =>
                {
                    BGEditorUtility.Vertical(BGStyle.Pane, () =>
                    {
                        onAddHandler.OnGui(meta, fieldType);
                    });
                });
            }
        }

        public void WithManager(Type fieldType, Action<BGFieldManagerA> action, Action noManagerAction = null)
        {
            var manager = BGFieldManagerA.GetManager(fieldType);
            if (manager == null)
            {
                noManagerAction?.Invoke();
            }
            else action(manager);
        }
    }
}