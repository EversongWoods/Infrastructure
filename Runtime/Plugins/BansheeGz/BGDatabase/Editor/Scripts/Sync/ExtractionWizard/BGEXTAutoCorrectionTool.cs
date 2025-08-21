/*
<copyright file="BGEXTAutoCorrectionTool.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Linq;
using System.Text;

namespace Origine.BGDatabase.Editor
{
    public class BGEXTAutoCorrectionTool
    {
        private readonly BGSyncDataStructure structure;
        private readonly BGRepo repo;

        public BGEXTAutoCorrectionTool(BGRepo repo, BGSyncDataStructure structure)
        {
            this.structure = structure;
            this.repo = repo;
        }

        public void Fix()
        {
            foreach (var metaData in structure.metas) Fix(metaData);
        }

        private void Fix(BGSyncDataStructure.BGSyncMetaData metaData)
        {
            if (BGMetaObject.CheckName(metaData.metaName) != null)
                metaData.metaName = GenerateUniqueName(BGMetaObject.CheckName(metaData.sheetName) == null ? metaData.sheetName : GetFixedName(metaData.sheetName), HasMeta);

            if (HasMetaWithDuplicateName(metaData, metaData.metaName)) metaData.metaName = GenerateUniqueName(metaData.metaName, HasMeta);

            foreach (var fieldData in metaData.fields)
            {
                if (BGMetaObject.CheckName(fieldData.fieldName) != null)
                    fieldData.fieldName = BGMetaObject.CheckName(fieldData.headerName) == null
                        ? GenerateUniqueName(fieldData.headerName, s => HasField(metaData, fieldData, s))
                        : GenerateUniqueName(GetFixedName(fieldData.headerName), s => HasField(metaData, fieldData, s));

                if (HasField(metaData, fieldData, fieldData.fieldName)) fieldData.fieldName = GenerateUniqueName(fieldData.fieldName, s => HasField(metaData,fieldData, s));
            }
        }

        private bool HasField(BGSyncDataStructure.BGSyncMetaData metaData, BGSyncDataStructure.BGSyncFieldData field, string fieldName)
        {
            foreach (var fieldData in metaData.fields)
            {
                if (field == fieldData) continue;
                if (fieldData.fieldName == fieldName) return true;
            }

            return false;
        }

        private string GetFixedName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "T";
            name = name.Trim();
            if (name.Length == 0) return "T";

            var firstChar = name[0];
            var baseNameBuilder = new StringBuilder(char.IsLetter(firstChar) ? "" + firstChar : "a");
            for (var i = 1; i < name.Length && baseNameBuilder.Length < 32; i++)
            {
                var aChar = name[i];
                if (char.IsLetterOrDigit(aChar) || aChar == '_') baseNameBuilder.Append(aChar);
            }

            return baseNameBuilder.Length == 0 ? "T" : baseNameBuilder.ToString();
        }

        private string GenerateUniqueName(string name, Func<string, bool> find)
        {
            if (!find(name)) return name;
            var baseName = name;
            var baseOffset = 0;
            if (baseName.Length >= 31)
            {
                baseOffset = 1;
                baseName = baseName.Substring(0, 30);
            }

            var index = 0;
            while (true)
            {
                var newName = baseName + index;
                if (newName.Length > 31)
                {
                    baseOffset++;
                    baseName = baseName.Substring(0, 31 - baseOffset);
                    index = 0;
                    newName = baseName + index;
                }

                if (!find(newName)) return newName;
                index++;
            }
        }

        private bool HasMeta(string metaName) => FindMeta(metaData => metaData.metaName == metaName) != null;

        private bool HasMetaWithDuplicateName(BGSyncDataStructure.BGSyncMetaData metaData, string metaName) => FindMeta(m => m != metaData && m.metaName == metaName) != null;
        private BGSyncDataStructure.BGSyncMetaData FindMeta(Predicate<BGSyncDataStructure.BGSyncMetaData> filter) => structure.metas.FirstOrDefault(m => filter(m));
    }
}