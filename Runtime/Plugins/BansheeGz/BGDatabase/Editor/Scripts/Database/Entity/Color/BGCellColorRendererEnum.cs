/*
<copyright file="BGCellColorRendererEnum.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGCellColorRendererEnum : BGCellColorRenderer
    {
        private readonly BGColoringModelCell settings;
        private readonly Dictionary<Enum, Tuple<Color, Texture2D>> enum2Texture = new Dictionary<Enum, Tuple<Color, Texture2D>>();
        private readonly BGId metaId;
        private BGField enumField;
        private BGFieldEnumI fieldEnum;

        public BGCellColorRendererEnum(BGColoringModelCell settings, BGMetaEntity meta) : base(settings)
        {
            this.settings = settings;
            this.metaId = meta.Id;

            AssignFields();

            if (fieldEnum != null)
            {
                settings.EnumModelNotNull.ForEachEnumSetting(setting =>
                {
                    var enumValue = (Enum)Enum.ToObject(fieldEnum.EnumType, setting.Constant);
                    enum2Texture[enumValue] = new Tuple<Color, Texture2D>(setting.Color, BGEditorUtility.Texture1X1(setting.Color));
                });
            }
        }
        private void AssignFields()
        {
            var meta = BGRepo.I.GetMeta(metaId);
            if (meta == null) return;
            if (BGId.TryParse(settings.EnumModelNotNull.EnumFieldId, out var fieldId))
            {
                enumField = meta.GetField(fieldId, false);
                fieldEnum = enumField as BGFieldEnumI;
            }
            else
            {
                enumField = null;
                fieldEnum = null;
            }
        }

        public override Texture2D GetTexture(BGEntityCellRendererContext context)
        {
            if (fieldEnum == null || enumField.IsDeleted || enumField.Id.ToString() != settings.EnumModelNotNull.EnumFieldId) AssignFields();

            Enum enumValue = null;
            if (fieldEnum != null) enumValue = (Enum)enumField.GetValue(context.Entity.Index);
            if (enumValue != null)
            {
                var setting = settings.EnumModelNotNull.GetEnumSetting(enumValue);
                if (setting != null)
                {
                    if (enum2Texture.TryGetValue(enumValue, out var tuple))
                    {
                        if (tuple != null && tuple.Item1 == setting.Color && tuple.Item2 != null) return tuple.Item2;
                    }

                    if (tuple != null && tuple.Item2 != null) Object.DestroyImmediate(tuple.Item2);

                    var texture = BGEditorUtility.Texture1X1(setting.Color);
                    enum2Texture[enumValue] = new Tuple<Color, Texture2D>(setting.Color, texture);
                    return texture;
                }
            }

            return null;
        }
    }
}