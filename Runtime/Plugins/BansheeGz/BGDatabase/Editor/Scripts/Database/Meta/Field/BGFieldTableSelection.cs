/*
<copyright file="BGFieldTableSelection.cs" company="Origine">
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
    public class BGFieldTableSelection : BGTableSelection
    {
        private readonly BGMetaEntity meta;
        private readonly BGTableMetaFields table;
        private readonly GUIContent labelContent;
        private readonly GUIContent toolsContent;
        private readonly GUIContent deselectContent;
        private readonly GUIContent moveUpContent;
        private readonly GUIContent moveDownContent;
        private bool throwStructureChanged;

        private List<BGField> SelectedFields => selected.Select(id => meta.GetField(id)).ToList();

        public BGFieldTableSelection(BGMetaEntity meta, BGTableMetaFields table)
        {
            this.meta = meta;
            this.table = table;
            labelContent = new GUIContent("Selected", "Number of selected fields. Click or Click and drag over 'S' column to select/deselect fields");
            toolsContent = new GUIContent("", "Tools for selected rows");
            deselectContent = new GUIContent("", "Select/deselect");
            moveUpContent = new GUIContent("", "Move selected fields 1 row up");
            moveDownContent = new GUIContent("", "Move selected fields 1 row down");
        }

        public void Gui()
        {
            if (throwStructureChanged)
            {
                throwStructureChanged = false;
                throw new BGMetaManagerA.MetaStructureChanged();
            }

            GUILayout.Label(labelContent, BGStyle.Editor_label);
            GUILayout.Label("" + selected.Count, BGStyle.Editor_label);
            var options = BGEditorUtility.OptionsToolBarButton;
            using (BGUsingEditor.DisableGUI(selected.Count == 0))
            {
                if (GUILayout.Button(moveUpContent, BGStyle.ButtonMoveUp, options)) Move(true);
                if (GUILayout.Button(moveDownContent, BGStyle.ButtonMoveDown, options)) Move(false);
                if (GUILayout.Button(toolsContent, BGStyle.Tools, options)) ShowTools();
            }


            if (GUILayout.Button(deselectContent, BGStyle.ButtonDeselect, options)) ShowSelectDeselect();
        }

        private void ShowTools()
        {
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent($"Change field type for selected fields"), false, () =>
            {
                BGChangeFieldTypeWindow.OpenChangeFieldTypeWindow(SelectedFields);
            });
            menu.AddItem(new GUIContent($"Delete selected fields"), false, Delete);
            menu.ShowAsContext();
        }

        private void Move(bool up)
        {
            if (!Move(up, id => meta.GetField(id), () => meta.CountFields, (i1, i2) => meta.SwapFields(i1, i2))) return;
            BGRepoWindow.RepaintInstance();
        }

        private void ShowSelectDeselect()
        {
            var allEntities = meta.FindFields();
            var allSelected = SelectedFields;
            var visible = table.Provider();

            var filtered = new List<BGField>(allEntities);
            if (table.FilterEnabled) filtered = table.Filter(filtered);

            var allPlus = allEntities.Count;
            var allPlusList = allEntities.Except(allSelected).ToList();
            var allPlusDelta = allPlusList.Count();

            var visiblePlus = visible.Count;
            var visiblePlusList = visible.Except(allSelected).ToList();
            var visiblePlusDelta = visiblePlusList.Count;

            var filteredPlus = filtered.Count;
            var filteredPlusList = filtered.Except(allSelected).ToList();
            var filteredPlusDelta = filteredPlusList.Count;

            var allMinus = allEntities.Count;
            var allMinusList = allSelected.ToList();
            var allMinusDelta = allMinusList.Count();

            var visibleMinus = visible.Count;
            var visibleMinusList = allSelected.Intersect(visible).ToList();
            var visibleMinusDelta = visibleMinusList.Count();

            var filteredMinus = filtered.Count;
            var filteredMinusList = allSelected.Intersect(filtered).ToList();
            var filteredMinusDelta = filteredMinusList.Count();
            BGPopup.Popup("Select/Deselect", 500, 150, popup =>
            {
                BGEditorUtility.UniformStyle(() =>
                {
                    BGEditorUtility.Horizontal(BGStyle.Pane, () =>
                    {
                        BGEditorUtility.Label("Selected: " + allSelected.Count + " Non-selected: " + (allPlus - allSelected.Count) + " Filtered: " + filteredPlus);
                        GUILayout.FlexibleSpace();
                        if (BGEditorUtility.Button("Invert", 60))
                        {
                            selected.Clear();
                            Add(allPlusList);
                            popup.Close();
                        }
                    });
                    BGEditorUtility.TabPanel("Select", () =>
                    {
                        BGEditorUtility.Horizontal(() =>
                        {
                            using (BGUsingEditor.DisableGUI(allPlusDelta == 0))
                            {
                                if (BGEditorUtility.Button("Select ALL (" + allPlus + " / +" + allPlusDelta + ")"))
                                {
                                    Add(allPlusList);
                                    popup.Close();
                                }
                            }

                            using (BGUsingEditor.DisableGUI(visiblePlusDelta == 0))
                            {
                                if (BGEditorUtility.Button("Select visible (" + visiblePlus + " / +" + visiblePlusDelta + ")"))
                                {
                                    Add(visiblePlusList);
                                    popup.Close();
                                }
                            }

                            using (BGUsingEditor.DisableGUI(filteredPlusDelta == 0))
                            {
                                if (BGEditorUtility.Button("Select filtered (" + filteredPlus + " / +" + filteredPlusDelta + ")"))
                                {
                                    Add(filteredPlusList);
                                    popup.Close();
                                }
                            }
                        });
                    });
                    BGEditorUtility.TabPanel("Deselect", () =>
                    {
                        BGEditorUtility.Horizontal(() =>
                        {
                            using (BGUsingEditor.DisableGUI(allMinusDelta == 0))
                            {
                                if (BGEditorUtility.Button("Deselect ALL (" + allMinus + " / -" + allMinusDelta + ")"))
                                {
                                    Remove(allMinusList);
                                    popup.Close();
                                }
                            }

                            using (BGUsingEditor.DisableGUI(visibleMinusDelta == 0))
                            {
                                if (BGEditorUtility.Button("Deselect visible (" + visibleMinus + " / -" + visibleMinusDelta + ")"))
                                {
                                    Remove(visibleMinusList);
                                    popup.Close();
                                }
                            }

                            using (BGUsingEditor.DisableGUI(filteredMinusDelta == 0))
                            {
                                if (BGEditorUtility.Button("Deselect filtered (" + filteredMinus + " / -" + filteredMinusDelta + ")"))
                                {
                                    Remove(filteredMinusList);
                                    popup.Close();
                                }
                            }
                        });
                    });
                });
            });
        }

        private void Delete()
        {
            var fields = SelectedFields;
            if (BGEditorUtility.CatchException(() =>
                {
                    foreach (var field in fields)
                    {
                        if (field.System) throw new Exception($"Can not delete the system field {field.Name}");
                        if (!string.IsNullOrEmpty(field.Addon)) throw new Exception($"Can not delete field {field.Name}, because it's used by addon {field.Addon}");
                    }
                }, null, null, false)) return;
            
            if (!EditorUtility.DisplayDialog("Confirmation", $"Are you sure you want to delete {selected.Count} fields?", "Ok", "Cancel")) return;
            
            for (var i = fields.Count - 1; i >= 0; i--)
            {
                var field = fields[i];
                field.Delete();
            }

            BGEditorUtility.ResetHotControl();
            throwStructureChanged = true;
            BGRepoWindow.RepaintInstance();
        }
        private void Add(List<BGField> entities)
        {
            foreach (var entity in entities) Add(entity);
        }

        private void Remove(List<BGField> entities)
        {
            foreach (var entity in entities) Remove(entity);
        }

        public void PostProcessColumn(BGField field)
        {
            if (!BGEditorUtility.EventIsRepaint) return;
            if (!IsSelected(field)) return;

            GUI.DrawTextureWithTexCoords(GUILayoutUtility.GetLastRect(), BGTableEntityRowHighlighter.SelectedTexture, new Rect(0, 0, 1, 1));
        }
    }
}