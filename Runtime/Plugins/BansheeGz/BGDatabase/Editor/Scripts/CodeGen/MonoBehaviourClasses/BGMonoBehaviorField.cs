/*
<copyright file="BGMonoBehaviorField.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public partial class BGMonoBehaviorField : BGCodeGenClass.Property, ICloneable
    {
        public virtual void Init(BGMonoBehaviorClassesGenerator generator, BGField field, bool assignMethods)
        {
            Comment = field.Comment;
            var valueType = BGCodeGeneratorA.GetValueType(field.ValueType);

            IsPublic = true;
            ProperyName = generator.GetFieldName(field);
            if (string.Equals(ProperyName, "name")) IsNew = true;
            Type = valueType;

            if (assignMethods)
            {
                //try optimizations
                TryOptimization(generator, field);

                //default
                var fieldProperty = GetMetaFieldPropertyName(generator, field);
                if (Setter == null && !generator.IsReadonly(field)) Setter = b => b.AppendLine("$[Entity.Index] = value;", fieldProperty);
                if (Getter == null) Getter = b => b.AppendLine("return $[Entity.Index];", fieldProperty);
            }
        }
        protected string GetMetaFieldPropertyName(BGMonoBehaviorClassesGenerator generator, BGField field) => BGExtensionClassesFieldProperty.GetFieldPropertyName(generator.GetFieldName(field));

        public virtual object Clone() => new BGMonoBehaviorField();

        protected void TryOptimization(BGMonoBehaviorClassesGenerator generator, BGField field)
        {
            if (!generator.TryGetCodeGenOptimization(field, out var _)) return;
            
            if (!generator.IsReadonly(field) && !generator.CodeGenAddon.ReadOnly)
                Setter = b => b.AppendLine("(($)Entity).$ = value;", generator.CodeGenAddon.GetMetaTypeWithPackage(field.MetaName), generator.CodeGenAddon.GetFieldName(field.Name));

            Getter = b => b.AppendLine("return (($)Entity).$;", generator.CodeGenAddon.GetMetaTypeWithPackage(field.MetaName), generator.CodeGenAddon.GetFieldName(field.Name));
        }
    }
}