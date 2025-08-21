/*
<copyright file="BGFieldManagerRelationSingle.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGFieldManagerRelationSingle : BGFieldManagerRelationA
    {
        private BGFieldRelationSingleContract lastField;
        private BGFieldUnitySprite spriteField;
        private BGAssetLoaderManagerA spriteLoaderManager;
        private BGField<string> relatedNameField;

        public override string SettingsToString(BGField field)
        {
            var typed = ((BGFieldRelationSingleContract)field);
            return "Related: " + typed.To.Name + " ReverseListOrderIsIgnored: " + typed.IsReversedListOrderIgnored;
        }

        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var relation = (BGFieldRelationSingleContract)field;
            var relatedMeta = relation.To;
            if (lastField != relation)
            {
                lastField = relation;
                spriteField = BGSpriteEditor.GetSpriteField(relatedMeta);
                spriteLoaderManager = spriteField == null ? null : BGAssetLoaderManagerA.GetManager(spriteField.AssetLoader.GetType());

                if (BGEditorUtility.IsMetaHasCustomNameField(relatedMeta))
                    relatedNameField = relatedMeta.GetField(BGSettingsEditor.Model.GetNameFieldId(relatedMeta.Id), false) as BGField<string> ?? relatedMeta.NameField;
                else relatedNameField = relatedMeta.NameField;
            }

            var related = relation[entity.Index];
            if (!BGFieldManagerWithButtonA.GetTextFromTextProvider(ButtonTextProvider, field, entity, out var message))
            {
                message = "None";
                if (related != null)
                {
                    message = relatedNameField == null ? "[Name field not found]" : relatedNameField[related.Index];
                    if (string.IsNullOrEmpty(message)) message = "#" + related.Index;
                    if (BGMetaNested.IsNestedRelation(relation)) message = FetchParentNames(related, message);
                }
            }

            var buttonPressed = false;
            var sprite = BGSpriteEditor.GetSprite(spriteField, related, spriteLoaderManager);
            if (sprite != null && sprite.sprite != null)
            {
                BGEditorUtility.ButtonWithPreview(fieldContext, out _, () =>
                {
                    buttonPressed = GUILayout.Button(message, BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, related != null), fieldContext.Options);
                }, newRect =>
                {
                    BGSpriteEditor.ShowValueWithAspectRatio(
                        newRect, sprite.sprite, true, (int)fieldContext.Height, true, false,
                        sprite.editor.GetFilterMode(sprite.sprite, sprite.parentObject)
                    );
                });
            }
            else
            {
                buttonPressed = GUILayout.Button(message, BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, related != null), fieldContext.Options);
            }

            if (!buttonPressed) return;

            context.SetLastEditRequestEntityId(entity.Id, field.Id);
            BGEditorUtility.ResetKeyboardControl();


            //navigation
            if (BGEntityNavigation.OnNavigationButtonPressed(related,
                context.Mode == BGEntityViewContext.ModeEnum.Table ? BGEntityNavigation.EffectOrigin.TableRelation : BGEntityNavigation.EffectOrigin.Inspector)) return;

            var manager = BGMetaManagerA.GetManager(relatedMeta.GetType());
            var choser = manager.GetEntityChoser(relatedMeta);

            if (related != null) choser.Selected = related;

            var closeRequested = false;
            choser.OnSelect = e =>
            {
                context.SetLastUpdatedFieldId(field.Id);
                relation[entity.Index] = e;
                // entity.Set(relation, e);
                closeRequested = true;
            };

            Open(field, entity);
            var window = BGPopup2.GetPopup($"Select related entity for [{entity.FullName}]",  popup =>
            {
                choser.Gui();

                if (closeRequested) popup.Close();
            }, null, w => BGEditorUtility.SaveWindowPosition(w, BGEditorPrefs.WindowPositionRelationSingleKey));
            BGEditorUtility.ShowWindowWithPosition(window, BGEditorPrefs.WindowPositionRelationSingleKey, BGSettingsEditor.Model.SRWidthProp, BGSettingsEditor.Model.SRHeightProp);
        }

        private string FetchParentNames(BGEntity entity, string message)
        {
            message = message ?? "";
            var meta = entity.Meta;
            while (meta is BGMetaNestedContract nested)
            {
                if (entity == null) message = "<-[none]" + message;
                else
                {
                    entity = nested.OwnerRelation[entity.Index];
                    if (entity == null) message = "<-[none]" + message;
                    else message = message + "<-" + BGEditorUtility.GetEntityName(entity);
                }
                meta = nested.Owner;
            }
            return message;
        }

        public override BGField NewField(BGMetaEntity meta, string name, BGMetaEntity related) => new BGFieldRelationSingle(meta, name, related);

    }
}