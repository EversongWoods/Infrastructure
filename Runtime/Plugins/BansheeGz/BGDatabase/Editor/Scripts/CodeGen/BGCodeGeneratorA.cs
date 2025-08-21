/*
<copyright file="BGCodeGeneratorA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGCodeGeneratorA : BGCodeGeneratorI
    {
        private bool postProcessorLoadTried;
        private CustomGeneratorPostProcess postProcessor;

        public abstract string Name { get; }

        public void Generate(BGCodeGeneratorIContext context)
        {
            if (context == null) throw new Exception("Can not generate: context is null");

            CheckInputErrors(context.paths != null, true);

            GenerateInternal(context);
        }

        public abstract string GetMetaClass(string metaName);
        public abstract string GetMetaClass(BGMetaEntity meta);

        public abstract string GetFieldName(BGField field);

        public abstract string GetPackage();

        public string GetMetaClassWithPackage(BGMetaEntity meta)
        {
            var package = GetPackage();
            return (string.IsNullOrEmpty(package) ? "" : package + ".") + GetMetaClass(meta);
        }

        public abstract void CheckInputErrors(bool batch, bool checkCrossErrors);
        protected abstract void GenerateInternal(BGCodeGeneratorIContext context);

        public static string GetValueType(Type valueType)
        {
            string type;
            if (valueType.IsGenericType)
            {
                type = valueType.GetGenericTypeDefinition().FullName;
                var iBacktick = type.IndexOf('`');
                if (iBacktick > 0) type = type.Remove(iBacktick);

                type += "<";
                var args = valueType.GetGenericArguments();
                for (var i = 0; i < args.Length; i++)
                {
                    var arg = args[i];
                    if (i != 0) type += ',';
                    type += arg.FullName;
                }

                type += ">";
            }
            else type = GetTypeName(valueType);

            return type;
        }

        protected void CheckPrefix(string target, string prefix)
        {
            if (string.IsNullOrEmpty(prefix)) return;
            BGEditorUtility.Throw(!char.IsLetter(prefix[0]) && prefix[0] != '_', target + " Prefix should start with a letter or underscore");
            BGEditorUtility.Throw(prefix.IndexOf(' ') != -1, target + " Prefix should not contain space");
        }

        protected void CheckSuffix(string target, string suffix)
        {
            if (string.IsNullOrEmpty(suffix)) return;
            // BGEditorUtility.Throw(!char.IsLetter(suffix[0]), target + " Prefix should start with a letter");
            BGEditorUtility.Throw(suffix.IndexOf(' ') != -1, target + " Suffix should not contain space");
        }

        protected void PostProcess(Action<CustomGeneratorPostProcess> processor)
        {
            if (!postProcessorLoadTried)
            {
                postProcessorLoadTried = true;
                var postProcessorType = BGUtil.GetType(BGLocalizationEditorUglyHacks.PostProcessorClass);
                if (postProcessorType != null) postProcessor = Activator.CreateInstance(postProcessorType) as CustomGeneratorPostProcess;
            }

            if (postProcessor == null) return;
            processor(postProcessor);
        }

        public static string GetListClass(string typeName)
        {
            return "List<" + typeName + ">";
        }

        public interface CustomGeneratorPostProcess
        {
            void PostExtensionClass(BGMetaEntity meta, BGCodeGenClass codeGenClass);
            void PostMonoClass(BGMetaEntity meta, BGCodeGenClass codeGenClass);
        }

        public static string GetTypeName(Type type) => type.FullName.Replace('+', '.');
        public static string AsString(string value) => $"\"{value}\"";
    }
}