/*
<copyright file="BGColumnDelta.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGColumnDelta : BGColumnField
    {
        private readonly BGField savedField;
        private readonly Func<bool> deltaFilterOnWithRemoveState;
        private readonly Func<bool> deltaCurrentEntityIsAdded;
        private readonly Func<BGEntity> deltaCurrentEntity;

        public BGColumnDelta(BGEntityViewContext Context, BGField field, BGFieldManagerA editor, BGEntitySelection selection, BGDataProtectionUI dataProtection,
            BGTableShortCutsController shortCutsController, BGKeyboardNavigationHolder keyboardNavigationHolder,
            Func<bool> deltaFilterOnWithRemoveState, Func<bool> deltaCurrentEntityIsAdded,
            BGField savedField, Func<BGEntity> deltaCurrentEntity) : base(Context, field, editor, selection, dataProtection, shortCutsController, keyboardNavigationHolder)
        {
            this.savedField = savedField;
            this.deltaFilterOnWithRemoveState = deltaFilterOnWithRemoveState;
            this.deltaCurrentEntityIsAdded = deltaCurrentEntityIsAdded;
            this.deltaCurrentEntity = deltaCurrentEntity;
        }

        public override void OnGui(BGEntity o, BGFieldViewContext context)
        {
            using (BGUsingEditor.DisableGUI(
                    field.System && !(field is BGFieldEntityName)
                    || protectionUi.On && protectionUi.RepoProtection.IsEditDisabled(field.MetaId, field.Id, o.Id)
                )
            )
            {
                if (deltaFilterOnWithRemoveState())
                {
                    //removed filter on
                    if (savedField == null) GUILayout.Label("[Can not read value]", BGStyle.Cell, context.Options);
                    else editor.Edit(entityContext, savedField, o, context);
                }
                else
                {
                    if (!deltaCurrentEntityIsAdded())
                    {
                        var savedEntityIndex = -1;
                        var currentEntity = deltaCurrentEntity();
                        if (BGDeltaManager.IsChanged(field, currentEntity, savedField, ref savedEntityIndex))
                        {
                            //edit 
                            var width = context.Width;
                            context.Set(width - 22, context.Height);
                            editor.Edit(entityContext, field, o, context);
                            context.Set(width, context.Height);

                            //highlight
                            if (BGEditorUtility.EventIsRepaint)
                            {
                                var rect = GUILayoutUtility.GetLastRect();
                                GUI.DrawTextureWithTexCoords(rect, BGDeltaManager.TextureChanged, new Rect(0, 0, 1, 1));
                            }

                            //revert
                            var currentValue = field.ToString(currentEntity.Index);
                            var oldValue = savedField.ToString(savedEntityIndex);
                            if (GUILayout.Button(new GUIContent("", currentValue + "->" + oldValue),
                                BGStyle.ButtonRevert, GUILayout.Width(BGEditorUtility.MinRowHeight), GUILayout.Height(BGEditorUtility.MinRowHeight)))
                            {
                                field.CopyValue(savedField, currentEntity.Id, savedEntityIndex, currentEntity.Id);
                                field.FireValueChanged(currentEntity);
                            }
                        }
                        else editor.Edit(entityContext, field, o, context);
                    }
                    else
                    {
                        //added
                        editor.Edit(entityContext, field, o, context);
                        if (BGEditorUtility.EventIsRepaint)
                        {
                            var rect = GUILayoutUtility.GetLastRect();
                            GUI.DrawTextureWithTexCoords(rect, BGDeltaManager.TextureAdded, new Rect(0, 0, 1, 1));
                        }
                    }
                }
            }
        }
    }
}