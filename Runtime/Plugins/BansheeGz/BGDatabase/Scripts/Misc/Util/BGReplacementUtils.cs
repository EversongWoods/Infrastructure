using System;

namespace Origine.BGDatabase
{
    public static class BGReplacementUtils
    {
        public static bool AreFieldTypesEqual(BGField field1, BGField field2)
        {
            var type1 = GetFieldType(field1);
            var type2 = GetFieldType(field2);
            return type1 == type2;
        }

        public static Type GetFieldType(BGField field) => field is BGFieldReplacementI replacement ? replacement.ReplacementForField : field.GetType();
        public static Type GetMetaType(BGMetaEntity meta) => meta is BGMetaReplacementI replacement ? replacement.ReplacementForMeta : meta.GetType();

        public static bool AreMetaTypesEqual(BGMetaEntity meta, BGMetaEntity meta2)
        {
            var type1 = GetMetaType(meta);
            var type2 = GetMetaType(meta2);
            return type1 == type2;
        }
    }
}