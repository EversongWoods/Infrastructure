/*
<copyright file="BGListView.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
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

        public Func<int> HeightProvider;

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
                if (!changed) return;

                SelectionChanged?.Invoke();
                OnSelect?.Invoke(selected);
                if (ExitGuiOnSelect) GUIUtility.ExitGUI();
            }
        }

        protected readonly BGScrollView scrollView = new BGScrollView();
        private readonly BGView view;
        // private bool keyboardFocus;

        protected float LabelHeight;
        private readonly bool itemTypeIsSelectable = typeof(BGListViewItemSelectable).IsAssignableFrom(typeof(T));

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
                    ShowData(data, processingMouseUp, @event, out var newSelected, out var mouseUpFetched);

                    OnDataEnd();

                    // if (processingMouseUp) keyboardFocus = mouseUpFetched;

                    if (!Equals(newSelected, default(T))) Selected = newSelected;
                }

                if (Selected != null && @event.type == EventType.KeyDown && GUIUtility.keyboardControl == 0 && data.Count > 1 
                    && !(@event.control || @event.shift || @event.alt))
                    switch (@event.keyCode)
                    {
                        case KeyCode.UpArrow:
                        {
                            var index = data.FindIndex(entity => AreEqual(entity, Selected));
                            if (!itemTypeIsSelectable) Selected = index > 0 ? data[index - 1] : data[data.Count - 1];
                            else
                            {
                                var targetIndex = index > 0 ? index - 1 : data.Count - 1;
                                while (targetIndex != index)
                                {
                                    if (((BGListViewItemSelectable)data[targetIndex]).CanBeSelected(data[targetIndex])) break;
                                    targetIndex--;
                                    if (targetIndex == -1) targetIndex = data.Count - 1;
                                }

                                if (targetIndex != index) Selected = data[targetIndex];
                            }

                            break;
                        }
                        case KeyCode.DownArrow:
                        {
                            var index = data.FindIndex(entity => AreEqual(entity, Selected));
                            if (!itemTypeIsSelectable) Selected = index < data.Count - 1 ? data[index + 1] : data[0];
                            else
                            {
                                var targetIndex = index < data.Count - 1 ? index + 1 : 0;
                                while (targetIndex != index)
                                {
                                    if (((BGListViewItemSelectable)data[targetIndex]).CanBeSelected(data[targetIndex])) break;
                                    targetIndex++;
                                    if (targetIndex == data.Count) targetIndex = 0;
                                }

                                if (targetIndex != index) Selected = data[targetIndex];
                            }
                            
                            break;
                        }
                    }
            });
        }

        protected Vector2 scrollViewPosition;

        private void ShowData(List<T> data, bool processingMouseUp, Event @event, out T newSelected, out bool mouseUpFetched)
        {
            mouseUpFetched = false;
            newSelected = default(T);

            if (HeightProvider == null)
            {
                for (var i = 0; i < data.Count; i++)
                {
                    var item = data[i];
                    ShowItem(processingMouseUp, @event, ref newSelected, ref mouseUpFetched, item, i);
                }
            }
            else
            {
                //viewport
                if (BGEditorUtility.EventIsLayout) scrollViewPosition = scrollView.Position;
                var offset = scrollViewPosition.y < BGEditorUtility.MinRowHeight ? 0 : (int)Mathf.Floor(scrollViewPosition.y / BGEditorUtility.MinRowHeight);
                var numberOfItems = (int)Mathf.Ceil(HeightProvider() / (float)BGEditorUtility.MinRowHeight);
                var limit = offset + numberOfItems;
                if (offset > 0) GUILayout.Space(offset * BGEditorUtility.MinRowHeight);
                for (var i = offset; i < limit && i < data.Count; i++)
                {
                    var item = data[i];
                    ShowItem(processingMouseUp, @event, ref newSelected, ref mouseUpFetched, item, i);
                }

                if (limit < data.Count) GUILayout.Space((data.Count - limit) * BGEditorUtility.MinRowHeight);
            }
        }

        private void ShowItem(bool processingMouseUp, Event @event, ref T newSelected, ref bool mouseUpFetched, T item, int index)
        {
            var isCurrent = selected != null && AreEqual(selected, item);

            var guiStyle = isCurrent ? BGStyle.CellSelected : (index & 1) == 0 ? BGStyle.Cell : BGStyle.Cell2;

            ItemUi(item, guiStyle, isCurrent);

            if (processingMouseUp && (!itemTypeIsSelectable || ((BGListViewItemSelectable)item).CanBeSelected(item)))
                if (GUILayoutUtility.GetLastRect().Contains(@event.mousePosition))
                {
                    mouseUpFetched = true;
                    newSelected = item;
                }
        }

        private bool AreEqual(T selected, T item) => Equals(selected, item);

        protected virtual void OnDataEnd()
        {
        }

        protected virtual void ItemUi(T item, GUIStyle guiStyle, bool isCurrent)
        {
            var text = customNameProvider == null ? ((BGObjectWithNameI)item).Name : customNameProvider(item);
            if (MaxWidth > 0) GUILayout.Label(text, guiStyle, GUILayout.Width(MaxWidth), GUILayout.Height(BGEditorUtility.MinRowHeight));
            else GUILayout.Label(text, guiStyle, GUILayout.Height(BGEditorUtility.MinRowHeight));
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
                    BGEditorUtility.ExitIf(selected == null, "Please select a row to remove");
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

        public void ClearSelected() => selected = default;

        public void InitSelected(T value) => selected = value;

        public interface BGListViewItemSelectable
        {
            bool CanBeSelected(T t);
        }
    }
}