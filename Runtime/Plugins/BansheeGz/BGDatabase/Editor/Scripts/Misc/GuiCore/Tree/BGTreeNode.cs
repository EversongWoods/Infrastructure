/*
<copyright file="BGTreeNode.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public sealed class BGTreeNode<T> where T : BGObjectWithNameI
    {
        private int MaxDepth = 1024;


        private readonly BGTreeView<T> tree;
        private BGTreeNode<T> parent;
        private List<BGTreeNode<T>> children;

        public bool Collapsed { get; set; }

        public bool HasChildren => !BGUtil.IsEmpty(children);

        private readonly T model;
        private bool repaintRequest;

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

        public List<BGTreeNode<T>> Children => children;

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

        public int VisibleChildrenCount => CountVisibleChildren(this);

        private static int CountVisibleChildren(BGTreeNode<T> node)
        {
            if (node.Collapsed) return 0;
            var children = node.Children;
            if (BGUtil.IsEmpty(children)) return 0;
            var result = 0;
            foreach (var child in children)
            {
                if (!child.Collapsed) result++;
                result += CountVisibleChildren(child);
            }

            return result;
        }

        //no viewport
        public Vector2 OnGui(BGTreeRenderContext context)
        {
            CheckRepaintRequest();

            context.CurrentRow++;
            var result = Vector2.zero;
            var myPos = Vector2.zero;
            var nodeTexture = NodeTexture;

            var level = Level;
            BGEditorUtility.Horizontal(() =>
            {
                var textureRectWidth = 16 * (level + 1);
                //reserve space for texture
                var nodeTextureRect = GUILayoutUtility.GetRect(textureRectWidth, 0, new GUIStyle { fixedWidth = textureRectWidth }, GUILayout.Width(textureRectWidth));
                tree.OnGui(context, model);

                var availableHeight = GUILayoutUtility.GetLastRect().height;
                myPos = result = new Vector2(nodeTextureRect.xMax, nodeTextureRect.y + availableHeight / 2);

                var rect = new Rect(nodeTextureRect.xMax - nodeTexture.width, nodeTextureRect.y + (availableHeight - nodeTexture.height) / 2f, nodeTexture.width, nodeTexture.height);
                if (HasChildren)
                {
                    if (GUI.Button(rect, nodeTexture, GUIStyle.none))
                    {
                        Collapsed = !Collapsed;
                        repaintRequest = true;
                    }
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
                    connectorPosition = child.OnGui(context);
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

        // viewport
        public void OnGui(BGTreeRenderViewportContext context)
        {
            var texture = tree.LinkTexture;
            CheckRepaintRequest();

            // var result = Vector2.zero;
            // var myPos = Vector2.zero;
            var nodeTexture = NodeTexture;
            const int xLinkOffset = 9;
            const int yLinkOffset = 6;
            const int levelOffset = 10;


            var level = Level;
            context.ProcessNode(this);

            var visible = context.state == BGTreeRenderViewportContext.ViewPortState.ShowingData;

            var myIndex = context.CurrentRow;
            var textureRectWidth = 8 + levelOffset * (level + 1);
            if (visible)
            {
                BGEditorUtility.Horizontal(() =>
                {
                    //reserve space for texture
                    var nodeTextureRect = GUILayoutUtility.GetRect(textureRectWidth, 0, new GUIStyle { fixedWidth = textureRectWidth }, GUILayout.Width(textureRectWidth));
                    tree.OnGui(context, model);

                    // myPos = result = new Vector2(nodeTextureRect.xMax, nodeTextureRect.y + BGEditorUtility.MinRowHeight / 2f);

                    var rect = new Rect(nodeTextureRect.xMax - nodeTexture.width, nodeTextureRect.y + (BGEditorUtility.MinRowHeight - nodeTexture.height) / 2f, nodeTexture.width,
                        nodeTexture.height);
                    if (HasChildren)
                    {
                        if (GUI.Button(rect, nodeTexture, GUIStyle.none))
                        {
                            Collapsed = !Collapsed;
                            repaintRequest = true;
                        }
                    }
                    else
                    {
                        if (level == 0) GUI.DrawTexture(rect, nodeTexture);
                    }

                    if (level > 0 && BGEditorUtility.EventIsRepaint)
                    {
                        //horizontal link
                        var pos = new Rect(nodeTextureRect.xMax - levelOffset - xLinkOffset, nodeTextureRect.y + (BGEditorUtility.MinRowHeight / 2f),
                            HasChildren ? 4 : levelOffset + xLinkOffset, 1
                        );

                        GUI.DrawTexture(pos, texture, ScaleMode.StretchToFill);
                    }
                });
            }

            context.CurrentRow++;


            if (!HasChildren || Collapsed) return;


            //Children
            var myX = textureRectWidth;
            var myY = myIndex * BGEditorUtility.MinRowHeight;
            var linkStartX = myX - xLinkOffset;
            var linkStartY = myY + BGEditorUtility.MinRowHeight - yLinkOffset;
            var lastChildIndex = 0;

            foreach (var child in children)
            {
                lastChildIndex = context.CurrentRow;
                child.OnGui(context);
            }

            if (BGEditorUtility.EventIsRepaint)
            {
                var lastChildVisible = context.visibleStart <= lastChildIndex && (lastChildIndex < context.visibleEnd || context.visibleEnd == -1);
                var viewPortBetween = context.visibleStart > myIndex && lastChildIndex >= context.visibleEnd;
                if (visible || lastChildVisible || viewPortBetween)
                {
                    //vertical link
                    var position = new Rect(linkStartX, linkStartY, 1, (lastChildIndex - myIndex) * BGEditorUtility.MinRowHeight - 5);
                    GUI.DrawTexture(position, texture, ScaleMode.StretchToFill);
                }
            }
        }

        private void CheckRepaintRequest()
        {
            if (!repaintRequest || !BGEditorUtility.EventIsRepaint) return;
            repaintRequest = false;
            Event.current.Use();
            BGEditorUtility.ExitGui();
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

/* original BAD implementation
for (var i = 0; i < Roots.Count; i++)
{
    var node = Roots[i];
    switch (state)
    {
        case State.Header:
            var itemsToShow = node.VisibleChildrenCount + 1;
            var newCurrent = itemsToShow + CurrentRow;
            if (newCurrent > offset)
            {
                state = State.ShowingData;
                if (CurrentRow > 0) GUILayout.Space(CurrentRow * BGEditorUtility.MinRowHeight);
                node.OnGui();
            }
            else CurrentRow = newCurrent;

            break;
        case State.ShowingData:
            if (CurrentRow > limit)
            {
                state = State.Footer;
                footer += node.VisibleChildrenCount + 1;
            }
            else node.OnGui();

            break;
        case State.Footer:
            footer += node.VisibleChildrenCount + 1;
            break;
        default:
            throw new ArgumentOutOfRangeException();
    }
}

if (footer > 0) GUILayout.Space(footer * BGEditorUtility.MinRowHeight);
*/