/*
<copyright file="BGFieldManagerWithButtonA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGFieldManagerWithButtonA : BGFieldManagerA, BGFieldManagerA.PopupEditorI, BGFieldManagerWithButtonI
    {
        public BGButtonTextProviderI ButtonTextProvider { private get; set; }
        protected abstract Vector2 PopupSize { get; }
        protected BGEntityViewContext entityContext;
        protected EditorWindow popup;

        protected virtual string WindowKey => BGEditorPrefs.WindowPositionSimpleKey;

        public override bool CanReceiveKeyboardFocus => false;

        //================ Popup
        public event Action<object, BGField, BGEntity> OnOpen;

        public virtual void Open(BGField field, BGEntity entity) => OnOpen?.Invoke(this, field, entity);

        //================ Edit
        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            entityContext = context;
            if (!Button(field, entity, fieldContext)) return;

            //button was clicked
            BGEditorUtility.ResetKeyboardControl();
            context.SetLastEditRequestEntityId(entity.Id, field.Id);
            Open(field, entity);
            Popup(field, entity);
        }

        protected virtual void Popup(BGField field, BGEntity entity)
        {
            var size = PopupSize;
            var key = WindowKey;
            popup = BGPopup.GetPopup("Edit value", w => PopupGui(entity, field), null,
                w =>
                {
                    BGEditorUtility.SaveWindowPosition(w, key);
                    OnClose(w);
                });
            BGEditorUtility.ShowWindowWithPosition(popup, key, size.x, size.y);
        }


        protected virtual void OnClose(EditorWindow popup) => this.popup = null;

        protected virtual bool Button(BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            if (!GetTextFromTextProvider(ButtonTextProvider, field, entity, out var text)) text = GetButtonText(field, entity, fieldContext);
            var style = GetMyButtonStyle(fieldContext.Last, HasValue(field, entity));
            if (text != null)
            {
                if (!GUILayout.Button(text, style, fieldContext.Options)) return false;
            }
            else
            {
                if (!GUILayout.Button(GetButtonTexture(field, entity, fieldContext), style, fieldContext.Options)) return false;
            }

            return true;
        }

        protected virtual bool HasValue(BGField field, BGEntity entity) => true;

        protected virtual string GetButtonText(BGField field, BGEntity entity, BGFieldViewContext fieldContext) => null;

        protected virtual Texture2D GetButtonTexture(BGField field, BGEntity entity, BGFieldViewContext fieldContext) => null;

        protected abstract void PopupGui(BGEntity entity, BGField field);

        protected virtual GUIStyle GetMyButtonStyle(bool last, bool hasValue) => GetButtonStyle(last, hasValue);

        public static GUIStyle GetButtonStyle(bool last, bool hasValue)
        {
            return !hasValue
                ? last ? BGStyle.CellButtonNoValue : BGStyle.CellButtonNoValueLB
                : last ? BGStyle.CellButton : BGStyle.CellButtonLB;
        }

        public static bool GetTextFromTextProvider(BGButtonTextProviderI textProvider, BGField field, BGEntity entity, out string text)
        {
            text = null;
            if (textProvider == null) return false;
            try
            {
                using(var req = BGButtonTextRequest.Get(entity, field))
                {
                    var result = textProvider.GetButtonText(req);
                    text = result.Text;
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                return false;
            }

            return true;
        }
    }

    public interface BGFieldManagerWithButtonI
    {
        BGButtonTextProviderI ButtonTextProvider { set; }
    }
}