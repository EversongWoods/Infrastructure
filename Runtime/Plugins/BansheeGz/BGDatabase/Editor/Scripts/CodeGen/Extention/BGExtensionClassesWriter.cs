using System;
using System.IO;
using System.Linq;
using UnityEditor;

namespace Origine.BGDatabase.Editor
{
    public static class BGExtensionClassesWriter
    {
        public static void Write(BGCodeGeneratorIContext context, BGCodeGenClasses classes, BGAddonCodeGen addon)
        {
            if (addon.SeparateFiles)
            {
                var folder = Path.GetDirectoryName(addon.SourceFile);
                if (string.IsNullOrEmpty(folder)) throw new Exception("Can not extract directory path using file path=" + addon.SourceFile);
                
                addon.Repo.ForEachMeta(meta => ProcessMetaObject(context, classes, addon, meta, folder));
                addon.Repo.ForEachView(view => ProcessMetaObject(context, classes, addon, view, folder));
                
            }
            File.WriteAllText(BGEditorUtility.GetAbsolutePath(addon.SourceFile), classes.ToCSharpContent());
            if (context.paths == null) AssetDatabase.ImportAsset(addon.SourceFile);
            else context.paths.Add(addon.SourceFile);
        }

        private static void ProcessMetaObject(BGCodeGeneratorIContext context, BGCodeGenClasses classes, BGAddonCodeGen addon, BGMetaObject meta, string folder)
        {
            var metaClasses = new BGCodeGenClasses(classes.Package, classes.Imports?.ToArray());
            foreach (var pragmaWarning in classes.PragmaWarnings) metaClasses.AddPragmaWarning(pragmaWarning);
                    
            var count = classes.CountClasses;
            for (var i = count - 1; i >= 0; i--)
            {
                var clazz = classes.GetClass(i);
                if(!(clazz is BGExtensionClassesForMetaObject metaIdProvider) || metaIdProvider.MetaObjectId != meta.Id) continue;
                
                metaClasses.AddClass(clazz);
                classes.RemoveClassAt(i);
            }
            count = classes.CountInterfaces;
            for (var i = count - 1; i >= 0; i--)
            {
                var @interface = classes.GetInterface(i);
                if(!(@interface is BGExtensionClassesForMetaObject metaIdProvider) || metaIdProvider.MetaObjectId != meta.Id) continue;
                
                metaClasses.AddInterface(@interface);
                classes.RemoveInterfaceAt(i);
            }

            if (metaClasses.CountClasses > 0 || metaClasses.CountInterfaces > 0)
            {
                metaClasses.ReverseClasses();
                var sourceFile = Path.ChangeExtension(Path.Combine(folder, addon.GetMetaType(meta.Name)), ".cs"); 
                File.WriteAllText(sourceFile, metaClasses.ToCSharpContent());
                if (context.paths == null) AssetDatabase.ImportAsset(sourceFile);
                else context.paths.Add(sourceFile);
            }
        }
    }
}