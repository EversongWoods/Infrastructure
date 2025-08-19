/*
<copyright file="BGFieldManagerManyRelationsSingle.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/


using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerManyRelationsSingle : BGFieldManagerManyRelationsA
    {
        // private BGFieldManyTablesRelationSingle lastField;
        // private BGFieldUnitySprite spriteField;
        // private BGAssetLoaderManagerA spriteLoaderManager;
        // private BGField<string> relatedNameField;

        public override string SettingsToString(BGField field)
        {
            var manyTablesRelationSingle = (BGFieldManyRelationsSingle)field;
            var metas = manyTablesRelationSingle.RelatedMetas;
            var relatedNames = "";
            for (var i = 0; i < metas.Count; i++)
            {
                var meta = metas[i];
                if (i != 0) relatedNames += ", ";
                relatedNames += meta.Name;
            }

            return "Related: " + relatedNames;
        }

        public override void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext)
        {
            var relation = (BGFieldManyRelationsSingle)field;

            BGSpriteEditor.BGSpriteWithAttributes sprite = null;
            var message = "None";
            var related = relation[entity.Index];
            if (related != null)
            {
                var relatedMeta = related.Meta;
                var spriteField = BGSpriteEditor.GetSpriteField(relatedMeta);
                var spriteLoaderManager = spriteField == null ? null : BGAssetLoaderManagerA.GetManager(spriteField.AssetLoader.GetType());

                BGField<string> relatedNameField;
                if (BGEditorUtility.IsMetaHasCustomNameField(relatedMeta))
                    relatedNameField = relatedMeta.GetField(BGSettingsEditor.Model.GetNameFieldId(relatedMeta.Id), false) as BGField<string> ?? relatedMeta.NameField;
                else relatedNameField = relatedMeta.NameField;

                message = relatedMeta.Name + '.' + (relatedNameField == null ? "[Name field not found]" : relatedNameField[related.Index]);
                sprite = BGSpriteEditor.GetSprite(spriteField, related, spriteLoaderManager);
            }

            var buttonPressed = false;
            if (sprite != null && sprite.sprite != null)
            {
                Rect buttonRect;
                BGEditorUtility.ButtonWithPreview(fieldContext, out buttonRect, () =>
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
            else buttonPressed = GUILayout.Button(message, BGFieldManagerWithButtonA.GetButtonStyle(fieldContext.Last, related != null), fieldContext.Options);

            if (!buttonPressed) return;

            context.SetLastEditRequestEntityId(entity.Id, field.Id);
            BGEditorUtility.ResetKeyboardControl();

            //navigation
            if (BGEntityNavigation.OnNavigationButtonPressed(related,
                context.Mode == BGEntityViewContext.ModeEnum.Table ? BGEntityNavigation.EffectOrigin.TableRelation : BGEntityNavigation.EffectOrigin.Inspector)) return;

            
            BGMetaManagerA.SelectEntity(e =>
            {
                relation[entity.Index] = e;
            }, m => relation.RelatedMetas.Contains(m), related?.Meta, related);
        }

        public override BGField NewField(BGMetaEntity meta, string name, BGMetaEntity related) => new BGFieldManyRelationsSingle(meta, name, new List<BGMetaEntity>() { related });
    }
}