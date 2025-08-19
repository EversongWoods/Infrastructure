/*
<copyright file="BGTableShortCutsController.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


using System;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGTableShortCutsController
    {
        private enum Operation
        {
            Copy,
            Paste,
            Cut
        }

        // private readonly LiveHighlighter highlighter;
        private readonly BGDataProtectionUI dataProtectionUi;

        private GUIContent copyEnabledContent;

        private BGField sourceField;
        private BGId sourceEntityId;

        private Operation operation;

        //effects
        private BGField targetIndicatorField;
        private BGId targetIndicatorEntityId;

        //effects
        private readonly BGEditorUtility.EditorFloatingEffect effect = new BGEditorUtility.EditorFloatingEffect(BGRepoWindow.Instance, "", .6f);
        private bool startEffect;

        private bool enabled;

        public bool Enabled => enabled;

        public BGTableShortCutsController(BGDataProtectionUI dataProtectionUi)
        {
            this.dataProtectionUi = dataProtectionUi;
            // highlighter = new LiveHighlighter(this);
            effect.OnFinish += () => targetIndicatorEntityId = BGId.Empty;
        }


        public void Enable() => GUIUtility.keyboardControl = 0;

        public void Process(BGFieldViewContext context, BGField field, BGEntity entity)
        {
            if (!Enabled) return;

            // highlighter.Process(context, field, entity);

            if (Event.current.type == EventType.KeyDown && Event.current.control)
            {
                if (!context.LastRect.Contains(Event.current.mousePosition)) return;

                var keyCode = Event.current.keyCode;
                switch (keyCode)
                {
                    case KeyCode.C:
                    case KeyCode.X:
                    {
                        if (!CheckFieldCompatible(field)) return;
                        Copy(field, entity);
                        if (keyCode == KeyCode.X)
                        {
                            field.ClearValue(entity.Index);
                            operation = Operation.Cut;
                            StartEffect("Value is cut");
                        }
                        else StartEffect("Value is copied");

                        break;
                    }
                    case KeyCode.V:
                    {
                        if (!CheckFieldCompatible(field)) return;
                        Paste(field, entity);
                        break;
                    }
                }
            }

            if (effect.Active && !effect.Error && BGEditorUtility.EventIsRepaint && targetIndicatorField != null
                && targetIndicatorField.Id == field.Id && targetIndicatorEntityId == entity.Id && effect.Elapsed < .2f)
            {
                //highlight
                GUIStyle style;
                switch (operation)
                {
                    case Operation.Copy:
                        style = BGStyle.CopyIndicator;
                        break;
                    case Operation.Paste:
                        style = BGStyle.PasteIndicator;
                        break;
                    case Operation.Cut:
                        style = BGStyle.CutIndicator;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("operation");
                }

                GUI.Label(context.LastRect, "", style);
            }
        }

        private bool CheckFieldCompatible(BGField field)
        {
            if (field is BGFieldNested || BGLocalizationEditorUglyHacks.ExcludedFromBatchUpdate(field))
            {
                StartEffect("Copy paste is not supported for this field", true);
                return false;
            }

            if (field.System && !(field is BGFieldEntityName))
            {
                StartEffect("System fields does not support copy/paste", true);
                return false;
            }

            return true;
        }

        private void Paste(BGField fieldToPaste, BGEntity entity)
        {
            if (sourceField == null)
            {
                StartEffect("No value to paste", true);
                return;
            }

            var sourceEntity = sourceField.Meta.GetEntity(sourceEntityId);
            if (sourceEntity == null)
            {
                StartEffect("Source entity was deleted", true);
                return;
            }

            if (!IsCompatible(sourceField, fieldToPaste))
            {
                StartEffect("Incompatible fields", true);
                return;
            }

            fieldToPaste.CopyValue(sourceField, sourceEntityId, sourceEntity.Index, entity.Id);
            fieldToPaste.FireValueChanged(entity);
            operation = Operation.Paste;
            targetIndicatorEntityId = entity.Id;
            targetIndicatorField = fieldToPaste;
            StartEffect("Value is pasted");
        }

        private static bool IsCompatible(BGField sourceField, BGField targetField)
        {
            if (sourceField == null || targetField == null) return false;
            if (sourceField is BGFieldStringA && targetField is BGFieldStringA) return true;


            var compatible = sourceField.GetType() == targetField.GetType();
            if (compatible)
                switch (sourceField)
                {
                    case BGRelationI relationI:
                        compatible = Equals(relationI.RelatedMeta, ((BGRelationI)targetField).RelatedMeta);
                        break;
                    case BGManyTablesRelationI manyTablesRelationI:
                    {
                        var sourceRelatedMetas = manyTablesRelationI.RelatedMetas;
                        var targetRelatedMetas = ((BGManyTablesRelationI)targetField).RelatedMetas;
                        compatible = sourceRelatedMetas.All(targetRelatedMetas.Contains);
                        break;
                    }
                    case BGAssetLoaderA.WithLoaderI withLoaderI:
                    {
                        var targetFieldWithLoader = (BGAssetLoaderA.WithLoaderI)targetField;
                        if (withLoaderI.AssetLoader.GetType() != targetFieldWithLoader.AssetLoader.GetType()) return false;
                        if (withLoaderI is BGFieldUnityObject sourceFieldUo)
                        {
                            var targetFieldUO = targetField as BGFieldUnityObject;
                            if (targetFieldUO.AssetType != null)
                            {
                                if (sourceFieldUo.AssetType == null) return false;
                                if (sourceFieldUo.AssetType == targetFieldUO.AssetType) return true;

                                return targetFieldUO.AllowSubclasses && sourceFieldUo.AssetType.IsSubclassOf(targetFieldUO.AssetType);
                            }
                        }

                        break;
                    }
                }

            return compatible;
        }

        private void StartEffect(string message, bool error = false)
        {
            effect.Message = message;
            effect.Error = error;
            startEffect = true;
        }

        private void Copy(BGField field, BGEntity entity)
        {
            sourceField = targetIndicatorField = field;
            sourceEntityId = targetIndicatorEntityId = entity.Id;
            operation = Operation.Copy;
        }

        public void Gui()
        {
            BGEditorUtility.Assign(ref copyEnabledContent, () => new GUIContent("", "When this toggle is enabled- hover over a cell and " +
                                                                                    "press Ctrl+C to copy, Ctrl+X to cut and Ctrl+V to paste cell value. " +
                                                                                    "This toggle is auto-disabled when any control gets focus. " +
                                                                                    "If it's disabled, you can enable it again by clicking on this button. " +
                                                                                    "You can disable this mode at Settings->Preferences->Disable CopyPaste mode"));
            var enabled = Enabled;
            if (GUILayout.Button(copyEnabledContent, enabled ? BGStyle.CopyEnabled : BGStyle.CopyDisabled, BGEditorUtility.OptionsMinRect))
            {
                if (enabled)
                {
                    sourceField = null;
                    StartEffect("Enabled!");
                }
                else Enable();
            }
        }

        public void PostProcess()
        {
            // highlighter.End();


            if (startEffect)
            {
                effect.Start(Event.current.mousePosition);
                startEffect = false;
            }

            effect.Process();
        }

        public void Started()
        {
            // highlighter.Start();
            if (BGEditorUtility.EventIsLayout) enabled = GUIUtility.keyboardControl == 0 && BGRepoWindow.HasFocus && !dataProtectionUi.PaintEnabled;
        }

        /*
         //does not work properly after virtual viewport was  implemented
        private class LiveHighlighter
        {
            private static readonly Color arrowColor = new Color32(89, 186, 209, 255);


            private BGField fromField;
            private BGId fromEntityId;
            private Rect fromRect;

            private BGField toField;
            private BGId toEntityId;
            private Rect toRect;

            private bool scanStartPosition;

            private readonly BGTableShortCutsController controller;


            public LiveHighlighter(BGTableShortCutsController controller)
            {
                this.controller = controller;
            }

            public void Process(BGFieldViewContext context, BGField field, BGEntity entity)
            {
                if (!scanStartPosition || controller.sourceField == null || !BGEditorUtility.EventIsRepaint) return;


                if (controller.sourceField.Id == field.Id && controller.sourceEntityId == entity.Id)
                {
                    fromField = controller.sourceField;
                    fromEntityId = entity.Id;
                    fromRect = context.LastRect;
                }
                else
                {
                    var lastRect = context.LastRect;
                    if (lastRect.Contains(Event.current.mousePosition))
                    {
                        toField = field;
                        toEntityId = entity.Id;
                        toRect = lastRect;
                    }
                }
            }

            public void End()
            {
                if (!scanStartPosition) return;
                if (!BGEditorUtility.EventIsRepaint) return;

                //fromField is a field on the screen, trueFromField can be hidden
                var trueFromField = fromField ?? controller.sourceField;

                if (trueFromField != null) BGRepoWindow.RepaintInstance();
                if (trueFromField == null || toField == null) return;
                var trueFromEntityId = fromEntityId;
                if (trueFromEntityId.IsEmpty) trueFromEntityId = controller.sourceEntityId;

                if (trueFromField.Id == toField.Id && trueFromEntityId == toEntityId) return;
                var fromEntity = trueFromField.Meta.GetEntity(trueFromEntityId);
                if (fromEntity == null) return;

                var compatible = IsCompatible(trueFromField, toField);
                if (fromField != null) GUI.Label(fromRect, "", BGStyle.CopyIndicator2);
                if (compatible) GUI.Label(toRect, "", BGStyle.PasteIndicator2);

                var mousePosition = Event.current.mousePosition;

                if (fromField != null)
                {
                    var fromRectCenter = fromRect.center;
                    Handles.BeginGUI();
                    if (compatible)
                    {
                        Handles.color = arrowColor;
                        var angle = Vector2.SignedAngle(Vector2.right, fromRectCenter - mousePosition);
                        Handles.DrawLine(GetArrowLine(angle + 15, mousePosition), mousePosition);
                        Handles.DrawLine(GetArrowLine(angle - 15, mousePosition), mousePosition);
                    }
                    else
                    {
                        Handles.color = Color.red;
                    }

                    Handles.DrawLine(fromRectCenter, mousePosition);
                    Handles.EndGUI();

                    var circleTexture = BGBinaryResources.BGCopySourceCicle.Texture;
                    GUI.DrawTexture(new Rect(
                        fromRectCenter.x - circleTexture.width * .5f,
                        fromRectCenter.y - circleTexture.height * .5f,
                        circleTexture.width, circleTexture.height
                    ), circleTexture);
                }

                if (!controller.effect.Active)
                {
                    var style = BGStyle.TransparentBox;
                    GUIContent message;
                    if (compatible)
                    {
                        var val = trueFromField.ToString(fromEntity.Index);
                        message = new GUIContent("Press V to copy value [" + (string.IsNullOrEmpty(val) ? "null" : val) + "]");
                    }
                    else
                    {
                        style = new GUIStyle(style) {normal = {textColor = Color.red}};
                        message = new GUIContent("Incompatible fields");
                    }

                    GUI.Label(new Rect(mousePosition, style.CalcSize(message)), message, style);
                }
            }

            private static Vector2 GetArrowLine(float angle, Vector2 mousePosition)
            {
                var magnitude = 15;
                var angleRad = angle * Mathf.Deg2Rad;
                var x = mousePosition.x + Mathf.Cos(angleRad) * magnitude;
                var y = mousePosition.y + Mathf.Sin(angleRad) * magnitude;
                var vector2 = new Vector2(x, y);
                return vector2;
            }

            public void Start()
            {
                fromField = null;
                toField = null;
                fromEntityId = BGId.Empty;
                toEntityId = BGId.Empty;
                if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.LeftControl)
                {
                    scanStartPosition = true;
                    BGRepoWindow.RepaintInstance();
                }

                if (Event.current.type == EventType.KeyUp && Event.current.keyCode == KeyCode.LeftControl)
                {
                    scanStartPosition = false;
                }
            }
        }
    */
    }
}