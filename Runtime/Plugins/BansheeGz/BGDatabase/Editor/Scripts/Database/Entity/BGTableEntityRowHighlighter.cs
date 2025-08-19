/*
<copyright file="BGTableEntityRowHighlighter.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGTableEntityRowHighlighter
    {
        private const bool Disabled = false;
        private static Texture2D selectedTexture;

        public static Texture2D SelectedTexture =>
            BGEditorUtility.Texture1X1(ref selectedTexture, () => BGEditorPrefs.GuiSkin == (int)BGGuiSkin.Dark ? BGEditorPrefs.SelectedRowColorDS : BGEditorPrefs.SelectedRowColor);

        private int controlAtRowStart;
        private BGId activeEntityId;
        private BGId activeFieldId;
        private static Texture2D currentTexture;
        private int controlAtFieldEnd;

        private static Texture2D CurrentTexture =>
            BGEditorUtility.Texture1X1(ref currentTexture, () => BGEditorPrefs.GuiSkin == (int)BGGuiSkin.Dark ? BGEditorPrefs.CurrentRowColorDS : BGEditorPrefs.CurrentRowColor);

        private BGEntitySelection selection;

        private BGEntityViewContext.ViewSource viewSource;

        public BGEntitySelection Selection
        {
            set
            {
                selection = value;
                SetActiveCell(BGId.Empty, BGId.Empty);
            }
        }

        private static int LastControl => GUIUtility.GetControlID(FocusType.Passive) - 1;

        public BGEntityViewContext.ViewSource ViewSource
        {
            set => viewSource = value;
        }

        public void Reset()
        {
            if (Disabled) return;
            if (selectedTexture != null)
            {
                Object.DestroyImmediate(selectedTexture);
                selectedTexture = null;
            }

            if (currentTexture != null)
            {
                Object.DestroyImmediate(currentTexture);
                currentTexture = null;
            }
        }

        public void Started()
        {
            if (Disabled) return;
            //GUIUtility.hotControl > 0
            if (Event.current.type == EventType.MouseUp && Event.current.button == 0)
                if (GUIUtility.keyboardControl == 0 && GUIUtility.hotControl == 0)
                    SetActiveCell(BGId.Empty, BGId.Empty);

            //not working!!
            /*
            if (Event.current.type == EventType.KeyDown && Event.current.keyCode==KeyCode.Return && BGRepoWindow.Active)
            {
                sendTabKey = true;
                Event.current.Use();
                // BGRepoWindow.Instance.SendEvent(Event.KeyboardEvent("tab"));
                // BGEditorUtility.ExitGui();
            }

            if (sendTabKey)
            {
                sendTabKey = false;
                BGRepoWindow.Instance.SendEvent(Event.KeyboardEvent("tab"));
                BGEditorUtility.ExitGui();
            }
        */
        }

        private bool sendTabKey;

        public void RowStarted(BGEntity entity)
        {
            if (Disabled) return;
            controlAtRowStart = LastControl;
        }

        public void RowEnded(BGEntity entity)
        {
            if (Disabled) return;
            var hotControlEnd = LastControl;

            if (!RowEndedCheckControl(entity, GUIUtility.hotControl, hotControlEnd)) RowEndedCheckControl(entity, GUIUtility.keyboardControl, hotControlEnd);
        }

        public void BeforeShowData()
        {
        }

        public void AfterShowData()
        {
            if (Disabled) return;
            var editRequestEntityId = viewSource.LastEditRequestEntityId;
            if (!editRequestEntityId.IsEmpty && activeEntityId != editRequestEntityId)
            {
                SetActiveCell(editRequestEntityId, viewSource.LastEditRequestFieldId);
                BGEditorUtility.ResetHotControl();
            }
        }


        public void FieldPostProcess(BGEntity entity, BGFieldViewContext context, BGTableView<BGEntity>.Column column)
        {
            if (Disabled) return;
            var currentControlId = LastControl;
            if (currentControlId > 0)
            {
                if (!FieldPostProcessCheckControl(context, GUIUtility.hotControl, currentControlId, true, column))
                    FieldPostProcessCheckControl(context, GUIUtility.keyboardControl, currentControlId, false, column);

                controlAtFieldEnd = currentControlId;
            }

            if (!BGEditorUtility.EventIsRepaint) return;

            if (column is BGFieldColumnI fieldColumnI && fieldColumnI.Field.Id == activeFieldId && entity.Id == activeEntityId)
            {
                //current field
            }
            else if (selection.IsSelected(entity))
                //selected
                GUI.DrawTextureWithTexCoords(context.LastRect, SelectedTexture, new Rect(0, 0, 1, 1));
            else if (entity.Id == activeEntityId)
                //highlight current row
                GUI.DrawTextureWithTexCoords(context.LastRect, CurrentTexture, new Rect(0, 0, 1, 1));
        }

        private void SetActiveCell(BGId entityId, BGId fieldId)
        {
            if (viewSource != null)
            {
                viewSource.LastEditRequestEntityId = entityId;
                viewSource.LastEditRequestFieldId = fieldId;
            }

            activeEntityId = entityId;
            activeFieldId = fieldId;
        }

        private bool RowEndedCheckControl(BGEntity entity, int hotControl, int hotControlEnd)
        {
            if (hotControlEnd <= controlAtRowStart || hotControl <= controlAtRowStart || hotControl >= hotControlEnd) return false;

            SetActiveCell(entity.Id, viewSource.LastEditRequestFieldId);
            return true;
        }

        private bool FieldPostProcessCheckControl(BGFieldViewContext context, int hotControl, int currentControlId, bool isMouse, BGTableView<BGEntity>.Column column)
        {
            if (!(column is BGFieldColumnI columnI)) return false;
            if (hotControl <= controlAtRowStart) return false;
            if (hotControl <= controlAtFieldEnd || hotControl > currentControlId) return false;

            //current field!
            activeFieldId = columnI.Field.Id;
            return true;
        }
    }
}