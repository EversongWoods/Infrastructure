/*
<copyright file="BGTreeView.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGTreeView<T> : BGView where T : BGObjectWithNameI
    {
        public readonly List<BGTreeNode<T>> Roots = new List<BGTreeNode<T>>();

        private Texture2D linkTexture;
        public Texture2D LinkTexture => BGEditorUtility.Texture1X1(ref linkTexture, () => BGStyle.GuiSkin == BGGuiSkin.Dark ? new Color(.77f, .77f, .77f, 1) : Color.black);

        private readonly string name;
        private readonly BGScrollView scrollView = new BGScrollView();

        public Action OnAdd;
        public Action<T> OnDelete;
        public Action<T> OnSelect;
        public Action CustomHeader;
        public Func<int> HeightProvider;

        private T selected;

        public T Selected
        {
            get => selected;
            set => SetSelected(value, true);
        }

        internal void SetSelected(T value, bool fireEvents)
        {
            var changed = !Equals(selected, value);
            selected = value;
            if (changed && fireEvents && OnSelect != null)
            {
                OnSelect(selected);
                GUIUtility.ExitGUI();
            }
        }

        public bool UseScrollView = true;

        public BGScrollView ScrollView => scrollView;

        protected BGTreeView(string name)
        {
            this.name = name;
        }

        public void ForEachRoot(Action<BGTreeNode<T>> action, Predicate<BGTreeNode<T>> filter = null)
        {
            for (var i = Roots.Count - 1; i >= 0; i--)
            {
                var root = Roots[i];
                if (filter == null || filter(root)) action(root);
            }
        }

        public BGTreeNode<T> Find(Predicate<T> func)
        {
            foreach (var root in Roots)
            {
                var result = root.Find(func);
                if (result != null) return result;
            }

            return null;
        }


        // private bool recordEvents;
        public override void Gui()
        {
            if (CustomHeader != null) CustomHeader();
            else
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
                });

            if (UseScrollView) scrollView.Gui(ShowData, false, false);
            else ShowData();
        }

        private Vector2 scrollViewPosition;

        private void ShowData()
        {
            if (UseScrollView && HeightProvider != null)
            {
                if (BGEditorUtility.EventIsLayout) scrollViewPosition = scrollView.Position;

                var offset = scrollViewPosition.y < BGEditorUtility.MinRowHeight ? 0 : (int)Mathf.Floor(scrollViewPosition.y / BGEditorUtility.MinRowHeight);
                var numberOfItems = (int)Mathf.Ceil(HeightProvider() / (float)BGEditorUtility.MinRowHeight);
                var context = new BGTreeRenderViewportContext(offset, offset + numberOfItems,
                    offset == 0 ? BGTreeRenderViewportContext.ViewPortState.ShowingData : BGTreeRenderViewportContext.ViewPortState.Header
                );
                foreach (var root in Roots) root.OnGui(context);
                if (context.viewPortFooter > 0) GUILayout.Space(context.viewPortFooter * BGEditorUtility.MinRowHeight);
                context.Complete();
            }
            else
            {
                var context = new BGTreeRenderContext();
                foreach (var root in Roots) root.OnGui(context);
            }
        }

        public void OnGui(BGTreeRenderContext context, T obj)
        {
            var isCurrent = Equals(Selected, obj);
            var guiStyle = isCurrent
                ? BGStyle.CellSelected
                : (context.CurrentRow & 1) == 0
                    ? BGStyle.Cell
                    : BGStyle.Cell2;

            ItemUi(obj, guiStyle, isCurrent);

            var @event = Event.current;
            if (@event.type == EventType.MouseDown && GUILayoutUtility.GetLastRect().Contains(@event.mousePosition)) Selected = obj;
        }

        protected virtual void ItemUi(T obj, GUIStyle style, bool isCurrent)
        {
            GUILayout.Label(obj.Name, style);
        }
    }
}