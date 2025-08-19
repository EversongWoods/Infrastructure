/*
<copyright file="BGMetaListView.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGMetaListView
    {
        private const string DefaultName = "Default";
        private static Texture2D selectedTexture;

        private static Texture2D SelectedTexture => BGEditorUtility.Texture1X1(ref selectedTexture, () => BGEditorPrefs.SelectedRowColor);

        private readonly MetaTable metaTable;

        private readonly Action update;

        public BGMetaListView(Action update)
        {
            this.update = update;
            metaTable = new MetaTable(update, new BGMetaListModel(BGSettingsEditor.Model.MetaListViewModelActiveModel, false));
        }

        public void Show()
        {
            // BGPopup.PopupModal("Meta list settings", 400, 600, Gui);
            BGPopup.Popup("Meta list settings", 400, 600, Gui);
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
                    var newIndex = EditorGUILayout.Popup("View", selectedViewIndex, viewsOptions.ToArray(), BGStyle.Editor_MiniPopup);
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

                    if (BGEditorUtility.Button("Create new", 80))
                    {
                        var newModel = new BGMetaListViewModel
                        {
                            Id = BGId.NewId.ToString(),
                            Name = "NewView"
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
                        var newName = EditorGUILayout.TextField("View name", activeView == null ? DefaultName : activeView.Name, BGStyle.Editor_textField);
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
            }

            metaTable.Gui();
        }

        private class MetaTable : BGTableView<BGObject>
        {
            private readonly List<BGObject> data = new List<BGObject>();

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
                Provider = GetData;
                UseScrollView = true;
                AddColumns();
            }

            protected override void AdditionalHeader()
            {
                BGEditorUtility.Horizontal(new GUIStyle(BGStyle.TableBack) { padding = new RectOffset(0, 0, 1, 1) }, () =>
                {
                    using (BGUsingEditor.DisableGUI(model.IsDefault))
                    {
                        if (BGEditorUtility.Button("Select all "))
                            foreach (var o in data)
                                selection.Add(o);

                        if (BGEditorUtility.Button("Unselect all ")) selection.Clear();

                        GUILayout.Space(4);
                        if (GUILayout.Button("", BGStyle.ButtonMoveUp, BGEditorUtility.OptionsMinRect)) Move(true);

                        if (GUILayout.Button("", BGStyle.ButtonMoveDown, BGEditorUtility.OptionsMinRect)) Move(false);

                        GUILayout.FlexibleSpace();
                    }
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
                    var index = data.FindIndex(o => o.Id == id);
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
                    case false when max == data.Count - 1:
                        StartEffect("Can not move: you reached the bottom");
                        return;
                }

                indexes.Sort();
                if (!up) indexes.Reverse();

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

                Flush();
                update();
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

                Add(new ColumnString("Name", o => ((BGObjectWithNameI)o).Name, (o, s) =>
                {
                    ((BGMetaListModel.SeparatorModel)o).Name = s;
                    Flush();
                    update();
                })
                {
                    IsDisabled = o => model.IsDefault || o is BGMetaEntity,
                    GetWidth = () => 200
                });

                Add(new ColumnBool("Hidden", o => o is BGMetaEntity metaEntity && model.IsHidden(metaEntity), (o, b) =>
                {
                    model.SetHidden((BGMetaEntity)o, b);
                    update();
                })
                {
                    IsDisabled = o => model.IsDefault || o is BGMetaListModel.SeparatorModel,
                    GetWidth = () => 50
                });
                Add(new ColumnWithButton("Add separator", () => BGStyle.CellButtonLB, o =>
                {
                    return "Add separator";
                }, o =>
                {
                    action = () =>
                    {
                        var metaEntity = (BGMetaEntity)o;
                        data.Insert(data.IndexOf(metaEntity), new BGMetaListModel.SeparatorModel("NewSeparator"));
                        Flush();
                        update();
                    };
                })
                {
                    IsDisabled = o => model.IsDefault || o is BGMetaListModel.SeparatorModel,
                    GetWidth = () => 100
                });

                Add(new ColumnWithButton("D", () => BGStyle.ButtonDelete, o => "", o =>
                {
                    action = () =>
                    {
                        data.Remove(o);
                        Flush();
                        update();
                    };
                })
                {
                    IsDisabled = o => model.IsDefault || o is BGMetaEntity,
                    GetWidth = () => 22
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

            private void Update()
            {
                action = () =>
                {
                    Flush();
                    update();
                };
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

            private void Flush()
            {
                model.FromList(data);
                model.Flush();
            }

            private List<BGObject> GetData()
            {
                data.Clear();
                var metas = model.Metas;
                foreach (var meta in metas)
                {
                    AddSeparators(model.GetSeparators(meta));
                    data.Add(meta);
                }

                AddSeparators(model.GetSeparators(null));

                return data;
            }

            private void AddSeparators(List<BGMetaListModel.SeparatorModel> separators)
            {
                if (separators == null) return;
                foreach (var separator in separators) data.Add(separator);
            }
        }

        private class RowsSelection : BGTableSelection
        {
        }
    }
}