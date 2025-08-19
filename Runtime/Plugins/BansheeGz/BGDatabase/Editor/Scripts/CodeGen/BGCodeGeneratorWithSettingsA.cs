/*
<copyright file="BGCodeGeneratorWithSettingsA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGCodeGeneratorWithSettingsA : BGCodeGeneratorA
    {
        public override string GetMetaClass(BGMetaEntity meta) => GetMetaClass(meta.Name);
        public override string GetMetaClass(string metaName) => Settings.ClassesNamePrefix == null ? metaName : Settings.ClassesNamePrefix + metaName;

        public override string GetFieldName(BGField field) => Settings.FieldsNamePrefix == null ? field.Name : Settings.FieldsNamePrefix + field.Name;

        /*
        public string GetMetaTypeWithPackage(BGMetaEntity meta)
        {
            var package = Settings.Package;
            return (string.IsNullOrEmpty(package) ? "" : package + ".") + GetMetaClass(meta);
        }
        */

        public abstract BGCodeGenModel Settings { get; }

        public override string GetPackage() => Settings.Package;

        public override void CheckInputErrors(bool batch, bool checkCrossErrors)
        {
            CheckPrefix("Field", Settings.FieldsNamePrefix);
            CheckPrefix("Class", Settings.ClassesNamePrefix);
        }
    }
}