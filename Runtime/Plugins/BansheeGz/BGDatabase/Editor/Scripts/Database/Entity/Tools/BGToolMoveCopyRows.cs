/*
<copyright file="BGToolMoveCopyRows.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGToolMoveCopyRows : BGEntityTool
    {
        private static readonly int FieldWidth = 120;

        private BGButtonGroup modeButtonGroup = new BGButtonGroup(
            new GUIContent("Mode"), FieldWidth,
            new[] { new GUIContent("Copy"), new GUIContent("Move") },
            new int[] { 100, 100 }, null);

        private BGButtonGroup whichRowsButtonGroup = new BGButtonGroup(
            new GUIContent("Which rows"), FieldWidth,
            new[] { new GUIContent("Selected Only"), new GUIContent("All") },
            new int[] { 100, 100 }, null);

        private bool assignNewIdsOnMove;

        private BGMetaEntity sourceMeta;
        private BGMetaEntity targetMeta;
        private MappedFieldsTable mappedFieldsTable;

        private readonly Dictionary<BGField, BGField> sourceField2Target = new Dictionary<BGField, BGField>();
        // private readonly List<BGField> sourceFields = new List<BGField>();

        // private int currentSourceField;
        // private int currentTargetField;
        private BGField fromField;
        private BGField toField;


        public override string Title => "Move or copy rows between tables";

        public override string Description => "This tool moves/copy rows between different tables";

        protected override Vector2 Size => new Vector2(500, 600);

        protected override bool RequireWindow => true;

        public override void Ui()
        {
            string error = null;
            var table = BGEntitySelection.RetrieveFromActiveTable(ref error, SelectionChanged);
            if (error != null || table?.EntitySelection == null)
            {
                sourceMeta = null;
                ClearAllTarget();
                ShowError(error ?? "Can not obtain entities selection");
            }
            else
            {
                var selection = table.EntitySelection;
                if (selection.Meta == null) ShowError("Can not retrieve source meta: please- refresh this window");
                else
                {
                    //Source
                    if (selection.Meta != sourceMeta || sourceMeta.IsDeleted)
                    {
                        sourceMeta = selection.Meta;
                        ClearAllTarget();
                    }

                    if (targetMeta?.IsDeleted == true) ClearAllTarget();

                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Source meta", FieldWidth);
                        BGEditorUtility.Label(sourceMeta.Name);
                    });

                    //Target
                    BGEditorUtility.Horizontal(() =>
                    {
                        BGEditorUtility.Label("Target meta", FieldWidth);

                        if (GUILayout.Button(targetMeta == null ? "None" : targetMeta.Name, targetMeta == null ? BGStyle.ButtonError : BGStyle.Button))
                        {
                            var listView = new BGFBMetasList(targetMeta, m => !Equals(m, sourceMeta));
                            listView.OnSelect = newMeta =>
                            {
                                if (newMeta == null) ClearAllTarget();
                                else
                                {
                                    ClearAllTarget();
                                    targetMeta = newMeta;
                                    AutoMap();
                                }

                                listView.Close();
                            };
                            BGPopup.Popup("Choose a meta", 400, BGEditorDataBinderFieldGo.DefaultListHeight, popup => listView.Gui(popup));
                        }

                        ;
                    });

                    if (targetMeta is BGMetaNestedContract) ShowError("Can not copy/move entities to the nested meta because parent entity is required field for nested meta and it can not be inferred");
                    else if (targetMeta != null && BGLocalizationEditorUglyHacks.ExcludedFromRowsCopyMove(targetMeta)) ShowError("Can not copy/move entities to this meta");
                    else
                    {
                        //Parameters
                        modeButtonGroup.Gui();
                        whichRowsButtonGroup.Gui();
                        BGEditorUtility.Horizontal(() =>
                        {
                            BGEditorUtility.Label("Selected entities", FieldWidth);
                            BGEditorUtility.Label(selection.Count + "/" + (sourceMeta == null ? "???" : "" + sourceMeta.CountEntities));
                        });
                        using (BGUsingEditor.DisableGUI(modeButtonGroup.Current != 1))
                        {
                            assignNewIdsOnMove = EditorGUILayout.Toggle(
                                new GUIContent("Assign new IDs on move", "If set to true, IDs will not be copied on move, new ones will be assigned"),
                                assignNewIdsOnMove, BGStyle.Editor_toggle
                            );
                        }

                        if (sourceMeta != null && targetMeta != null)
                        {
                            //mapped fields
                            if (mappedFieldsTable == null) mappedFieldsTable = new MappedFieldsTable(this);

                            BGEditorUtility.Horizontal(() =>
                            {
                                BGEditorUtility.Label("Mapped fields", 96);
                                BGEditorUtility.Label(sourceField2Target.Count + "/" + sourceMeta.CountFields);

                                /*
                                var sourceFieldsOptions = new List<string> { "[Choose a source field]" };
                                sourceFieldsOptions.AddRange(sourceMeta.FindFields(null, field => !sourceField2Target.ContainsKey(field)).ConvertAll(field => field.Name));
                                currentSourceField = EditorGUILayout.Popup(currentSourceField, sourceFieldsOptions.ToArray(), BGStyle.Editor_MiniPopup);


                                var targetFieldsOptions = new List<string> { currentSourceField == 0 ? "[Select a source field]" : "[Choose a target field]" };
                                if (currentSourceField != 0)
                                {
                                    var sourceField = sourceMeta.GetField(sourceFieldsOptions[currentSourceField]);
                                    targetFieldsOptions.AddRange(targetMeta.FindFields(null,
                                        field => !sourceField2Target.ContainsValue(field) && IsCompatible(sourceField, field)
                                    ).ConvertAll(field => field.Name));
                                }

                                currentTargetField = EditorGUILayout.Popup(currentTargetField, targetFieldsOptions.ToArray(), BGStyle.Editor_MiniPopup);
                                */
                                ShowField(sourceMeta, fromField, f => fromField = f, f => !sourceField2Target.ContainsKey(f), "Source field", 60);
                                using (BGUsingEditor.DisableGUI(fromField == null))
                                {
                                    ShowField(targetMeta, toField, f => toField = f, f => !sourceField2Target.ContainsValue(f) && IsCompatible(fromField, f), "Target field", 60);
                                }

                                using (BGUsingEditor.DisableGUI(fromField == null || toField == null))
                                {
                                    if (BGEditorUtility.Button("Add mapping", 100))
                                    {
                                        Map(fromField, toField);
                                        ClearFieldsChoice();
                                        BGEditorUtility.ExitGui();
                                    }
                                }

                                GUILayout.FlexibleSpace();
                            });
                            mappedFieldsTable.Gui();
                        }
                    }
                }
            }
        }

        private void ClearAllTarget()
        {
            targetMeta = null;
            ClearMapping();
        }

        private void ClearFieldsChoice()
        {
            fromField = null;
            toField = null;
        }

        private void ClearMapping()
        {
            ClearFieldsChoice();
            sourceField2Target.Clear();
        }

        private void AutoMap()
        {
            ClearMapping();
            if (sourceMeta == null || targetMeta == null) return;

            Map(sourceMeta.NameField, targetMeta.NameField);
            sourceMeta.ForEachField(field =>
            {
                var targetField = targetMeta.GetField(field.Name, false);
                if (targetField == null) return;
                if (!IsCompatible(field, targetField)) return;
                Map(field, targetField);
            }, field => !(field is BGFieldEntityName));
        }

        private void Map(BGField sourceField, BGField targetField) => sourceField2Target[sourceField] = targetField;

        private void UnMap(BGField sourceField) => sourceField2Target.Remove(sourceField);


        private bool IsCompatible(BGField sourceField, BGField targetField)
        {
            switch (sourceField)
            {
                case BGFieldStringAContract _ when targetField is BGFieldStringAContract: return true;
                case BGFieldNested _: return false;
            }


            if (BGLocalizationEditorUglyHacks.ExcludedFromBatchUpdate(sourceField) || BGLocalizationEditorUglyHacks.ExcludedFromBatchUpdate(targetField)) return false;

            if (!BGReplacementUtils.AreFieldTypesEqual(sourceField, targetField)) return false;

            if (sourceField is BGAssetLoaderA.WithLoaderI withLoader1)
            {
                var withLoader2 = (BGAssetLoaderA.WithLoaderI)targetField;
                if (withLoader1.AssetLoader.GetType() != withLoader2.AssetLoader.GetType()) return false;
            }

            switch (sourceField)
            {
                case BGFieldUnityObject unityObject:
                {
                    var field2 = (BGFieldUnityObject)targetField;
                    if (unityObject.AssetType != null || field2.AssetType != null)
                    {
                        if (unityObject.AssetType != field2.AssetType) return false;
                        if (unityObject.AllowSubclasses != field2.AllowSubclasses) return false;
                    }

                    break;
                }
                case BGFieldEnumI fieldEnumI:
                {
                    var field2 = (BGFieldEnumI)targetField;
                    if (fieldEnumI.EnumType != field2.EnumType) return false;
                    break;
                }
                case BGRelationI relationI:
                {
                    var field2 = (BGRelationI)targetField;
                    if (!Equals(relationI.RelatedMeta, field2.RelatedMeta)) return false;
                    break;
                }
                case BGManyTablesRelationI manyTablesRelationI:
                {
                    var field2 = (BGManyTablesRelationI)targetField;
                    var field2RelatedMetas = field2.RelatedMetas;
                    if (!manyTablesRelationI.RelatedMetas.All(field2RelatedMetas.Contains)) return false;
                    break;
                }
                case BGFieldUnityObjectList unityObjectList:
                {
                    var field2 = (BGFieldUnityObjectList)targetField;
                    if (unityObjectList.AssetType != null || field2.AssetType != null)
                    {
                        if (unityObjectList.AssetType != field2.AssetType) return false;
                        if (unityObjectList.AllowSubclasses != field2.AllowSubclasses) return false;
                    }

                    break;
                }
            }

            return true;
        }

        private void ShowError(string error)
        {
            BGEditorUtility.HelpBox(error, MessageType.Error);
        }

        private void SelectionChanged()
        {
            Repaint();
        }


        public override void DoIt()
        {
            BGEditorUtility.ExitIf(sourceMeta == null, "Source meta is not chosen");
            BGEditorUtility.ExitIf(targetMeta == null, "Target meta is not chosen");
            BGEditorUtility.ExitIf(targetMeta is BGMetaNestedContract, "Can not move/copy entities to nested meta");
            BGEditorUtility.ExitIf(BGLocalizationEditorUglyHacks.ExcludedFromRowsCopyMove(targetMeta), "Can not move/copy entities to this meta");
            var repoProtection = BGAddonManagerModding.RepoProtection;
            BGEditorUtility.ExitIf(repoProtection != null && repoProtection.IsAddDisabled(targetMeta.Id), "Data protection prohibits adding rows to target meta");

            foreach (var pair in sourceField2Target)
            {
                BGEditorUtility.ExitIf(pair.Key.IsDeleted, "Unexpected error: pair.Key.IsDeleted");
                BGEditorUtility.ExitIf(pair.Value.IsDeleted, "Unexpected error: pair.Value.IsDeleted");
                BGEditorUtility.ExitIf(!Equals(pair.Key.Meta, sourceMeta), "Unexpected error: !Equals(pair.Key.Meta, sourceMeta)");
                BGEditorUtility.ExitIf(!Equals(pair.Value.Meta, targetMeta), "Unexpected error: !Equals(pair.Value.Meta, targetMeta)");
            }

            BGEntitySelection selection = null;
            if (whichRowsButtonGroup.Current == 0)
            {
                //selected only
                string error = null;
                var table = BGEntitySelection.RetrieveFromActiveTable(ref error, SelectionChanged);
                if (table != null) selection = table.EntitySelection;
                BGEditorUtility.ExitIf(error != null, error);
                BGEditorUtility.ExitIf(selection == null, "Can not obtain entity selection");
                BGEditorUtility.ExitIf(selection.Selected.Count == 0, "You chose to move/copy only selected entities, but there are no selected entities");
            }

            if (sourceField2Target.Count < sourceMeta.CountFields)
                if (!BGEditorUtility.Confirm("You mapped only " + sourceField2Target.Count + " fields out of " + sourceMeta.CountFields +
                                             ". Unmapped fields values will not be copied! Are you sure?"))
                    return;


            var sourceEntities = sourceMeta.FindEntities(e => selection == null || selection.IsSelected(e), null);
            BGEditorUtility.ExitIf(sourceEntities.Count == 0, "No source entities");

            var moveMode = modeButtonGroup.Current == 1;
            var keepIds = moveMode && !assignNewIdsOnMove;
            var targetEntities = new List<BGEntity>();
            foreach (var sourceEntity in sourceEntities) targetEntities.Add(keepIds ? targetMeta.NewEntity(sourceEntity.Id) : targetMeta.NewEntity());
            foreach (var pair in sourceField2Target)
            {
                var sourceField = pair.Key;
                var targetField = pair.Value;
                for (var i = 0; i < sourceEntities.Count; i++)
                {
                    var sourceEntity = sourceEntities[i];
                    var targetEntity = targetEntities[i];
                    targetField.CopyValue(sourceField, sourceEntity.Id, sourceEntity.Index, targetEntity.Id);
                }
            }

            //move
            if (moveMode)
            {
                var toDelete = new List<BGEntity>(sourceEntities);
                if (repoProtection != null) toDelete.RemoveAll(entity => repoProtection.IsDeleteDisabled(entity.MetaId, entity.Id));
                sourceMeta.DeleteEntities(toDelete);
                selection?.Clear();
            }

            BGEditorUtility.ExitOk(sourceEntities.Count + " entities " + (moveMode ? "moved." : "copied."));
        }


        private class MappedFieldsTable : BGTableView<BGField>
        {
            private readonly BGToolMoveCopyRows tool;

            public MappedFieldsTable(BGToolMoveCopyRows tool) : base("Mapped fields", null)
            {
                this.tool = tool;
                Provider = () => tool.sourceField2Target.Keys.ToList();
                UseScrollView = true;

                Add(new ColumnString("Source field", field => field.Name)
                {
                    GetWidth = () => 200
                });
                Add(new ColumnString("Target field", field => BGUtil.Get(tool.sourceField2Target, field).Name)
                {
                    GetWidth = () => 200
                });
                Add(new ColumnWithButton("D", () => BGStyle.ButtonDelete, field => "", field =>
                {
                    tool.UnMap(field);
                    tool.ClearFieldsChoice();
                    BGEditorUtility.ExitGui();
                })
                {
                    GetWidth = () => BGEditorUtility.MinRowHeight
                });
            }
        }
    }
}