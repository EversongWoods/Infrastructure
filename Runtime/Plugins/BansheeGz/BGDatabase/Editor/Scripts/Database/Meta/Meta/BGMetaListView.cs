/*
<copyright file="BGMetaListView.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaListView
    {
        private const int availableHeight = 600;

        private const string DefaultName = "Default";
        private static Texture2D selectedTexture;

        private static Texture2D SelectedTexture => BGEditorUtility.Texture1X1(ref selectedTexture, () => BGEditorPrefs.SelectedRowColor);

        private readonly MetaTable metaTable;

        private readonly Action update;

        public BGMetaListView(Action update)
        {
            this.update = update;
            metaTable = new MetaTable(update, new BGMetaListModel(BGSettingsEditor.Model.MetaListViewModelActiveModel, false))
            {
                HeightProvider = () => availableHeight - BGEditorUtility.MinRowHeight * 2
            };
        }

        public void Show(Vector2 mousePos)
        {
            // BGPopup.PopupModal("Meta list settings", 400, 600, Gui);
            BGPopup.Popup("Meta list settings", 510, availableHeight, Gui, null, () => mousePos);
        }

        private void Gui(BGPopup popup)
        {
            metaTable.Window = popup;
            var model = BGSettingsEditor.Model;
            BGEditorUtility.Toggle("Show meta name filter", BGSettingsEditor.Model.ShowMetaListFilter, b =>
            {
                BGSettingsEditor.Model.ShowMetaListFilter = b;
                BGSettingsEditor.FireChange();
                update();
            });
            var selectedViewIndex = 0;
            var activeView = model.MetaListViewModelActiveModel;
            var viewsOptions = new List<string> { DefaultName };
            for (var i = 0; i < model.MetaListViewModels.Count; i++)
            {
                var viewModel = model.MetaListViewModels[i];
                var name = string.IsNullOrEmpty(viewModel.Name) ? "[No name]" : viewModel.Name;
                viewsOptions.Add(name);
                if (activeView == viewModel) selectedViewIndex = i + 1;
            }

            using (BGUsingEditor.LabelWidth(110))
            {
                BGEditorUtility.Horizontal(() =>
                {
                    var newIndex = EditorGUILayout.Popup("Preset", selectedViewIndex, viewsOptions.ToArray(), BGStyle.Editor_MiniPopup);
                    if (selectedViewIndex != newIndex)
                    {
                        if (newIndex == 0)
                        {
                            model.MetaListViewModelActive = null;
                            metaTable.Model = new BGMetaListModel(null, false);
                        }
                        else
                        {
                            var viewModel = model.MetaListViewModels[newIndex - 1];
                            model.MetaListViewModelActive = viewModel.Id;
                            metaTable.Model = new BGMetaListModel(viewModel, false);
                        }

                        update();
                        BGSettingsEditor.FireChange();
                        BGEditorUtility.ExitGui();
                    }

                    if (BGEditorUtility.Button("Create new", 82))
                    {
                        var newModel = new BGMetaListViewModel
                        {
                            Id = BGId.NewId.ToString(),
                            Name = "NewPreset"
                        };
                        model.MetaListViewModels = model.MetaListViewModels ?? new List<BGMetaListViewModel>();
                        model.MetaListViewModels.Add(newModel);
                        model.MetaListViewModelActive = newModel.Id;
                        metaTable.Model = new BGMetaListModel(newModel, false);
                        update();
                        BGSettingsEditor.FireChange();
                    }
                });

                using (BGUsingEditor.DisableGUI(activeView == null))
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        var newName = EditorGUILayout.TextField("Preset name", activeView == null ? DefaultName : activeView.Name, BGStyle.Editor_textField);
                        if (activeView != null)
                            if (!string.Equals(newName, activeView.Name))
                            {
                                activeView.Name = newName;
                                BGSettingsEditor.FireChange();
                            }

                        if (BGEditorUtility.Button("Delete", 80))
                        {
                            var activeModel = model.MetaListViewModelActiveModel;
                            BGEditorUtility.ExitIf(activeModel == null, "Can not delete default model");

                            model.MetaListViewModels = model.MetaListViewModels ?? new List<BGMetaListViewModel>();
                            model.MetaListViewModels.RemoveAll(viewModel => string.Equals(activeModel.Id, viewModel.Id));
                            model.MetaListViewModelActive = null;
                            metaTable.Model = new BGMetaListModel(null, false);
                            update();
                            BGSettingsEditor.FireChange();
                        }
                    });
                }

                if (activeView == null)
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label(new GUIContent("Order for GUI", "Metas order affects the order, metas are shown under Database or Configuration tabs (and in some other places) "),
                            (int)EditorGUIUtility.labelWidth);
                        var newOrder = (BGSettingsEditorModel.MetaOrderEnum)EditorGUILayout.EnumPopup(BGSettingsEditor.Model.MetasOrder, BGStyle.Editor_MiniPopup);
                        if (BGSettingsEditor.Model.MetasOrder != newOrder)
                        {
                            BGSettingsEditor.Model.MetasOrder = newOrder;
                            if (metaTable.Model.IsDefault) metaTable.Model.Sort();
                            BGSettingsEditor.FireChange();
                            update();
                        }
                    });
                }
            }

            metaTable.Gui();
        }

        private class MetaTable : BGTableView<BGMetaListModel.MetaListItemModel>
        {
            private BGPopup window;

            public BGPopup Window
            {
                set
                {
                    if (effect != null && effect.Window != value) effect.Window = value;
                    window = value;
                }
            }

            private BGMetaListModel model;

            public BGMetaListModel Model
            {
                get => model;
                set
                {
                    model = value;
                    selection.Clear();
                }
            }


            public readonly Action update;
            public Action action;

            private readonly BGTableSelection selection = new RowsSelection();
            private BGEditorUtility.EditorFloatingEffect effect;
            private bool startEffect;
            private readonly BGPager<BGMetaListModel.MetaListItemModel> pager;
            private string filter;
            private int pageSize;

            private BGEditorUtility.EditorFloatingEffect Effect
            {
                get
                {
                    if (effect != null) return effect;
                    effect = new BGEditorUtility.EditorFloatingEffect(window, "", .6f) { Error = true };
                    return effect;
                }
            }


            public MetaTable(Action update, BGMetaListModel model) : base("Metas", null)
            {
                this.model = model;
                this.update = update;
                pager = new BGPager<BGMetaListModel.MetaListItemModel>(() => this.model.Metas.Count)
                {
                    SizeGetter = () => pageSize,
                    SizeSetter = i => pageSize = i,
                    PageSize = 20
                };
                Provider = () =>
                {
                    var result = this.model.Metas;
                    if (!string.IsNullOrEmpty(filter))
                        result = result.Where(item =>
                        {
                            if (item.IsSeparator)
                            {
                                if (item.SeparatorName == null) return false;
                                return item.SeparatorName.IndexOf(filter, StringComparison.Ordinal) != -1;
                            }

                            return item.Meta.Name.IndexOf(filter, StringComparison.Ordinal) != -1;
                        }).ToList();
                    result = pager.Filter(result);
                    return result;
                };
                AddColumns();
            }

            protected override void OnHeaderDraw()
            {
                GUILayout.Space(2);
                BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 0, 0) }, () =>
                {
                    BGEditorUtility.Label("Selected:", GUILayout.Height(BGEditorUtility.TableHeaderHeight));
                    BGEditorUtility.Label("" + selection.Count, GUILayout.Height(BGEditorUtility.TableHeaderHeight), GUILayout.MinWidth(20));
                    using (BGUsingEditor.DisableGUI(model.IsDefault))
                    {
                        if (GUILayout.Button("Select all ", BGStyle.Button, GUILayout.Height(BGEditorUtility.TableHeaderHeight)))
                        {
                            foreach (var o in model.Metas) selection.Add(o);
                        }

                        if (GUILayout.Button("Unselect all ", BGStyle.Button, GUILayout.Height(BGEditorUtility.TableHeaderHeight))) selection.Clear();

                        GUILayout.Space(4);
                        if (GUILayout.Button("", BGStyle.ButtonMoveUp, GUILayout.Height(BGEditorUtility.TableHeaderHeight))) Move(true);

                        if (GUILayout.Button("", BGStyle.ButtonMoveDown, GUILayout.Height(BGEditorUtility.TableHeaderHeight))) Move(false);

                        if (GUILayout.Button("Hide", BGStyle.Button, GUILayout.Height(BGEditorUtility.TableHeaderHeight))) SetSelectionHidden(true);
                        if (GUILayout.Button("UnHide", BGStyle.Button, GUILayout.Height(BGEditorUtility.TableHeaderHeight))) SetSelectionHidden(false);
                    }
                });
            }

            private void SetSelectionHidden(bool value)
            {
                foreach (var item in model.Metas)
                {
                    if (!selection.IsSelected(item)) continue;
                    if (item.IsSeparator) continue;
                    item.Hidden = value;
                }

                FlushAndUpdate();
            }

            protected override void AdditionalHeader()
            {
                BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
                {
                    GUILayout.Label("Filter", BGStyle.Editor_label);
                    filter = GUILayout.TextField(filter, BGStyle.Editor_textField, GUILayout.Width(60));
                    if (GUILayout.Button("", string.IsNullOrEmpty(filter) ? BGStyle.ButtonClearFilter : BGStyle.ButtonClearFilterActive, BGEditorUtility.MinRowHeightOption)) filter = "";
                    GUILayout.Space(4);
                    pager.Gui();
                    GUILayout.FlexibleSpace();
                });
            }

            private void Move(bool up)
            {
                if (selection.Count == 0)
                {
                    StartEffect("Select row(s) first");
                    return;
                }

                var indexes = new List<int>(selection.Count);
                var min = int.MaxValue;
                var max = -1;
                foreach (var id in selection.Selected)
                {
                    var index = model.Metas.FindIndex(o => o.Id == id);
                    if (index == -1) continue;

                    if (min > index) min = index;
                    if (max < index) max = index;
                    indexes.Add(index);
                }

                if (indexes.Count == 0) return;

                switch (up)
                {
                    case true when min == 0:
                        StartEffect("Can not move: you reached the top");
                        return;
                    case false when max == model.Metas.Count - 1:
                        StartEffect("Can not move: you reached the bottom");
                        return;
                }

                indexes.Sort();
                if (!up) indexes.Reverse();

                var data = model.Metas;
                foreach (var index in indexes)
                {
                    var obj = data[index];
                    if (up)
                    {
                        data[index] = data[index - 1];
                        data[index - 1] = obj;
                    }
                    else
                    {
                        data[index] = data[index + 1];
                        data[index + 1] = obj;
                    }
                }

                FlushAndUpdate();
                BGEditorUtility.ExitGui();
            }

            private void StartEffect(string message)
            {
                Effect.Message = message;
                startEffect = true;
            }

            private void AddColumns()
            {
                Add(new Column("S")
                {
                    IsServiceColumn = true,
                    GetWidth = () => BGEditorUtility.MinRowHeight,
                    Tooltip = () => "Click or Click-And-Drag over this column to select/deselect rows ",
                    Gui = (entity, context) => selection.ColumnGui(entity, context, context.ColumnIndex == context.ColumnsCount - 1),
                    IsDisabled = o => model.IsDefault
                });

                Add(new ColumnString("Name", o => o.IsSeparator ? o.SeparatorName : o.Meta.Name, (o, s) =>
                {
                    o.SeparatorName = s;
                    FlushAndUpdate();
                })
                {
                    IsDisabled = o => model.IsDefault || !o.IsSeparator,
                    GetWidth = () => 300
                });

                Add(new ColumnBool("Hidden", o => !model.IsDefault && !o.IsSeparator && o.Hidden, (o, b) =>
                {
                    o.Hidden = b;
                    FlushAndUpdate();
                })
                {
                    IsDisabled = o => model.IsDefault || o.IsSeparator,
                    GetWidth = () => 50
                });
                Add(new ColumnWithButton("Add separator", () => BGStyle.CellButtonLB, o => "Add separator", o =>
                {
                    action = () =>
                    {
                        var metaEntity = o.Meta;
                        var data = model.Metas;
                        var index = data.FindIndex(item => !item.IsSeparator && item.Meta.Id == metaEntity.Id);
                        data.Insert(index, new BGMetaListModel.MetaListItemModel("NewSeparator"));
                        FlushAndUpdate();
                    };
                })
                {
                    IsDisabled = o => model.IsDefault || o.IsSeparator,
                    GetWidth = () => 100
                });

                Add(new ColumnWithButton("D", () => BGStyle.ButtonDelete, o => "", o =>
                {
                    action = () =>
                    {
                        model.Metas.Remove(o);
                        FlushAndUpdate();
                    };
                })
                {
                    IsDisabled = o => model.IsDefault || !o.IsSeparator,
                    GetWidth = () => BGEditorUtility.MinRowHeight
                });

                var columnsCount = ColumnCount;
                for (var i = 1; i < columnsCount; i++)
                {
                    var column = GetColumn(i);
                    column.AddGui((o, context) =>
                    {
                        if (selection.Selected.Contains(o.Id))
                            //selected
                            GUI.DrawTextureWithTexCoords(context.LastRect, SelectedTexture, new Rect(0, 0, 1, 1));
                    });
                }
            }

            public override void Gui()
            {
                base.Gui();
                if (action != null)
                {
                    action();
                    action = null;
                    BGEditorUtility.ExitGui();
                }

                if (startEffect)
                {
                    startEffect = false;
                    Effect.Start(Event.current.mousePosition);
                }

                effect?.Process();
            }

            private void Flush() => model.Flush();

            private void FlushAndUpdate()
            {
                model.Flush();
                update();
            }
        }

        private class RowsSelection : BGTableSelection
        {
        }
    }
}