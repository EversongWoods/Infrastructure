/*
<copyright file="BGEntitySelection.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGEntitySelection : BGTableSelection
    {
        public event Action DataChanged;

        private readonly BGMetaEntity meta;
        private readonly GUIContent labelContent;
        private readonly GUIContent moveUpContent;
        private readonly GUIContent moveDownContent;
        private readonly GUIContent deleteContent;
        private readonly GUIContent deselectContent;
        private readonly GUIContent duplicateContent;

        /*
 //does not work by some reason
 public bool CtrlPlus
{
    get { return Ctrl && Event.current.keyCode == KeyCode.Plus; }
}
public bool CtrlMinus
{
    get { return Ctrl && Event.current.keyCode == KeyCode.Minus; }
}
public bool Ctrl
{
    get { return Event.current.type == EventType.keyDown && Event.current.control; }
}*/

        public BGMetaEntity Meta => meta;

        public BGEntitySelection(BGMetaEntity meta)
        {
            this.meta = meta;

            labelContent = new GUIContent("Selected:", "Number of selected rows. Click or Click and drag over 'S' column to select/deselect rows");
            moveUpContent = new GUIContent("", "Move selected records 1 row up");
            moveDownContent = new GUIContent("", "Move selected records 1 row down");
            duplicateContent = new GUIContent("", "Duplicate selected rows");
            deleteContent = new GUIContent("", "Delete selected rows");
            deselectContent = new GUIContent("", "Clear selection");
        }

        public void Gui(BGTableEntities tableEntities)
        {
            GUILayout.Label(labelContent, BGStyle.Editor_label);
            GUILayout.Label("" + selected.Count, BGStyle.Editor_label);
            var options = BGEditorUtility.GetOptions(BGEditorUtility.MinRowHeight, BGEditorUtility.MinRowHeight);
            using (BGUsingEditor.DisableGUI(selected.Count == 0))
            {
                if (GUILayout.Button(moveUpContent, BGStyle.ButtonMoveUp, options)) Move(true);

                if (GUILayout.Button(moveDownContent, BGStyle.ButtonMoveDown, options)) Move(false);

                using (BGUsingEditor.DisableGUI(meta.IsManagingItsOwnEntities))
                {
                    if (GUILayout.Button(duplicateContent, BGStyle.ButtonCopy, options)) Duplicate();
                }

                using (BGUsingEditor.DisableGUI(meta.IsManagingItsOwnEntities))
                {
                    if (GUILayout.Button(deleteContent, BGStyle.ButtonDeleteNB, options)) Delete();
                }
            }

            if (GUILayout.Button(deselectContent, BGStyle.ButtonDeselect, options))
            {
                var allEntities = meta.EntitiesToList();
                var allSelected = EntitiesToList();
                var visible = tableEntities.Provider();

                var filtered = tableEntities.FilterEnabled ? tableEntities.EntityFilter.Entities : new List<BGEntity>(allEntities);
                tableEntities.TextFilter.Filter(filtered);
                tableEntities.Filter(filtered);
                tableEntities.EntityDeltaFilter.Filter(filtered);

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
        }

        private void Add(List<BGEntity> entities)
        {
            foreach (var entity in entities) Add(entity);
        }

        private void Remove(List<BGEntity> entities)
        {
            foreach (var entity in entities) Remove(entity);
        }


        private void Delete()
        {
            var entities = GatherEntities(true);
            BGEditorUtility.ExitOkIf(entities == null || entities.Count == 0, "Nothing to delete");
            BGEditorUtility.Confirm("Are you sure you want to delete " + entities.Count + " entities?", () =>
            {
                selected.Clear();
                meta.DeleteEntities(entities);
                FireDataChangedEvent();
                FireSelectionChangedEvent();
            });
        }

        private HashSet<BGEntity> GatherEntities(bool forDelete)
        {
            if (selected.Count == 0) return null;
            var repoProtection = BGAddonManagerModding.RepoProtection;
            if (!forDelete && repoProtection != null && repoProtection.IsAddDisabled(meta.Id)) return null;
            HashSet<BGEntity> entities = null;
            foreach (var id in selected)
            {
                var entity = meta.GetEntity(id);
                if (entity == null) continue;
                if (forDelete && repoProtection != null && repoProtection.IsDeleteDisabled(entity.MetaId, entity.Id)) continue;
                entities = entities ?? new HashSet<BGEntity>();
                entities.Add(entity);
            }

            return entities;
        }

        private void Duplicate()
        {
            var entities = GatherEntities(false);
            BGEditorUtility.ExitOkIf(entities == null || entities.Count == 0, "Nothing to duplicate");
            BGEditorUtility.Confirm("Are you sure you want to duplicate " + entities.Count + " entities?", () =>
            {
                foreach (var entity in entities) entity.Duplicate();
                FireDataChangedEvent();
            });
        }


        private void Move(bool up)
        {
            if (selected.Count == 0) return;
            var indexes = new List<int>(selected.Count);
            var min = int.MaxValue;
            var max = -1;
            foreach (var id in selected)
            {
                var entity = meta.GetEntity(id);
                if (entity == null) continue;

                if (min > entity.Index) min = entity.Index;
                if (max < entity.Index) max = entity.Index;
                indexes.Add(entity.Index);
            }

            if (indexes.Count == 0) return;

            BGEditorUtility.ExitIf(up && min == 0, "Can not move: you reached the top");
            BGEditorUtility.ExitIf(!up && max == meta.CountEntities - 1, "Can not move: you reached the bottom");

            BGEditorUtility.ResetHotControl();

            indexes.Sort();
            if (!up) indexes.Reverse();

            foreach (var index in indexes) meta.SwapEntities(index, up ? index - 1 : index + 1);

            FireDataChangedEvent();
        }

        public void Update()
        {
            List<BGId> toRemove = null;
            foreach (var id in selected)
            {
                if (meta.HasEntity(id)) continue;
                toRemove = toRemove ?? new List<BGId>();
                toRemove.Add(id);
            }

            if (toRemove == null) return;
            foreach (var id in toRemove) selected.Remove(id);
            FireSelectionChangedEvent();
        }


        private void FireDataChangedEvent()
        {
            DataChanged?.Invoke();
        }

        public void ForEachSelectedEntity(Action<BGEntity> action)
        {
            foreach (var id in selected)
            {
                var entity = meta.GetEntity(id);
                if (entity == null) continue;
                action(entity);
            }
        }

        //this method is bad/hacky- any replacement?
        public static BGTableEntities RetrieveFromActiveTable(ref string error, Action SelectionChanged)
        {
            error = null;
            if (!BGRepoWindow.Active) error = "BGDatabase window is not active";
            else
            {
                var window = BGRepoWindow.Instance;
                if (window == null || window.TabbedView == null) error = "Can not obtain reference to BGDatabase window";
                else
                {
                    var view = window.TabbedView.Views[window.TabbedView.SelectedTab];
                    if (!(view is BGSplitPaneDatabase viewType)) error = "Database tab is currently inactive in BGDatabase window";
                    else
                    {
                        if (!(viewType.RightView?.Delegate is BGTableEntities table))
                            error = "It looks like meta not selected or the currently selected meta does not support multiple selections";
                        else
                        {
                            if (viewType.LeftView?.Delegate is BGListViewMeta listView)
                            {
                                listView.SelectionChanged -= SelectionChanged;
                                listView.SelectionChanged += SelectionChanged;
                            }

                            if (table.EntitySelection == null) error = "Unknown error: EntitySelection is null";
                            else return table;
                        }
                    }
                }
            }

            return null;
        }

        public List<BGEntity> EntitiesToList()
        {
            var result = new List<BGEntity>();
            foreach (var id in selected)
            {
                var entity = meta.GetEntity(id);
                if (entity == null) continue;
                result.Add(entity);
            }

            return result;
        }

        /*
        public interface EntitySelectionProvider
        {
            BGEntitySelection EntitySelection { get; }
        }
    */
    }
}