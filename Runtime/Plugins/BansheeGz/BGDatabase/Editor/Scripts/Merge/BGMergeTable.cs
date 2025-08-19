/*
<copyright file="BGMergeTable.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMergeTable : BGTableView<BGMergeModelA>
    {
        private readonly Func<BGRepo> repo1Provider;
        private readonly Func<BGRepo> repo2Provider;

        private readonly BGColumnWidthHandler<string, BGMergeModelA> columnWidthHandler;

        private List<BGMergeModelA> list;
        private BGView customGui;

        private bool updateRequested;
        private bool showChangedOrder;
        private readonly GUIContent showChangedOrderContent;
        private readonly TextureProviderOperation textureProviderOperation = new TextureProviderOperation();
        private readonly TextureProviderSource textureProviderSource = new TextureProviderSource();
        private bool rebuilding;

        public bool Rebuilding => rebuilding;

        public int Count => list?.Count ?? 0;


        public bool Valid
        {
            get
            {
                if (updateRequested) Rebuild();
                return repo1Provider() != null && repo2Provider() != null;
            }
        }


        public BGMergeTable(Func<BGRepo> repo1Provider, Func<BGRepo> repo2Provider) : base("List of changes", null)
        {
            UseScrollView = true;
            this.repo1Provider = repo1Provider;
            this.repo2Provider = repo2Provider;
            columnWidthHandler = new BGColumnWidthHandler<string, BGMergeModelA>();
            AddColumns();
            RequestUpdate();
            showChangedOrderContent = new GUIContent("Show changes in ordering", "Search for changes in physical order of Metas, Fields and Entities");
        }

        protected override void AdditionalHeader()
        {
            if (customGui != null) return;
            BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
            {
                BGEditorUtility.Toggle(showChangedOrderContent, showChangedOrder, b =>
                {
                    showChangedOrder = b;
                    Rebuild();
                }, GUILayout.Width(140));
                GUILayout.FlexibleSpace();
            });
        }

        public void RequestUpdate()
        {
            updateRequested = true;
        }

        private void Rebuild()
        {
            updateRequested = false;
            customGui = null;

            list?.Clear();
            if (!Valid) return;

            updateRequested = false;

            rebuilding = true;
            BGEditorUtility.InvokeDelayed(1, () =>
            {
                try
                {
                    list = new BGMerger(showChangedOrder).Merge(repo1Provider(), repo2Provider());
                    Provider = () => list;
                    updateRequested = false;
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
                finally
                {
                    rebuilding = false;
                    BGRepoWindow.RepaintInstance();
                }
            }, null);
        }

        public override void Gui()
        {
            if (updateRequested) Rebuild();

            if (rebuilding)
            {
                GUILayout.Label("searching...", BGStyle.Attention);
                return;
            }

            if (!Valid)
            {
                GUILayout.Label("Please, choose both databases", BGStyle.Attention);
                return;
            }

            if (customGui != null)
            {
                if (BGEditorUtility.Button("Return back")) Rebuild();
                else customGui.Gui();
            }
            else base.Gui();
        }

        private void AddColumns()
        {
            AddColumn(new Column("What changed?")
            {
                GetWidth = () => 100,
                Tooltip = () => "What is the source of the change? (Addon/Meta/Field/Entities)",
                Gui = (model, context) =>
                {
                    GUILayout.Label(model.Source.ToString(), BGStyle.CellLB, context.Options);
                    Overlay(textureProviderSource, model.Source);
                }
            });
            AddColumn(new Column("Operation")
            {
                GetWidth = () => 100,
                Tooltip = () => "Operation (add/remove/change)",
                Gui = (model, context) =>
                {
                    GUILayout.Label(model.Operation.ToString(), BGStyle.CellLB, context.Options);
                    Overlay(textureProviderOperation, model.Operation);
                }
            });
            AddColumn(new Column("Full name")
            {
                GetWidth = () => 200,
                Tooltip = () => "Source name (Addon/Meta/field)",
                Gui = (model, context) =>
                {
                    GUILayout.Label(model.SourceName, BGStyle.CellLB, context.Options);
                }
            });
            AddColumn(new Column("Id (if any)")
            {
                GetWidth = () => 170,
                Tooltip = () => "Id of Meta/Field",
                Gui = (model, context) =>
                {
                    GUILayout.Label(model.SourceId, BGStyle.CellLB, context.Options);
                }
            });
            AddColumn(new Column("Details")
            {
                GetWidth = () => 200,
                Tooltip = () => "Details about the changes",
                Gui = (model, context) =>
                {
                    if (model.Gui == null) GUILayout.Label(model.Details, BGStyle.CellLB, context.Options);
                    else
                    {
                        if (!GUILayout.Button(model.Details, BGStyle.CellButtonLB, context.Options)) return;

                        customGui = new DefaultView(model.Gui);
                    }
                }
            });
            AddColumn(new Column("Apply")
            {
                GetWidth = () => 80,
                Tooltip = () => "Click to apply the changes",
                Gui = (model, context) =>
                {
                    if (!GUILayout.Button("Apply", BGStyle.CellButton, context.Options)) return;

                    BGEditorUtility.CatchException(() =>
                    {
                        var oldCount = Provider().Count;
                        model.Apply();
                        repo1Provider().Events.FireAnyChange();
                        Rebuild();
                        var newCount = Provider().Count;
                        BGEditorUtility.ExitOkIf(newCount != 0 && newCount != oldCount - 1, "Rows changed. Please, review carefully");
                    });
                    GUIUtility.ExitGUI();
                }
            });
        }

        private void Overlay<T>(TextureProviderA<T> textureProvider, T modelOperation)
        {
            if (!BGEditorUtility.EventIsRepaint) return;
            var lastRect = GUILayoutUtility.GetLastRect();
            GUI.DrawTexture(lastRect, textureProvider[modelOperation]);
        }

        private void AddColumn(Column column)
        {
            columnWidthHandler.Bind(column, column.Name);

            Add(column);
        }

        private abstract class TextureProviderA<T>
        {
            private readonly Dictionary<T, Texture2D> key2Texture = new Dictionary<T, Texture2D>();

            public TextureProviderA() => Init();

            protected abstract void Init();

            public Texture2D this[T key] => key2Texture[key];

            protected void Add(T key, Texture2D texture2D) => key2Texture.Add(key, texture2D);

            protected static Texture2D New(byte R, byte G, byte B) => BGEditorUtility.Texture1X1(new Color32(R, G, B, 35));
        }

        private class TextureProviderOperation : TextureProviderA<BGMergeModelA.OperationEnum>
        {
            protected override void Init()
            {
                Add(BGMergeModelA.OperationEnum.Added, New(0, 255, 13));
                Add(BGMergeModelA.OperationEnum.Deleted, New(255, 37, 0));
                Add(BGMergeModelA.OperationEnum.Changed, New(0, 9, 255));
                Add(BGMergeModelA.OperationEnum.OrderChanged, New(255, 172, 0));

                Add(BGMergeModelA.OperationEnum.LocaleAdded, New(255, 0, 239));
                Add(BGMergeModelA.OperationEnum.LocaleDeleted, New(0, 255, 252));
            }
        }

        private class TextureProviderSource : TextureProviderA<BGMergeModelA.SourceEnum>
        {
            protected override void Init()
            {
                Add(BGMergeModelA.SourceEnum.Addon, New(255, 0, 46));
                Add(BGMergeModelA.SourceEnum.Entities, New(0, 255, 13));
                Add(BGMergeModelA.SourceEnum.Field, New(255, 222, 0));
                Add(BGMergeModelA.SourceEnum.Fields, New(255, 0, 236));
                Add(BGMergeModelA.SourceEnum.Meta, New(0, 17, 255));
                Add(BGMergeModelA.SourceEnum.Metas, New(255, 173, 0));
                Add(BGMergeModelA.SourceEnum.NotDefined, New(50, 0, 7));
                
                Add(BGMergeModelA.SourceEnum.Key, New(253, 226, 149));
                Add(BGMergeModelA.SourceEnum.Index, New(251, 207, 160));
                Add(BGMergeModelA.SourceEnum.View, New(227, 193, 187));
            }
        }
    }
}