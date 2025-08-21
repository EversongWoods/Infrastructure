/*
<copyright file="BGMergeTableA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMergeTableA : BGTableView<BGMergeModelA>
    {
        private readonly TextureProviderOperation textureProviderOperation = new TextureProviderOperation();
        private readonly TextureProviderSource textureProviderSource = new TextureProviderSource();
        private readonly BGColumnWidthHandler<string, BGMergeModelA> columnWidthHandler;

        protected List<BGMergeModelA> list;
        protected BGView customGui;
        protected Action OnReturn;
        private BGEditorUtility.EditorFloatingEffect effect;
        private Vector2 mousePos;

        private BGEditorUtility.EditorFloatingEffect Effect
        {
            get
            {
                if (effect != null) return effect;
                effect = new BGEditorUtility.EditorFloatingEffect(BGRepoWindow.Instance, "Id is copied!");
                return effect;
            }
        }

        protected BGMergeTableA(string name) : base(name, null)
        {
            Provider = () => list;
            columnWidthHandler = new BGColumnWidthHandler<string, BGMergeModelA>();
            AddColumns();
            
            HeightProvider = () => BGRepoWindow.Instance.SplitPaneHeight - BGEditorUtility.MinRowHeight * 4;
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
                    BGMergeOverlay.Overlay(textureProviderSource, model.Source);
                }
            });
            AddColumn(new Column("Operation")
            {
                GetWidth = () => 100,
                Tooltip = () => "Operation (add/remove/change)",
                Gui = (model, context) =>
                {
                    GUILayout.Label(model.Operation.ToString(), BGStyle.CellLB, context.Options);
                    BGMergeOverlay.Overlay(textureProviderOperation, model.Operation);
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
                GetWidth = () => 60,
                Tooltip = () => "Id of Meta/Field, press to copy to the clipboard",
                Gui = (model, context) =>
                {
                    var id = model.SourceId;
                    if(string.IsNullOrEmpty(id))GUILayout.Label(model.SourceId, BGStyle.CellLB, context.Options);
                    else if (GUILayout.Button(id, BGStyle.CellButtonLB, context.Options))
                    {
                        BGEditorUtility.CopyToClipboard(id);
                        Effect.Start(mousePos);
                    }
                },
            });
            AddColumn(new Column("Details")
            {
                GetWidth = () => 200,
                Tooltip = () => "Details about the changes",
                Gui = (model, context) =>
                {
                    if (model.Gui == null) GUILayout.Label(new GUIContent(model.Details, model.Details), BGStyle.Cell, context.Options);
                    else
                    {
                        if (!GUILayout.Button(model.Details, BGStyle.CellButton, context.Options)) return;

                        var tableContext = new BGMergeTableContext{ Header = BackHeader };
                        customGui = new DefaultView(() => model.Gui(tableContext));
                    }
                }
            });
        }

        private void BackHeader()
        {
            if (!GUILayout.Button(new GUIContent("BACK ", BGBinaryResources.BGNavigateBack.Texture), BGStyle.ButtonBack,
                GUILayout.Width(100), GUILayout.Height(BGEditorUtility.TableHeaderHeight))) return;
            customGui = null;
        }


        protected void AddColumn(Column column)
        {
            columnWidthHandler.Bind(column, column.Name);

            Add(column);
        }

        public override void Gui()
        {
            mousePos = Event.current.mousePosition;
            if (customGui != null)
            {
                customGui.Gui();
                /*
                if (BGEditorUtility.Button("Return back")) OnReturn?.Invoke();
                else customGui.Gui();
            */
            }
            else base.Gui();

            Effect.Process();
        }

        public class TextureProviderOperation : BGMergeOverlay.TextureProviderA<BGMergeModelA.OperationEnum>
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

        public class TextureProviderSource : BGMergeOverlay.TextureProviderA<BGMergeModelA.SourceEnum>
        {
            protected override void Init()
            {
                Add(BGMergeModelA.SourceEnum.Addon, New(255, 0, 46));
                Add(BGMergeModelA.SourceEnum.Entities, New(0, 255, 13));
                Add(BGMergeModelA.SourceEnum.Entity, New(0, 128, 13));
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