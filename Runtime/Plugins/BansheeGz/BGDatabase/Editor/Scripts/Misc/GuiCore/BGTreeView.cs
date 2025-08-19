/*
<copyright file="BGTreeView.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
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

        private T selected;

        public T Selected
        {
            get => selected;
            set
            {
                var changed = !Equals(selected, value);
                selected = value;
                if (changed && OnSelect != null)
                {
                    OnSelect(selected);
                    GUIUtility.ExitGUI();
                }
            }
        }

        internal int CurrentRow;

        public bool UseScrollView = true;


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
                        BGEditorUtility.ExitIf(selected == null, "Please, select a row to remove");
                        OnDelete(selected);
                    }
                });


            if (UseScrollView) scrollView.Gui(ShowData, false, false);
            else ShowData();
        }

        private void ShowData()
        {
            CurrentRow = 0;
            foreach (var root in Roots) root.OnGui();
        }

        public void OnGui(T obj)
        {
            var isCurrent = Equals(Selected, obj);
            var guiStyle = isCurrent
                ? BGStyle.CellSelected
                : (CurrentRow & 1) == 0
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


    //=========================================================  Node
    public sealed class BGTreeNode<T> where T : BGObjectWithNameI
    {
        private int MaxDepth = 1024;


        private readonly BGTreeView<T> tree;
        private BGTreeNode<T> parent;
        private List<BGTreeNode<T>> children;

        public bool Collapsed { get; set; }

        private bool HasChildren => !BGUtil.IsEmpty(children);

        private readonly T model;

        public T Model => model;

        public BGTreeNode<T> Parent
        {
            get => parent;
            set
            {
                if (parent == value) return;

                //remove from old parent
                if (parent != null && parent.children != null) parent.children.Remove(this);

                parent = value;
                if (parent == null) return;

                //remove from roots
                if (tree.Roots.Contains(this)) tree.Roots.Remove(this);

                //recursion check
                var currentParent = parent;
                var nestingLevel = 0;
                while (currentParent != null)
                {
                    if (currentParent == this) throw new BGException("Recursion check fail!");
                    if (nestingLevel > MaxDepth) throw new BGException("Recursion check fail! Unacceptable Nesting Level " + nestingLevel);

                    currentParent = currentParent.Parent;
                    nestingLevel++;
                }

                //add to parent
                parent.children = parent.children ?? new List<BGTreeNode<T>>();
                if (!parent.children.Contains(this)) parent.children.Add(this);
            }
        }

        private int Level
        {
            get
            {
                if (Parent == null) return 0;

                var parentLevel = Parent.Level;
                //just in case (recursion check)
                if (parentLevel > MaxDepth) throw new BGException("Recursion check fail! Unacceptable Nesting Level " + parentLevel);
                return parentLevel + 1;
            }
        }

        public BGTreeNode(BGTreeView<T> tree, T model)
        {
            this.tree = tree ?? throw new BGException("tree can not be null!");
            this.model = model;
        }

        public void ExpandCollapsed(bool collapsed, bool recursive)
        {
            Collapsed = collapsed;
            if (recursive) IterateChildren(child => child.ExpandCollapsed(collapsed, true));
        }

        private void IterateChildren(Action<BGTreeNode<T>> action)
        {
            if (BGUtil.IsEmpty(children)) return;

            foreach (var child in children) action(child);
        }

        public BGTreeNode<T> Find(Predicate<T> func)
        {
            return func(Model)
                ? this
                : children?.Select(child => child.Find(func)).FirstOrDefault(result => result != null);
        }

        private Texture2D NodeTexture
        {
            get
            {
                if (!HasChildren) return BGBinaryResources.BGTreeNodeLeaf.Texture;
                if (Collapsed) return BGBinaryResources.BGTreeNodeCollapsed.Texture;
                return BGBinaryResources.BGTreeNodeExpanded.Texture;
            }
        }

        public Vector2 OnGui()
        {
            tree.CurrentRow++;
            var result = Vector2.zero;
            var myPos = Vector2.zero;
            var nodeTexture = NodeTexture;

            var level = Level;
            BGEditorUtility.Horizontal(() =>
            {
                var textureRectWidth = 16 * (level + 1);
                //reserve space for texture
                var nodeTextureRect = GUILayoutUtility.GetRect(textureRectWidth, 0, new GUIStyle { fixedWidth = textureRectWidth }, GUILayout.Width(textureRectWidth));
                tree.OnGui(model);

                var availableHeight = GUILayoutUtility.GetLastRect().height;
                myPos = result = new Vector2(nodeTextureRect.xMax, nodeTextureRect.y + availableHeight / 2);

                var rect = new Rect(nodeTextureRect.xMax - nodeTexture.width, nodeTextureRect.y + (availableHeight - nodeTexture.height) / 2f, nodeTexture.width, nodeTexture.height);
                if (HasChildren)
                {
                    if (GUI.Button(rect, nodeTexture, GUIStyle.none)) Collapsed = !Collapsed;
                }
                else
                {
                    if (level == 0) GUI.DrawTexture(rect, nodeTexture);
                }
            });

            if (HasChildren) result.x -= nodeTexture.width;

            if (!HasChildren || Collapsed) return result;


            //Children
            var texture = tree.LinkTexture;
            //you need to change this offsets if you change texture!
            var linkStartX = myPos.x - 9;
            var linkStartY = myPos.y + 6;

            var connectorPosition = Vector2.zero;
            BGEditorUtility.Vertical(() =>
            {
                foreach (var child in children)
                {
                    connectorPosition = child.OnGui();
                    if (BGEditorUtility.EventIsRepaint)
                    {
                        //horizontal link
                        var position = new Rect(linkStartX, connectorPosition.y, connectorPosition.x - linkStartX, 1);
                        GUI.DrawTexture(position, texture, ScaleMode.StretchToFill);
                    }
                }
            });

            if (BGEditorUtility.EventIsRepaint)
            {
                //vertical link
                var position = new Rect(linkStartX, linkStartY, 1, connectorPosition.y - linkStartY);
                GUI.DrawTexture(position, texture, ScaleMode.StretchToFill);
            }

            return result;
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;
            return EqualityComparer<T>.Default.Equals(model, ((BGTreeNode<T>)obj).model);
        }

        public override int GetHashCode()
        {
            return EqualityComparer<T>.Default.GetHashCode(model);
        }
    }
}