/*
<copyright file="BGCellColorRendererRelation.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGCellColorRendererRelation : BGCellColorRenderer
    {
        public static readonly BGId NoValueId = new BGId("kp17baL6+0GokC2ofmaMZA");
        private readonly BGColoringModelCell settings;
        private readonly Dictionary<BGId, Tuple<Color, Texture2D>> entity2Texture = new Dictionary<BGId, Tuple<Color, Texture2D>>();
        private readonly BGId metaId;
        private BGFieldRelationSingleContract fieldRelation;

        public BGCellColorRendererRelation(BGColoringModelCell settings, BGMetaEntity meta) : base(settings)
        {
            this.settings = settings;
            this.metaId = meta.Id;

            AssignFields();

            if (fieldRelation != null)
            {
                settings.RelationModelNotNull.ForEachRelationSetting(setting =>
                {
                    if (!BGId.TryParse(setting.Id, out var id)) return;
                    entity2Texture[id] = new Tuple<Color, Texture2D>(setting.Color, BGEditorUtility.Texture1X1(setting.Color));
                });
            }
        }

        private void AssignFields()
        {
            var meta = BGRepo.I.GetMeta(metaId);
            if (meta == null) return;
            if (BGId.TryParse(settings.RelationModelNotNull.RelationFieldId, out var fieldId)) fieldRelation = meta.GetField(fieldId, false) as BGFieldRelationSingleContract;
            else fieldRelation = null;
        }

        public override Texture2D GetTexture(BGEntityCellRendererContext context)
        {
            if (fieldRelation == null || fieldRelation.IsDeleted || fieldRelation.Id.ToString() != settings.RelationModelNotNull.RelationFieldId) AssignFields();

            if (fieldRelation == null) return null;
            
            var relatedEntity = fieldRelation[context.Entity.Index];
            var relatedEntityId = relatedEntity?.Id ?? NoValueId;
                
            var setting = settings.RelationModelNotNull.GetRelationSetting(relatedEntityId);
            if (setting == null) return null;
            
            if (entity2Texture.TryGetValue(relatedEntityId, out var tuple))
            {
                if (tuple != null && tuple.Item1 == setting.Color && tuple.Item2 != null) return tuple.Item2;
            }

            if (tuple != null && tuple.Item2 != null) Object.DestroyImmediate(tuple.Item2);

            var texture = BGEditorUtility.Texture1X1(setting.Color);
            entity2Texture[relatedEntityId] = new Tuple<Color, Texture2D>(setting.Color, texture);
            return texture;
        }
    }
}