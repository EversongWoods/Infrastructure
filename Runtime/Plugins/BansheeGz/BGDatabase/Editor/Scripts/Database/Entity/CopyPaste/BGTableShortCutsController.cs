/*
<copyright file="BGTableShortCutsController.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using UnityEditor;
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

        private readonly BGDataProtectionUI dataProtectionUi;

        private GUIContent copyEnabledContent;

        private Operation operation;

        //effects
        private BGField targetIndicatorField;
        private BGId targetIndicatorEntityId;
        private readonly BGEditorUtility.EditorFloatingEffect effect;
        private readonly EditorWindow window;
        private bool startEffect;

        private bool enabled;
        private BGCopyPasteProcessorI processor;

        public bool Enabled => enabled;

        public BGTableShortCutsController(BGDataProtectionUI dataProtectionUi, EditorWindow window)
        {
            this.dataProtectionUi = dataProtectionUi;
            this.window = window ?? BGRepoWindow.Instance;
            effect = new BGEditorUtility.EditorFloatingEffect(this.window , "", .7f);
            effect.OnFinish += () => targetIndicatorEntityId = BGId.Empty;
        }
        public void Enable() => GUIUtility.keyboardControl = 0;

        public void Process(BGFieldViewContext context, BGField field, BGEntity entity)
        {
            if (!Enabled) return;

            if (Event.current.type == EventType.KeyDown && Event.current.control)
            {
                if (!context.LastRect.Contains(Event.current.mousePosition)) return;

                var keyCode = Event.current.keyCode;
                switch (keyCode)
                {
                    case KeyCode.C:
                    case KeyCode.X:
                    {
                        var aProcessor = BGCopyPasteProcessorRegistry.GetProcessor(field);
                        if (aProcessor == null) return;
                        targetIndicatorField = field;
                        targetIndicatorEntityId = entity.Id;
                        operation = Operation.Copy;
                        Catch(() =>
                        {
                            aProcessor.Copy(field, entity);
                            processor = aProcessor;
                            var effectMessage = "Value is copied";
                            if (keyCode == KeyCode.X)
                            {
                                processor.Clear(field, entity);
                                operation = Operation.Cut;
                                effectMessage = "Value is copied & cleared";
                            }
                            StartEffect(effectMessage);
                        });
                        break;
                    }
                    case KeyCode.V:
                    {
                        if (processor == null)
                        {
                            StartEffect("No value in clipboard", true);
                            return;
                        }
                        Catch(() =>
                        {
                            processor.Paste(field, entity);
                            targetIndicatorField = field;
                            targetIndicatorEntityId = entity.Id;
                            operation = Operation.Paste;
                            StartEffect("Value is pasted");
                        });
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

        private void Catch(Action action)
        {
            try
            {
                action();
            }
            catch (Exception e)
            {
                // Debug.LogException(e);
                StartEffect(e.Message ?? "unknown error", true);
            }
        }

        private void StartEffect(string message, bool error = false)
        {
            effect.Message = message;
            effect.Error = error;
            startEffect = true;
        }

        public void Gui()
        {
            BGEditorUtility.Assign(ref copyEnabledContent, () => new GUIContent("", "When this toggle is enabled- hover over a cell and " +
                                                                                    "press Ctrl+C to copy, Ctrl+X to cut and Ctrl+V to paste cell value. " +
                                                                                    "This toggle is auto-disabled when any control gets focus. " +
                                                                                    "If it's disabled, you can enable it again by clicking on this button. " +
                                                                                    "You can disable this mode at Settings->Preferences->Disable CopyPaste mode"));
            var enabled = Enabled;
            if (GUILayout.Button(copyEnabledContent, enabled ? BGStyle.CopyEnabled : BGStyle.CopyDisabled, BGEditorUtility.OptionsToolBarButton))
            {
                if (enabled) StartEffect("Enabled!");
                else Enable();
            }
        }

        public void PostProcess()
        {
            if (startEffect)
            {
                effect.Start(Event.current.mousePosition);
                startEffect = false;
            }

            effect.Process();
        }

        public void Started()
        {
            if (BGEditorUtility.EventIsLayout) enabled = GUIUtility.keyboardControl == 0 && window == EditorWindow.focusedWindow && !dataProtectionUi.PaintEnabled;
        }
    }
}