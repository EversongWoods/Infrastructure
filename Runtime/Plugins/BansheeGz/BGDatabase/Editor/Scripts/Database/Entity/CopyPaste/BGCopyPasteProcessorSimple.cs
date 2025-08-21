using System;
using System.Collections.Generic;
using System.Linq;

namespace Origine.BGDatabase.Editor
{
    public class BGCopyPasteProcessorSimple : BGCopyPasteProcessorDefault
    {
        private static readonly List<Type> FieldTypes = new List<Type>()
        {
            typeof(BGFieldArrayByte),
            typeof(BGFieldListString),
        };

        private static readonly List<Type> Interfaces = new List<Type>()
        {
            typeof(BGStructI),
            typeof(BGStructNullableI),
            typeof(BGFieldStringAContract),
        };
        /*private static readonly List<Type> BaseTypes = new List<Type>()
        {
        };*/
        private static readonly List<Type> BaseGenericTypes = new List<Type>()
        {
            typeof(BGFieldCachedStructListA<>),
        };

        public override bool IsSupported(BGField field) => IsCompatible(field);

        public override void Paste(BGField toField, BGEntity entity)
        {
            if (fromField.ValueType != toField.ValueType) ThrowIncompatible(toField);
            if (!IsCompatible(toField)) ThrowIncompatible(toField);
            if (toField.System && !(toField is BGFieldEntityNameContract)) throw new Exception("Can not paste to system field");
            PasteInternal(toField, entity);
        }

        private static bool IsCompatible(BGField field)
        {
            return FieldTypes.Contains(field.GetType())
                   || Interfaces.Any(type => type.IsInstanceOfType(field))
                   // || BaseTypes.Any(type => field.GetType().IsSubclassOf(type))
                   || BaseGenericTypes.Any(type => IsSubclassOfGeneric(type, field.GetType()));
        }
    }
}