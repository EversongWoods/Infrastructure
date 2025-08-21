using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public static class BGExtensionNameConflictDetector
    {
        public static void Detect(BGAddonCodeGen addon)
        {
            addon.Repo.ForEachMeta(meta =>
            {
                var identifier2Owner = new Dictionary<string, string>();
                meta.ForEachField(field =>
                {
                    AddAndCheckIdentifier(identifier2Owner,
                        BGExtensionClassesFieldProperty.GetFieldPropertyName(field.Name),
                        $"The DB field [{field.Name}] static property name");
                    AddAndCheckIdentifier(identifier2Owner,
                        BGExtensionClassesFieldProperty.GetFieldPrivateName(field.Name),
                        $"The DB field [{field.Name}] static field name");
                    AddAndCheckIdentifier(identifier2Owner,
                        addon.GetFieldName(field.Name),
                        $"The DB field [{field.Name}] value property name");
                    if (!string.IsNullOrEmpty(addon.RawPropertiesSuffix) && BGExtensionClassesRawProperties.IsSupported(field))
                    {
                        AddAndCheckIdentifier(identifier2Owner,
                            addon.GetFieldName(field.Name) + addon.RawPropertiesSuffix,
                            $"The DB field [{field.Name}] raw value property name");
                    }

                    if (addon.IsUsingCustomStorage)
                    {
                        AddAndCheckIdentifier(identifier2Owner,
                            addon.GetFieldName(field.Name) + addon.ValueFieldPostfix,
                            $"The DB field [{field.Name}] storage field name");
                    }
                });
                meta.ForEachKey(key =>
                {
                    AddAndCheckIdentifier(identifier2Owner,
                        BGExtensionClassesFieldProperty.GetFieldPropertyName(key.Name),
                        $"The DB key [{key.Name}] static property name");
                    AddAndCheckIdentifier(identifier2Owner,
                        BGExtensionClassesKey.GetKeyPrivateField(key.Name),
                        $"The DB key [{key.Name}] static field name");
                });
                meta.ForEachIndex(index =>
                {
                    AddAndCheckIdentifier(identifier2Owner,
                        BGExtensionClassesFieldProperty.GetFieldPropertyName(index.Name),
                        $"The DB index [{index.Name}] static property name");
                    AddAndCheckIdentifier(identifier2Owner,
                        BGExtensionClassesIndex.GetIndexPrivateField(index.Name),
                        $"The DB index [{index.Name}] static field name");
                });
            });
        }

        private static void AddAndCheckIdentifier(Dictionary<string, string> identifier2Owner, string identifier, string owner)
        {
            if (identifier2Owner.TryGetValue(identifier, out var existingValue))
                throw new Exception($"ERROR! The naming conflict detected: Identifier {identifier} is used by both 1) {existingValue} and 2) {owner}.");
            identifier2Owner.Add(identifier, owner);
        }
    }
}