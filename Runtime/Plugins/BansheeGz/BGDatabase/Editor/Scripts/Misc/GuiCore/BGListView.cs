/*
<copyright file="BGListView.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGListView<T> : BGView //where T : BGObjectWithNameI
    {
        public event Action SelectionChanged;

        public Func<List<T>> Provider;
        public int MaxWidth { get; set; }

        public bool ExitGuiOnSelect = true;
        public Action OnAdd;
        public Action<T> OnDelete;
        public Action<T> OnSelect;
        public Action<T, int> OnSelectAdvanced;
        protected Func<T, string> customNameProvider;

        public Func<T, string> CustomNameProvider
        {
            get => customNameProvider;
            set => customNameProvider = value;
        }

        private string name;

        public string Name
        {
            get => name;
            set => name = value;
        }

        protected T selected;

        public T Selected
        {
            get => selected;
            set
            {
                var changed = !Equals(selected, value);
                selected = value;
                if (!changed || OnSelect == null) return;

                SelectionChanged?.Invoke();
                OnSelect(selected);
                if (ExitGuiOnSelect) GUIUtility.ExitGUI();
            }
        }

        protected readonly BGScrollView scrollView = new BGScrollView();
        private readonly BGView view;
        private bool keyboardFocus;

        protected float LabelHeight;

        public BGListView(string name, Func<List<T>> provider)
        {
            this.name = name;
            Provider = provider;

            view = new DefaultView(() =>
            {
                var data = Provider();
                var @event = Event.current;

                if (BGUtil.IsEmpty(data)) BGEditorUtility.Label("No data");
                else
                {
                    var processingMouseUp = @event.type == EventType.MouseDown;
                    var mouseUpFetched = false;
                    var newSelected = default(T);

                    for (var i = 0; i < data.Count; i++)
                    {
                        var item = data[i];
                        var isCurrent = selected != null && AreEqual(selected,  item);

                        var guiStyle = isCurrent ? BGStyle.CellSelected : i % 2 == 0 ? BGStyle.Cell : BGStyle.Cell2;

                        ItemUi(item, guiStyle, isCurrent);

                        if (processingMouseUp)
                            if (GUILayoutUtility.GetLastRect().Contains(@event.mousePosition))
                            {
                                mouseUpFetched = true;
                                newSelected = item;
                            }
                    }

                    OnDataEnd();

                    if (processingMouseUp) keyboardFocus = mouseUpFetched;

                    if (!Equals(newSelected, default(T))) Selected = newSelected;
                }

                if (keyboardFocus && Selected != null && @event.type == EventType.KeyDown && GUIUtility.keyboardControl == 0)
                    switch (@event.keyCode)
                    {
                        case KeyCode.UpArrow:
                        {
                            var index = data.FindIndex(entity => AreEqual(entity,  Selected));
                            if (index > 0) Selected = data[index - 1];
                            else Selected = data[data.Count - 1];

                            break;
                        }
                        case KeyCode.DownArrow:
                        {
                            var index = data.FindIndex(entity => AreEqual(entity, Selected));
                            if (index < data.Count - 1) Selected = data[index + 1];
                            else Selected = data[0];

                            break;
                        }
                    }
            });
        }

        private bool AreEqual(T selected, T item) => Equals(selected, item);

        protected virtual void OnDataEnd()
        {
        }

        protected virtual void ItemUi(T item, GUIStyle guiStyle, bool isCurrent)
        {
            var text = customNameProvider == null ? ((BGObjectWithNameI)item).Name : customNameProvider(item);
            if (MaxWidth > 0) GUILayout.Label(text, guiStyle, GUILayout.Width(MaxWidth));
            else GUILayout.Label(text, guiStyle);
        }

        public BGListView(string name, Func<List<T>> provider, T selected) : this(name, provider)
        {
            this.selected = selected;
        }

        public override void Gui()
        {
            BGEditorUtility.Horizontal(() =>
            {
                //------------------- add
                if (OnAdd != null && GUILayout.Button("", BGStyle.ButtonAdd, BGEditorUtility.OptionsMinRect))
                {
                    OnAdd();

                    GUIUtility.keyboardControl = 0; //refresh

                    GUIUtility.ExitGUI();
                }

                //------------------- header
                GUILayout.Label(name, BGStyle.CellHeader, GUILayout.Height(BGEditorUtility.MinRowHeight));


                //------------------- delete
                if (OnDelete != null && GUILayout.Button("", BGStyle.ButtonDelete, BGEditorUtility.OptionsMinRect))
                {
                    BGEditorUtility.ExitIf(selected == null, "Please, select a row to remove");
                    OnDelete(selected);
                }

                CustomHeader();
            });

            AdditionalHeader();

            scrollView.Gui(view, false, false);
        }

        protected virtual void AdditionalHeader()
        {
        }

        protected virtual void CustomHeader()
        {
        }

        public void ClearSelected()
        {
            selected = default;
        }

        public void InitSelected(T value)
        {
            selected = value;
        }
    }
}