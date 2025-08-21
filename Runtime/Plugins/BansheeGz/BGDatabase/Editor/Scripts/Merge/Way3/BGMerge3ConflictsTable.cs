/*
<copyright file="BGMerge3ConflictsTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMerge3ConflictsTable : BGTableView<BGMergeConflictA>
    {
        private readonly BGMergeTableA.TextureProviderSource textureProviderSource = new BGMergeTableA.TextureProviderSource();
        private BGMergeConflictA currentModel;
        private BGMergeTableContext tableContext;
        private readonly BGPager<BGMergeConflictA> pager;
        private readonly List<BGMergeConflictA> models;

        public List<BGMergeConflictA> Models
        {
            get => models;
            set
            {
                models.Clear();
                models.AddRange(value);
            }
        }

        public BGMerge3ConflictsTable(List<BGMergeConflictA> models, bool usePager) : base("Conflicts", null)
        {
            this.models = models;
            Provider = () => this.models;
            if (usePager) pager = new BGPager<BGMergeConflictA>();

            Add(new Column("What changed?")
            {
                GetWidth = () => 100,
                Tooltip = () => "What is the source of the change? (Addon/Meta/Field/Entities)",
                Gui = (model, context) =>
                {
                    GUILayout.Label(model.Source.ToString(), BGStyle.CellLB, context.Options);
                    BGMergeOverlay.Overlay(textureProviderSource, model.Source);
                }
            });
            Add(new Column("Object")
            {
                GetWidth = () => 140,
                Tooltip = () => "Details about the source of the change",
                Gui = (model, context) =>
                {
                    var @object = model.Object;
                    GUILayout.Label(new GUIContent(@object, @object), BGStyle.CellLB, context.Options);
                }
            });
            Add(new Column("Repo #0 value")
            {
                GetWidth = () => 120,
                Gui = (model, context) => ValueGui(0, model, context),
                IsDisabled = m => m.Gui != null
            });
            Add(new Column("Repo #1 value")
            {
                GetWidth = () => 120,
                Gui = (model, context) => ValueGui(1, model, context),
                IsDisabled = m => m.Gui != null
            });
            Add(new Column("Repo #2 value")
            {
                GetWidth = () => 120,
                Gui = (model, context) => ValueGui(2, model, context),
                IsDisabled = m => m.Gui != null
            });
            Add(new Column("Can apply repo #2 value")
            {
                GetWidth = () => 150,
                Gui = (model, context) =>
                {
                    var error = model.CanApply();
                    GUILayout.Label(new GUIContent(error, error), error != null ? BGStyle.CellButtonInvalidLB : BGStyle.CellLB, context.Options);
                },
                IsDisabled = m => m.Gui != null
            });

            Add(new Column("E")
            {
                GetWidth = () => 60,
                Tooltip = () => "The number of unresolved conflicts",
                Gui = (model, context) =>
                {
                    var count = model.UnresolvedCount;
                    GUILayout.Label(count == 0 ? "" : "" + count, BGStyle.CellLB, context.Options);
                    if (count > 0 && BGEditorUtility.EventIsRepaint) GUI.DrawTextureWithTexCoords(GUILayoutUtility.GetLastRect(), BGMergeOverlay.RedTexture, new Rect(0, 0, 1, 1));
                }
            });

            Add(new Column("Details")
            {
                GetWidth = () => 100,
                Tooltip = () => "Details about the changes",
                Gui = (model, context) =>
                {
                    if (model.Gui == null) GUILayout.Label(new GUIContent(model.Details, model.Details), BGStyle.CellLB, context.Options);
                    else
                    {
                        if (!GUILayout.Button(model.Details, BGStyle.CellButtonLB, context.Options)) return;

                        currentModel = model;
                        tableContext = new BGMergeTableContext() { Header = BackHeader };
                    }
                }
            });
        }

        private void BackHeader()
        {
            if (!GUILayout.Button(new GUIContent("BACK ", BGBinaryResources.BGNavigateBack.Texture), BGStyle.ButtonBack,
                GUILayout.Width(100), GUILayout.Height(BGEditorUtility.TableHeaderHeight))) return;
            ResetCurrentModel();
        }

        private void ValueGui(int repoIndex, BGMergeConflictA model, BGFieldViewContext context)
        {
            if (model.Gui != null)
            {
                using (BGUsingEditor.DisableGUI(true))
                {
                    GUILayout.Label(new GUIContent(""), BGStyle.CellLB, context.Options);
                }

                return;
            }

            string value;
            var currentResolved = false;
            switch (repoIndex)
            {
                case 0:
                    value = model.Value0;
                    break;
                case 1:
                    value = model.Value1;
                    currentResolved = model.IsResolved && !model.ResolvingValue.Value;
                    break;
                case 2:
                    value = model.Value2;
                    currentResolved = model.IsResolved && model.ResolvingValue.Value;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(repoIndex));
            }

            if (repoIndex == 0)
            {
                using (BGUsingEditor.DisableGUI(true))
                {
                    GUILayout.Label(new GUIContent(value, value), BGStyle.CellLB, context.Options);
                }
            }
            else
            {
                var fieldContext = new BGFieldViewContext(context.Width - BGEditorUtility.MinRowHeight, context.Height, 0, 2);
                GUILayout.Label(new GUIContent(value, value), BGStyle.CellLB, fieldContext.Options);
                var rect = GUILayoutUtility.GetLastRect();
                using (BGUsingEditor.DisableGUI(currentResolved || (repoIndex == 2 && model.CanApply() != null)))
                {
                    if (GUILayout.Button(new GUIContent("u", value ?? ""), BGStyle.CellButtonLB, BGEditorUtility.OptionsMinRect)) model.Resolve(repoIndex == 2);
                }

                if (!BGEditorUtility.EventIsRepaint) return;
                if (model.ResolvingValue == null) GUI.DrawTextureWithTexCoords(rect, BGMergeOverlay.RedTexture, new Rect(0, 0, 1, 1));
                else
                {
                    if (currentResolved) GUI.DrawTextureWithTexCoords(rect, BGMergeOverlay.GreenTexture, new Rect(0, 0, 1, 1));
                }
            }
        }

        /*
        private void UseValueGui(BGMergeConflictA model, Predicate<bool> isSelected, GUILayoutOption[] options, Action setValue)
        {
            if (model.Gui != null) GUILayout.Label("", BGStyle.CellNoValueLB, options);
            else
            {
                var value = model.ResolvingValue;
                if (value == null)
                {
                    if (GUILayout.Button("Use", BGStyle.CellButtonInvalidLB, options)) setValue();
                }
                else
                {
                    var valueIsTrue = isSelected((bool)value);
                    if (valueIsTrue)
                    {
                        using (BGUsingEditor.DisableGUI(true)) GUILayout.Toggle(true, "", BGStyle.CellToggleLB, options);
                    }
                    else if (GUILayout.Toggle(false, "", BGStyle.CellToggleLB, options)) setValue();
                }
            }
        }
        */

        public bool AllResolved => models.All(conflictA => conflictA.IsResolved);
        public Action OnBack { private get; set; }

        protected override void OnHeaderDraw()
        {
            BGEditorUtility.Horizontal(() =>
            {
                if (OnBack != null)
                {
                    if (!GUILayout.Button(new GUIContent("BACK ", BGBinaryResources.BGNavigateBack.Texture), BGStyle.ButtonBack,
                        GUILayout.Width(100), GUILayout.Height(BGEditorUtility.TableHeaderHeight))) return;
                    OnBack();
                    GUIUtility.ExitGUI();
                }
                else
                {
                    if (HasError) GUILayout.Label(" Resolve all conflicts to proceed ", BGStyle.Attention, GUILayout.Width(200), GUILayout.Height(BGEditorUtility.TableHeaderHeight));
                }
            });
        }

        private bool HasError => models.Any(model => !model.IsResolved);

        protected override void AdditionalHeader()
        {
            if (pager == null) return;
            BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
            {
                pager.Gui();
                GUILayout.FlexibleSpace();
            });
        }

        public override void Gui()
        {
            if (currentModel != null) currentModel.Gui(tableContext);
            else base.Gui();
        }

        public void ResetCurrentModel()
        {
            tableContext = null;
            currentModel = null;
        }
    }
}