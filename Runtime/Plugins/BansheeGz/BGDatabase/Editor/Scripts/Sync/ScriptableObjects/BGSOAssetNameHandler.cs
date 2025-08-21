using System;
using System.IO;
using System.Text;
using UnityEditor;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGSOAssetNameHandler
    {
        public static BGSOAssetNameHandler GetNameHandler(BGDsSO dataSource, BGMetaEntity meta)
        {
            var settings = dataSource.Settings.GetMetaSettings(meta.Id);
            if (settings == null) return new NameFieldProvider();
            switch (settings.NameStrategy)
            {
                case BGDsSOSettings.NameStrategy.NameField: return new NameFieldProvider();
                case BGDsSOSettings.NameStrategy.CustomField: return new CustomFieldProvider(meta, settings.NameFieldId);
                case BGDsSOSettings.NameStrategy.CustomProvider: return new CustomProvider(meta, settings.NameProvider);
                default: throw new ArgumentOutOfRangeException(nameof(settings.NameStrategy));
            }
        }

        public string GetName(string relativeFolder, BGEntity entity, bool makeUnique, int maxLength)
        {
            var baseName = GetBaseName(entity);
            if (string.IsNullOrWhiteSpace(baseName)) baseName = "null";
            else if (baseName.Length > maxLength) baseName = baseName.Substring(0, maxLength);

            var assetName = baseName;
            if (makeUnique)
            {
                var counter = 0;
                const int limit = 10000;
                string relativePath;
                do
                {
                    if (counter != 0) assetName = baseName + counter;
                    counter++;
                    relativePath = Path.ChangeExtension(Path.Combine(relativeFolder, assetName), "asset");
                } while (BGExportSO.AssetExists(relativePath) && counter < limit);

                if (counter >= limit) throw new Exception($"Can not allocate free asset name with counter > {limit}");
            }

            return assetName;
        }

        protected abstract string GetBaseName(BGEntity entity);

        private class NameFieldProvider : BGSOAssetNameHandler
        {
            protected override string GetBaseName(BGEntity entity)
            {
                var entityName = BGEditorUtility.GetEntityName(entity);
                var result = new StringBuilder();
                for (var i = 0; i < entityName.Length; i++)
                {
                    var aChar = entityName[i];
                    if (char.IsLetter(aChar) || char.IsDigit(aChar) || aChar == '_') result.Append(aChar);
                }

                string baseName;
                if (result.Length == 0) baseName = entity.Meta.Name + entity.Index;
                else baseName = result.ToString();
                return baseName;
            }
        }

        private class CustomFieldProvider : BGSOAssetNameHandler
        {
            private readonly BGField field;
            private readonly BGField<string> stringField;

            public CustomFieldProvider(BGMetaEntity meta, string fieldId)
            {
                if (!BGId.TryParse(fieldId, out var id)) throw new Exception($"Can not create an asset name provider for {meta.Name} meta, because the field is not set");
                field = meta.GetField(id, false);
                if (field == null) throw new Exception($"Can not create an asset name provider for {meta.Name} meta, because the field with id={id.ToString()} is not found");
                stringField = field as BGField<string>;
            }

            protected override string GetBaseName(BGEntity entity) => stringField != null ? stringField[entity.Index] : field.ToString(entity.Index);
        }

        private class CustomProvider : BGSOAssetNameHandler
        {
            private BGSOAssetNameProvider provider;

            public CustomProvider(BGMetaEntity meta, string typeName)
            {
                if (string.IsNullOrEmpty(typeName)) throw new Exception($"Can not create asset name provider for {meta.Name} meta, because C# implementation type is not set");
                var type = BGUtil.GetType(typeName);
                if (type == null) throw new Exception($"Can not create asset name provider for {meta.Name} meta, because C# type {typeName} can not be found");
                if (!typeof(BGSOAssetNameProvider).IsAssignableFrom(type))
                    throw new Exception(
                        $"Can not create asset name provider for {meta.Name} meta, because type {type.FullName} does not implements {typeof(BGSOAssetNameProvider).FullName} interface");

                provider = (BGSOAssetNameProvider)Activator.CreateInstance(type);
            }

            protected override string GetBaseName(BGEntity entity) => provider.GetName(new BGSOAssetGetNameRequest{ Entity = entity });
        }
    }
}