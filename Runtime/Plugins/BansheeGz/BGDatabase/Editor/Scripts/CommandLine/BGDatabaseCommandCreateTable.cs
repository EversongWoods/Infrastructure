/*
<copyright file="BGDatabaseCommandCreateTable.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    /// <summary>
    /// create table command. If table/field is already present it will be omitted 
    /// </summary>
    public class BGDatabaseCommandCreateTable : BGDatabaseCommandA
    {
        private static readonly Dictionary<string, Func<BGMetaEntity, FieldProto, BGField>> Type2Factory = new Dictionary<string, Func<BGMetaEntity, FieldProto, BGField>>();

        private string metaName;
        private readonly List<FieldProto> fields = new List<FieldProto>();

        public override string[] Identifiers
        {
            get { return new[] { "CREATE", "TABLE" }; }
        }

        public override int Stages => 2;

        static BGDatabaseCommandCreateTable()
        {
            Type2Factory.Add(GetFieldType(typeof(BGFieldBool)), (meta, fieldProto) => new BGFieldBool(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldBounds)), (meta, fieldProto) => new BGFieldBounds(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldColor)), (meta, fieldProto) => new BGFieldColor(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldDouble)), (meta, fieldProto) => new BGFieldDouble(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldFloat)), (meta, fieldProto) => new BGFieldFloat(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldDecimal)), (meta, fieldProto) => new BGFieldDecimal(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldGuid)), (meta, fieldProto) => new BGFieldGuid(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldId)), (meta, fieldProto) => new BGFieldId(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldInt)), (meta, fieldProto) => new BGFieldInt(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldLong)), (meta, fieldProto) => new BGFieldLong(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldDateTime)), (meta, fieldProto) => new BGFieldDateTime(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldQuaternion)), (meta, fieldProto) => new BGFieldQuaternion(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldRay)), (meta, fieldProto) => new BGFieldRay(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldRay2d)), (meta, fieldProto) => new BGFieldRay2d(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldRect)), (meta, fieldProto) => new BGFieldRect(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldString)), (meta, fieldProto) => new BGFieldString(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldText)), (meta, fieldProto) => new BGFieldText(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldVector2)), (meta, fieldProto) => new BGFieldVector2(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldVector3)), (meta, fieldProto) => new BGFieldVector3(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldVector4)), (meta, fieldProto) => new BGFieldVector4(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldBoolNullable)), (meta, fieldProto) => new BGFieldBoolNullable(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldColorNullable)), (meta, fieldProto) => new BGFieldColorNullable(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldDoubleNullable)), (meta, fieldProto) => new BGFieldDoubleNullable(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldFloatNullable)), (meta, fieldProto) => new BGFieldFloatNullable(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldGuidNullable)), (meta, fieldProto) => new BGFieldGuidNullable(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldIntNullable)), (meta, fieldProto) => new BGFieldIntNullable(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldKeyCode)), (meta, fieldProto) => new BGFieldKeyCode(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldListBool)), (meta, fieldProto) => new BGFieldListBool(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldListColor)), (meta, fieldProto) => new BGFieldListColor(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldListDouble)), (meta, fieldProto) => new BGFieldListDouble(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldListFloat)), (meta, fieldProto) => new BGFieldListFloat(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldListGuid)), (meta, fieldProto) => new BGFieldListGuid(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldListInt)), (meta, fieldProto) => new BGFieldListInt(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldListLong)), (meta, fieldProto) => new BGFieldListLong(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldListQuaternion)), (meta, fieldProto) => new BGFieldListQuaternion(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldListString)), (meta, fieldProto) => new BGFieldListString(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldListVector2)), (meta, fieldProto) => new BGFieldListVector2(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldListVector3)), (meta, fieldProto) => new BGFieldListVector3(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldListVector4)), (meta, fieldProto) => new BGFieldListVector4(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldLongNullable)), (meta, fieldProto) => new BGFieldLongNullable(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldQuaternionNullable)), (meta, fieldProto) => new BGFieldQuaternionNullable(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldUnityFont)), (meta, fieldProto) => AssetField(fieldProto, new BGFieldUnityFont(meta, fieldProto.Name)));
            Type2Factory.Add(GetFieldType(typeof(BGFieldUnityMaterial)), (meta, fieldProto) => AssetField(fieldProto, new BGFieldUnityMaterial(meta, fieldProto.Name)));
            Type2Factory.Add(GetFieldType(typeof(BGFieldUnityObject)), (meta, fieldProto) => AssetField(fieldProto, new BGFieldUnityObject(meta, fieldProto.Name)));
            Type2Factory.Add(GetFieldType(typeof(BGFieldUnityPrefab)), (meta, fieldProto) => AssetField(fieldProto, new BGFieldUnityPrefab(meta, fieldProto.Name)));
            Type2Factory.Add(GetFieldType(typeof(BGFieldUnitySprite)), (meta, fieldProto) => AssetField(fieldProto, new BGFieldUnitySprite(meta, fieldProto.Name)));
            Type2Factory.Add(GetFieldType(typeof(BGFieldUnityTexture)), (meta, fieldProto) => AssetField(fieldProto, new BGFieldUnityTexture(meta, fieldProto.Name)));
            Type2Factory.Add(GetFieldType(typeof(BGFieldUnityTexture2d)), (meta, fieldProto) => AssetField(fieldProto, new BGFieldUnityTexture2d(meta, fieldProto.Name)));
            Type2Factory.Add(GetFieldType(typeof(BGFieldUnityAudioClip)), (meta, fieldProto) => AssetField(fieldProto, new BGFieldUnityAudioClip(meta, fieldProto.Name)));
            Type2Factory.Add(GetFieldType(typeof(BGFieldUnitySpriteMultiple)), (meta, fieldProto) => AssetField(fieldProto, new BGFieldUnitySpriteMultiple(meta, fieldProto.Name)));
            Type2Factory.Add(GetFieldType(typeof(BGFieldReferenceToUnityObject)), (meta, fieldProto) => new BGFieldReferenceToUnityObject(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldReferenceListMV)), (meta, fieldProto) => new BGFieldReferenceListMV(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldReferenceToEntityGo)), (meta, fieldProto) => new BGFieldReferenceToEntityGo(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldReferenceToEntityGoList)), (meta, fieldProto) => new BGFieldReferenceToEntityGoList(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldReferenceToUnityObjectList)), (meta, fieldProto) => new BGFieldReferenceToUnityObjectList(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldVector2Nullable)), (meta, fieldProto) => new BGFieldVector2Nullable(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldVector3Nullable)), (meta, fieldProto) => new BGFieldVector3Nullable(meta, fieldProto.Name));
            Type2Factory.Add(GetFieldType(typeof(BGFieldVector4Nullable)), (meta, fieldProto) => new BGFieldVector4Nullable(meta, fieldProto.Name));

            Type2Factory.Add(GetFieldType(typeof(BGFieldRelationSingle)), (meta, fieldProto) => new BGFieldRelationSingle(meta, fieldProto.Name, GetRelated(fieldProto, meta)));
            Type2Factory.Add(GetFieldType(typeof(BGFieldRelationMultiple)), (meta, fieldProto) => new BGFieldRelationMultiple(meta, fieldProto.Name, GetRelated(fieldProto, meta)));
            Type2Factory.Add(GetFieldType(typeof(BGFieldNested)), (meta, fieldProto) => new BGFieldNested(meta, fieldProto.Name));

            Type2Factory.Add(GetFieldType(typeof(BGFieldEnum)), (meta, fieldProto) => new BGFieldEnum(meta, fieldProto.Name, GetEnumType(fieldProto, meta)));
            Type2Factory.Add(GetFieldType(typeof(BGFieldEnumByte)), (meta, fieldProto) => new BGFieldEnumByte(meta, fieldProto.Name, GetEnumType(fieldProto, meta)));
            Type2Factory.Add(GetFieldType(typeof(BGFieldEnumShort)), (meta, fieldProto) => new BGFieldEnumShort(meta, fieldProto.Name, GetEnumType(fieldProto, meta)));
            Type2Factory.Add(GetFieldType(typeof(BGFieldEnumList)), (meta, fieldProto) => new BGFieldEnumList(meta, fieldProto.Name, GetEnumType(fieldProto, meta)));
        }

        private static BGField AssetField<T>(FieldProto fieldProto, BGFieldUnityAssetA<T> field) where T : UnityEngine.Object
        {
            SetUpLoader(field, fieldProto);
            return field;
        }

        private static BGField AssetField<T>(FieldProto fieldProto, BGFieldUnityAssetArrayA<T> field) where T : UnityEngine.Object
        {
            SetUpLoader(field, fieldProto);
            return field;
        }

        private static void SetUpLoader(BGAssetLoaderA.WithLoaderI field, FieldProto fieldProto)
        {
            var parameters = fieldProto.Parameters;
            if (parameters.Length <= 2) return;

            string loader = null, bundle = null;
            for (var i = 2; i < parameters.Length; i++)
            {
                var parameter = parameters[i];
                if (string.IsNullOrEmpty(parameter)) continue;
                var tokens = parameter.Split('=');
                if (tokens.Length != 2) throw new BGException("Invalid token $ at line($). Should be in name=value format", parameter, fieldProto.Line);
                var paramName = tokens[0];
                var paramValue = tokens[1];
                switch (paramName.ToLower())
                {
                    case "loader":
                    {
                        loader = paramValue;
                        break;
                    }
                    case "bundle":
                    {
                        bundle = paramValue;
                        break;
                    }
                    default:
                    {
                        throw new BGException("Invalid token $ at line($). Unrecognizable parameter name: $", parameter, fieldProto.Line, paramName);
                    }
                }
            }

            if (loader == null) throw new BGException("Required 'loader' parameter is missing at line($)", fieldProto.Line);

            var loaders = BGAssetLoaderA.LoaderTypes;
            Type loaderType = null;
            foreach (var l in loaders)
            {
                if (!string.Equals(l.FullName, loader)) continue;
                loaderType = l;
                break;
            }

            if (loaderType == null) throw new BGException("Can not find class for loader at line($), class=", fieldProto.Line, loader);
            var newLoader = Activator.CreateInstance(loaderType) as BGAssetLoaderA;
            switch (newLoader)
            {
                case null:
                    throw new BGException("Can not create a loader at line($), loader class=", fieldProto.Line, loader);
                case BGAssetLoaderAssetBundle _ when bundle == null:
                    throw new BGException("Required parameter bundle is missing at line($)", fieldProto.Line);
                case BGAssetLoaderAssetBundle assetBundle:
                    assetBundle.AssetBundle = bundle;
                    break;
            }

            field.AssetLoader = newLoader;
        }

        private static Type GetEnumType(FieldProto fieldProto, BGMetaEntity meta)
        {
            var relatedName = GetParameter("enumType", fieldProto.Parameters);
            if (string.IsNullOrEmpty(relatedName))
                throw new BGException("Missing required 'enumType' parameter for enum field (line $): table='$', field='$'. " +
                                      "Correct format: [fieldName] enum enumType=[Full Enum Type name]", fieldProto.Line, meta.Name, fieldProto.Name);

            var enumType = BGUtil.GetType(relatedName);
            return enumType;
        }

        private static BGMetaEntity GetRelated(FieldProto fieldProto, BGMetaEntity meta)
        {
            var relatedName = GetParameter("related", fieldProto.Parameters);
            if (string.IsNullOrEmpty(relatedName))
                throw new BGException("Missing required 'related' parameter for relationSingle field (line $): table='$', field='$'. " +
                                      "Correct format: [fieldName] relationSingle related=[RelatedTableName]", fieldProto.Line, meta.Name, fieldProto.Name);

            var relatedMeta = meta.Repo.GetMeta(relatedName);
            if (relatedMeta == null) throw new BGException("Can not find related table for relationSingle field, line($), missing table: $", fieldProto.Line, relatedName);
            return relatedMeta;
        }

        private static string GetParameter(string name, string[] parameters)
        {
            if (parameters == null) return null;
            foreach (var parameter in parameters)
            {
                if (string.IsNullOrEmpty(parameter)) continue;
                var tokens = parameter.Split('=');
                if (tokens.Length != 2) continue;
                if (string.Equals(name, tokens[0])) return tokens[1];
            }

            return null;
        }

        public static string GetFieldType(Type type)
        {
            return (type.GetCustomAttributes(typeof(BGField.FieldDescriptor), false)[0] as BGField.FieldDescriptor).Name;
        }

        public override void Init(BGRepo repo, int line, string[] tokens)
        {
            base.Init(repo, line, tokens);

            if (tokens.Length < 3) throw new BGException("Invalid format for '$' command, line($) : table name is missing", Name, line);
            metaName = tokens[2];
            var error = BGMetaObject.CheckName(metaName);
            if (error != null) throw new BGException("Invalid table name for '$' command, line($) : $", Name, line, error);
        }

        public override void AddParameters(int line, string command)
        {
            var tokens = command.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length < 2) throw new BGException("Invalid parameters for '$' command, line($) : expected [FieldName] and [FieldType]", Name, line);
            var fieldName = tokens[0];
            var fieldType = tokens[1];
            if (!Type2Factory.ContainsKey(fieldType)) throw new BGException("Unknown field type for '$' command, line($) : $", Name, line, fieldType);

            if (tokens.Length == 2) fields.Add(new FieldProto(line, fieldName, fieldType));
            else
            {
                var parametersSize = tokens.Length - 2;
                var parameters = new string[parametersSize];
                Array.Copy(tokens, 2, parameters, 0, parametersSize);
                fields.Add(new FieldProto(line, fieldName, fieldType, parameters));
            }
        }

        public override void Execute()
        {
            if (!repo.HasMeta(metaName)) new BGMetaRow(repo, metaName);

            var meta = repo[metaName];
            foreach (var fieldProto in fields) CreateField(fieldProto, meta);
        }

        public static void CreateField(FieldProto fieldProto, BGMetaEntity meta)
        {
            var field = meta.GetField(fieldProto.Name, false);
            if (field != null) return;

            var factory = BGUtil.Get(Type2Factory, fieldProto.Type);
            if (factory == null) throw new BGException("Unknown field type at line($) : $", fieldProto.Line, fieldProto.Type);
            factory(meta, fieldProto);
        }

        public override BGDatabaseCommandI Create()
        {
            return new BGDatabaseCommandCreateTable();
        }

        public class FieldProto
        {
            public readonly int Line;
            public readonly string Name;
            public readonly string Type;
            public readonly string[] Parameters;

            public FieldProto(int line, string name, string type)
            {
                Line = line;
                Name = name;
                Type = type;
            }

            public FieldProto(int line, string name, string type, string[] parameters) : this(line, name, type)
            {
                Parameters = parameters;
            }
        }
    }
}