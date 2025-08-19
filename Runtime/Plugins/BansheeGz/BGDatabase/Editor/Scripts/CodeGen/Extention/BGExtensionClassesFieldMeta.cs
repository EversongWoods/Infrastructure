/*
<copyright file="BGExtensionClassesFieldMeta.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public partial class BGExtensionClassesFieldMeta : BGCodeGenClass.Property
    {
        public BGExtensionClassesFieldMeta(BGField field, string name)
        {
            IsPublic = true;
            IsStatic = true;
            ProperyName = GetFieldPropertyName(name);
            Type = field.GetType().FullName;

            var fieldName = "_ufle12jhs77_" + name;
            PreBuild = b =>
            {
                b.AppendLine("private static $ $;", Type, fieldName);
            };
            Getter = b =>
            {
                field.Id.ToULongKeys(out var key1, out var key2);
                b.AppendLine("$ ?? ($ = BGCodeGenUtils.GetField<$>($, new BGId($UL, $UL), () => $ = null));", 
                    fieldName, fieldName, Type, BGExtensionClassesMeta.MetaPropertyName, key1, key2, fieldName );
                /*
                b.AppendLine("if($ == null)", fieldName);
                using (b.Braces)
                {
                    b.AppendLine("$ = ($) $.GetField(new BGId($UL,$UL));" , fieldName, Type, BGExtensionClassesMeta.MetaPropertyName, key1, key2);
                    b.AppendLine("void __Unloaded(BGObject f)");
                    using (b.Braces)
                    {
                        b.AppendLine("if($ != null) $.OnUnload -= __Unloaded;" , fieldName, fieldName);    
                        b.AppendLine("$ = null;" , fieldName);    
                    }
                    b.AppendLine("$.OnUnload += __Unloaded;" , fieldName);
                }
                b.AppendLine("return $;", fieldName);
            */
            };
        }

        public static string GetFieldPropertyName(string name)
        {
            return "_" + name;
        }
    }
}