/*
<copyright file="BGDataProtectionUI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGDataProtectionUI
    {
        public enum DataProtectionPaintEnum
        {
            Enable,
            Disable,
            Clear
        }

        private readonly BGModdingRepoProtection repoProtection;
        private readonly Action reset;
        private readonly Func<bool> isDeltaOn;

        private bool enabled;
        private DataProtectionPaintEnum paintMode;

        private readonly GUIContent enableContent = new GUIContent("", "If it's set to true- it enables data protection paint mode." +
                                                                       "In this mode, data protection rules are assigned instead of changing data values");

        private readonly GUIContent enablePaintContent = new GUIContent("", "Paint 'Edit enabled' rule. Click on rows/cells to add the rule");

        private readonly GUIContent disablePaintContent = new GUIContent("", "Paint 'Edit disabled' rule. Click on rows/cells to add the rule");

        private readonly GUIContent clearPaintContent = new GUIContent("", "Remove rules. Click on rows/cells to remove all rules");

        private bool cellDragStarted;
        private bool rowEditDragStarted;
        private bool rowDeleteDragStarted;
        private static Texture2D enabledTexture;
        private static Texture2D disabledTexture;

        private static Texture2D EnabledTexture => BGEditorUtility.Texture1X1(ref enabledTexture, () => new Color(0, 1, 0, 0.1f));
        private static Texture2D DisabledTexture => BGEditorUtility.Texture1X1(ref disabledTexture, () => new Color(1, 0, 0, 0.1f));

        public BGModdingRepoProtection RepoProtection => repoProtection;

        public bool On => repoProtection != null;

        public bool PaintEnabled => repoProtection != null && !BGDeltaManager.Ok && enabled;

        public DataProtectionPaintEnum PaintMode => paintMode;

        public BGDataProtectionUI(BGMetaEntity meta, BGModdingRepoProtection repoProtection, Func<bool> isDeltaOn, Action reset)
        {
            this.repoProtection = repoProtection;
            this.isDeltaOn = isDeltaOn;
            this.reset = reset;
        }

        public void Gui()
        {
            if (repoProtection == null || BGDeltaManager.Ok) return;

            GUILayout.Space(4);

            if (GUILayout.Button(enableContent, enabled ? BGStyle.ButtonProtectionOn : BGStyle.ButtonProtectionOff, BGEditorUtility.OptionsToolBarButton))
            {
                enabled = !enabled;
                reset();
                BGEditorUtility.ExitGui();
            }

            if (enabled)
            {
                if (GUILayout.Button(enablePaintContent, paintMode == DataProtectionPaintEnum.Enable ? BGStyle.ButtonProtectionAddOn : BGStyle.ButtonProtectionAddOff, BGEditorUtility.OptionsToolBarButton))
                    paintMode = DataProtectionPaintEnum.Enable;

                if (GUILayout.Button(disablePaintContent, paintMode == DataProtectionPaintEnum.Disable ? BGStyle.ButtonProtectionRemoveOn : BGStyle.ButtonProtectionRemoveOff,
                    BGEditorUtility.OptionsToolBarButton)) paintMode = DataProtectionPaintEnum.Disable;

                if (GUILayout.Button(clearPaintContent, paintMode == DataProtectionPaintEnum.Clear ? BGStyle.ButtonProtectionClearOn : BGStyle.ButtonProtectionClearOff,
                    BGEditorUtility.OptionsToolBarButton)) paintMode = DataProtectionPaintEnum.Clear;
            }
        }

        public void ProcessHeader(BGField field, Rect headerRect)
        {
            if (RepoProtection == null) return;
            var fieldEdit = RepoProtection.GetFieldEdit(field.MetaId, field.Id);
            var icon = GetIcon(fieldEdit);
            if (icon != null)
            {
                var rect = new Rect(headerRect) { width = BGEditorUtility.MinRowHeight };
                GUI.DrawTexture(rect, icon.Texture);
            }
        }

        public void ProcessCell(BGField field, BGEntity entity, BGFieldViewContext context)
        {
            if (!PaintEnabled) return;

            if (cellDragStarted && Event.current.type == EventType.MouseUp) cellDragStarted = false;

            if (Event.current.type == EventType.Repaint)
            {
                var cellData = repoProtection.Get(field.MetaId, field.Id, entity.Id);

                var contextLastRect = context.LastRect;
                var texture2D = repoProtection.IsEditDisabled(field.MetaId, field.Id, entity.Id) ? DisabledTexture : EnabledTexture;
                GUI.DrawTextureWithTexCoords(contextLastRect, texture2D, new Rect(0, 0, 1, 1));
                var icon = GetIcon(cellData);
                if (icon != null)
                {
                    var rect = new Rect(contextLastRect) { x = contextLastRect.xMax - BGEditorUtility.MinRowHeight, width = BGEditorUtility.MinRowHeight };
                    GUI.DrawTexture(rect, icon.Texture);
                }
            }

            if (Event.current.type != EventType.MouseDown && !cellDragStarted) return;
            if (!context.LastRect.Contains(Event.current.mousePosition)) return;

            cellDragStarted = true;

            //paint
            switch (PaintMode)
            {
                case DataProtectionPaintEnum.Enable:
                    repoProtection.AddEnabled(field.MetaId, field.Id, entity.Id);
                    break;
                case DataProtectionPaintEnum.Disable:
                    repoProtection.AddDisabled(field.MetaId, field.Id, entity.Id);
                    break;
                case DataProtectionPaintEnum.Clear:
                    repoProtection.Remove(field.MetaId, field.Id, entity.Id);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private BGEditorIcon GetIcon(bool? disabled)
        {
            if (disabled == null) return null;
            return disabled.Value ? BGBinaryResources.BGProtectionRemoveOn : BGBinaryResources.BGProtectionAddOn;
        }

        private BGEditorIcon GetIcon(BGModdingRepoProtection.FieldSettingEnum enabled)
        {
            switch (enabled)
            {
                case BGModdingRepoProtection.FieldSettingEnum.Inherited:
                    return null;
                case BGModdingRepoProtection.FieldSettingEnum.Enabled:
                case BGModdingRepoProtection.FieldSettingEnum.EnabledHigh:
                    return BGBinaryResources.BGProtectionAddOn;
                case BGModdingRepoProtection.FieldSettingEnum.Disabled:
                case BGModdingRepoProtection.FieldSettingEnum.DisabledHigh:
                    return BGBinaryResources.BGProtectionRemoveOn;
                    break;
                default:
                    throw new ArgumentOutOfRangeException("enabled", enabled, null);
            }
        }

        public void ProcessRowDelete(BGEntity entity, BGFieldViewContext context)
        {
            ProcessRowUpdate(entity, context, ref rowDeleteDragStarted, repoProtection.GetRowDelete(entity.MetaId, entity.Id),
                () => repoProtection.AddRowDelete(entity.MetaId, entity.Id, false),
                () => repoProtection.AddRowDelete(entity.MetaId, entity.Id, true),
                () => repoProtection.RemoveRowDelete(entity.MetaId, entity.Id)
            );
        }

        public void ProcessRowEdit(BGEntity entity, BGFieldViewContext context)
        {
            ProcessRowUpdate(entity, context, ref rowEditDragStarted, repoProtection.GetRowEdit(entity.MetaId, entity.Id),
                () => repoProtection.AddRowEdit(entity.MetaId, entity.Id, false),
                () => repoProtection.AddRowEdit(entity.MetaId, entity.Id, true),
                () => repoProtection.RemoveRowEdit(entity.MetaId, entity.Id)
            );
        }

        private void ProcessRowUpdate(BGEntity entity, BGFieldViewContext context, ref bool dragStarted, bool? value,
            Func<bool> enable, Func<bool> disable, Func<bool> clear)
        {
            if (dragStarted && Event.current.type == EventType.MouseUp) dragStarted = false;
            if (value == null) GUILayout.Label("", BGStyle.CellLB, context.Options);
            else GUILayout.Label("", value.Value ? BGStyle.ButtonProtectionRemoveOn : BGStyle.ButtonProtectionAddOn, context.Options);

            if (Event.current.type != EventType.MouseDown && !dragStarted) return;
            if (!context.LastRect.Contains(Event.current.mousePosition)) return;
            dragStarted = true;

            //paint
            switch (PaintMode)
            {
                case DataProtectionPaintEnum.Enable:
                    if (enable()) BGEditorUtility.ExitGui();
                    break;
                case DataProtectionPaintEnum.Disable:
                    if (disable()) BGEditorUtility.ExitGui();
                    break;
                case DataProtectionPaintEnum.Clear:
                    if (clear()) BGEditorUtility.ExitGui();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public bool IsAddDisabled(BGId metaId)
        {
            if (RepoProtection == null) return false;
            return RepoProtection.IsAddDisabled(metaId);
        }

        public bool IsDeleteDisabled(BGId metaId, BGId entityId)
        {
            if (RepoProtection == null) return false;
            return RepoProtection.IsDeleteDisabled(metaId, entityId);
        }
    }
}