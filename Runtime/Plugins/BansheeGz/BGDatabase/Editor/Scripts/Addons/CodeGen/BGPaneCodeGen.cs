/*
<copyright file="BGPaneCodeGen.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneCodeGen : BGAddonPane<BGAddonCodeGen>
    {
        private bool referenceFoldout;
        
        protected override string Description => "Code generation addon generates c# classes out of your metas and fields information. " +
                                                 "All these classes have properties with proper types to access database. " +
                                                 "This addon greatly simplifies access to the database and is highly recommended";

        protected override string HelpUrl => "http://www.Origine.com/BGDatabase/Addons/CodeGeneration/";

        protected override void GuiEnabled(BGAddonCodeGen addon)
        {
            BGEditorUtility.TabPanel("Settings", () =>
            {
                BGPaneSettingsCodeGen.EditCodeGenerator(addon.GeneratorClass, s => addon.GeneratorClass = s, () => addon.GeneratorClass = BGAddonCodeGen.DefaultExtensionClassesGenerator, false);

                BGPaneSettingsCodeGen.EditSourceFile(addon.SourceFile, s => addon.SourceFile = s, false);

                //------------ class details
                BGPaneSettingsCodeGen.EditPackage(addon.Package, s => addon.Package = s, false);
                BGPaneSettingsCodeGen.EditClassNamePrefix(addon.ClassesNamePrefix, s => addon.ClassesNamePrefix = s, false);
                BGPaneSettingsCodeGen.EditFieldNamePrefix(addon.FieldsNamePrefix, s => addon.FieldsNamePrefix = s, false);

                BGEditorUtility.TextField(new GUIContent("Entities prefix",
                        "If this prefix is defined, static properties for each entity will be generated, if meta has entities with unique names " +
                        "(Configuration->[meta]->Parameters->\"Entity name is unique\"). " +
                        "Max number of entities is 10000. " +
                        "Each entity name should be convertable to a valid c# identifier (spaces will be removed, but the rest characters must be letters or digits or underscore)"),
                    addon.EntitiesPrefix, s =>
                    {
                        addon.EntitiesPrefix = s;
                    });
                
                BGEditorUtility.EditorToggle(new GUIContent("Readonly mode",
                        "If readonly is on, all setter methods new entity methods and delete methods will be skipped to ensure database in read-only mode"),
                    addon.ReadOnly, s => addon.ReadOnly = s);

                
                BGEditorUtility.Label("Reference classes (optional)");
                using (BGUsingEditor.LabelWidth(220))
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        GUILayout.Space(22);
                        BGEditorUtility.TextField(new GUIContent("Row reference classes postfix",
                                "If postfix is defined, additional classes will be generated, which can be used to reference table row from your scripts"),
                            addon.ReferenceClassPostfix, s => addon.ReferenceClassPostfix = s);
                    });
                    BGEditorUtility.Horizontal(() =>
                    {
                        GUILayout.Space(22);
                        BGEditorUtility.TextField(new GUIContent("Rows list reference classes postfix",
                                "If postfix is defined, additional classes will be generated, which can be used to reference several table rows from your scripts"),
                            addon.ReferenceListClassPostfix, s => addon.ReferenceListClassPostfix = s);
                    });
                    BGEditorUtility.Horizontal(() =>
                    {
                        GUILayout.Space(22);
                        BGEditorUtility.TextField(new GUIContent("Field reference classes postfix",
                                "If postfix is defined, additional classes will be generated, which can be used to reference table field from your scripts"),
                            addon.FieldReferenceClassPostfix, s => addon.FieldReferenceClassPostfix = s);
                    });
                }


                BGPaneSettingsCodeGen.EditGenerate(addon.GeneratorClass, true, false);
            });

            var buttonPressed = false;
            BGEditorUtility.Horizontal(() =>
            {
                buttonPressed = BGEditorUtility.Button(new GUIContent("Check", "Press to check if all generated classes are in sync with current database structure"), 80);
                BGEditorUtility.Label("Press to check if all generated classes are in sync with current database structure");
            });
            if (!buttonPressed) return;

            try
            {
                BGRepo.I.ForEachMeta(meta =>
                {
                    var typeName = addon.GetMetaTypeWithPackage(meta.Name);
                    var type = BGUtil.GetType(typeName, true);
                    if (type == null) throw new BGException("Can not find type ($)", typeName);

                    meta.ForEachField(field =>
                    {
                        var fieldName = addon.GetFieldName(field.Name);
                        var property = BGPrivate.GetProperty(type, fieldName, false);
                        if (property == null) throw new BGException("Can not find field ($) at type ($). meta = ($)", fieldName, type.FullName, meta.Name);
                    });
                });

                BGEditorUtility.ExitOk("All classes and fields are found. Fields types are not checked though.");
            }
            catch (Exception e)
            {
                if (e is ExitGUIException) throw;
                Debug.LogException(e);
                BGEditorUtility.Exit(e.Message);
            }
        }
    }
}