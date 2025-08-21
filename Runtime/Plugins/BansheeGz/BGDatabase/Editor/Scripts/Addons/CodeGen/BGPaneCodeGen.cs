/*
<copyright file="BGPaneCodeGen.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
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
        private BGTabbedViewCompact tabbedView;

        protected override string Description => "Code generation addon generates c# classes out of your metas and fields information. " +
                                                 "All these classes have properties with proper types to access database. " +
                                                 "This addon greatly simplifies access to the database and is highly recommended";

        protected override string HelpUrl => "http://www.Origine.com/BGDatabase/Addons/CodeGeneration/";

        protected override void GuiEnabled(BGAddonCodeGen addon)
        {
            tabbedView = tabbedView ?? new BGTabbedViewCompact(new string[] { "Main", "Misc", "Optimization" }, new BGView[]
            {
                new DefaultView(() =>
                {
                    BGEditorUtility.Vertical(BGStyle.TableBack, () =>
                    {
                        BGPaneSettingsCodeGen.EditCodeGenerator(addon.GeneratorClass, s => addon.GeneratorClass = s, () => addon.GeneratorClass = BGAddonCodeGen.DefaultExtensionClassesGenerator,
                            false);

                        //------------ source(s)
                        BGPaneSettingsCodeGen.EditSourceFile(addon.SourceFile, s => addon.SourceFile = s, false);
                        BGEditorUtility.EditorToggle(new GUIContent("Separate C# files",
                                "If this parameter is enabled, generated table/view classes will be placed in separate C# source files. " +
                                "Be cautious: separate files for each meta/view will be created next to the main file, and any existing C# files with the same names will be overwritten. "),
                            addon.SeparateFiles, s => addon.SeparateFiles = s);

                        //------------ class details
                        BGPaneSettingsCodeGen.EditPackage(addon.Package, s => addon.Package = s, false);
                        BGPaneSettingsCodeGen.EditClassNamePrefix(addon.ClassesNamePrefix, s => addon.ClassesNamePrefix = s, false);
                        BGPaneSettingsCodeGen.EditFieldNamePrefix(addon.FieldsNamePrefix, s => addon.FieldsNamePrefix = s, false);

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
                }),
                new DefaultView(() =>
                {
                    BGEditorUtility.TabPanel("Reference classes (optional)", () =>
                    {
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
                    });
                    BGEditorUtility.TextField(new GUIContent("Entities prefix",
                            "If this prefix is defined, static properties for each entity will be generated, if meta has entities with unique names " +
                            "(Configuration->[meta]->Parameters->\"Entity name is unique\"). " +
                            "Max number of entities is 10000. " +
                            "Each entity name should be convertable to a valid c# identifier (spaces will be removed, but the rest characters must be letters or digits or underscore)"),
                        addon.EntitiesPrefix, s => addon.EntitiesPrefix = s);

                    BGEditorUtility.EditorToggle(new GUIContent("Readonly mode",
                            "If readonly is on, all setter methods new entity methods and delete methods will be skipped to ensure database in read-only mode"),
                        addon.ReadOnly, s => addon.ReadOnly = s);

                    BGPaneSettingsCodeGen.EditSourceFile(addon.EditorSourceFileForReadonlyExtensions,
                        s => addon.EditorSourceFileForReadonlyExtensions = s, false, "Editor source file",
                        "If you have readonly fields/tables, you may want to access them from your Editor scripts/tools." +
                        $"If you provide an Editor C# source file, extension methods will be generated for the fields/tables, you marked as readonly. What is generated:{Environment.NewLine}" +
                        $"1) Set[fieldName] - setters for field {Environment.NewLine}" +
                        $"2) NewEntity[metaName] - methods for creating new rows "
                    );

                    BGEditorUtility.EditorToggle(new GUIContent("Print warnings", "Print warnings if CodeGen classes can not be loaded in runtime for some reason"),
                        addon.PrintWarnings, s => addon.PrintWarnings = s);
                }),
                new DefaultView(() =>
                {
                    using (BGUsingEditor.LabelWidth(180))
                    {
                        BGEditorUtility.TabPanel("Main", () =>
                        {
                            BGEditorUtility.EditorToggle(new GUIContent("Generate tables",
                                    "Generate additional table/meta class, which provides minor performance improvements. This parameter is required for other optimization parameters"),
                                addon.GenerateMetas, s => addon.GenerateMetas = s);
                            using (BGUsingEditor.DisableGUI(!addon.GenerateMetas))
                            {
                                BGEditorUtility.EnumPopup(new GUIContent("Storage", "It determines the location where cell values are stored." + Environment.NewLine +
                                                                                    "1) Default - the values are stored inside fields in one-dimensional array (slower)" + Environment.NewLine +
                                                                                    "2) Generated Class Field - the values are stored in C# fields within generated classes (faster)"),
                                    addon.Storage, value => addon.Storage = value);

                                if (addon.Storage != BGAddonCodeGen.StorageEnum.Default)
                                {
                                    BGEditorUtility.Horizontal(() =>
                                    {
                                        BGEditorUtility.TextField(new GUIContent("Value field postfix (*)",
                                                "The postfix for C# fields that store values (for example _Value)"),
                                            addon.ValueFieldPostfix, s => addon.ValueFieldPostfix = s);
                                        if (BGEditorUtility.Button(new GUIContent("Use default", "Use default value = _val"), 100))
                                        {
                                            addon.ValueFieldPostfix = "_val";
                                            BGEditorUtility.ResetHotControl();
                                        }
                                    });
                                    BGEditorUtility.EditorToggle(
                                        new GUIContent("Cache single relation values", "It adds additional C# fields (related entity + bool) for single relation field values. Can boost relational field read performance"),
                                        addon.CacheSingleRelationValues, s => addon.CacheSingleRelationValues = s);
                                    BGEditorUtility.EditorToggle(
                                        new GUIContent("Cache many relation values",
                                            "[Important!] Please, read our documentation for CodeGen addon to fully understand all the implications of using this parameter. " +
                                            "It adds additional C# fields (list of related entities + bool) for many relation field values. " +
                                            "Can boost relational field read performance significantly."),
                                        addon.CacheManyRelationValues, s => addon.CacheManyRelationValues = s);
                                }
                            }
                        });
                        BGEditorUtility.TabPanel("Misc", () =>
                        {
                            BGEditorUtility.EnumPopup(
                                new GUIContent("Initialization strategy",
                                    "How CodeGen runtime is initialized: "
                                    + Environment.NewLine + "1) On demand (slow)- C# fields for database fields and tables are initialized on demand."
                                    + Environment.NewLine + "2) Manual (fast)- code generator generates faster code, but the runtime should be initialized manually by calling BGCodeGenRuntimeInitializer.InitializeCodeGenRuntime method " +
                                    "before accessing database and after loading the game with SaveLoad addon"
                                    + Environment.NewLine + "3) OnDatabaseLoad (fast)- the runtime is initialized automatically after database is loaded. " +
                                    "The runtime is automatically initialized after the database is loaded. This means the database must be loaded before you can access it via generated classes. " +
                                    "You can load the database using the following code: if (!BGRepo.DefaultRepoLoaded) BGRepo.Load(); "
                                ),
                                addon.InitializationStrategy, @enum => addon.InitializationStrategy = @enum);
                            
                            BGEditorUtility.TextField(new GUIContent("Raw properties postfix",
                                    "Raw property setters are high performance setters, bypassing events. " +
                                    "Standard setters trigger events, which incur a performance penalty. Simple fields (such as integers, floats etc.) allow for direct value assignment, bypassing event triggers. " +
                                    "If fields are not utilized in keys or indexes and do not have any event listeners attached (note that data binders with the \"Live\" parameter enabled can attach events to fields) " +
                                    "values can be set directly without the overhead of firing events. Raw property getters offer no advantages over standard getters."),
                                addon.RawPropertiesSuffix, s => addon.RawPropertiesSuffix = s);
                            
                            /*
                            BGEditorUtility.EditorToggle(new GUIContent("Check for deletion (slower)", 
                                    "Adds checks for entity deletion during all read and write operations on field values. " +
                                    "While adding these checks may reduce performance, they provide a convenient method " +
                                    "for detecting when a field value is accessed or modified through a deleted entity during game development. " +
                                    "For production environments, disable this parameter to enhance performance."),
                                addon.GenerateChecksForDeletion, s => addon.GenerateChecksForDeletion = s);
                                */

                        });
                    }
                })
            }) { ExpandHeight = true };

            tabbedView.Gui();
        }
    }
}