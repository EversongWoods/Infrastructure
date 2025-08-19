/*
<copyright file="BGPlaymakerActionsGenerator.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Origine.BGDatabase.Editor
{
    public class BGPlaymakerActionsGenerator : BGCodeGeneratorWithSettingsA
    {
        public const string VarId = "as_dfa_fghsafa475_fasdfr3wetjr_id";
        public const string VarIndex = "as_dfa_fghsafa475_fasdfr3wetjr_index";
        private const string NotFoundEventName = "_NotFoundEvent";

        private const string IndexFieldName = "_Index";
        private const string IdFieldName = "_Id";


        private static readonly Dictionary<Type, PlaymakerType> FieldType2PlaymakerType = new Dictionary<Type, PlaymakerType>();
        private static readonly Dictionary<Type, PlaymakerType> Type2PlaymakerType = new Dictionary<Type, PlaymakerType>();
        private static readonly Dictionary<string, CustomPlaymakerProcessor> MetaClass2Processor = new Dictionary<string, CustomPlaymakerProcessor>();

        static BGPlaymakerActionsGenerator()
        {
            Register(new PlaymakerType("FsmInt", typeof(int)));
            Register(new PlaymakerType("FsmFloat", typeof(float)));
            Register(new PlaymakerType("FsmBool", typeof(bool)));
            Register(new PlaymakerType("FsmString", typeof(string)));
            Register(new PlaymakerType("FsmColor", typeof(Color)));
            Register(new PlaymakerType("FsmRect", typeof(Rect)));
            Register(new PlaymakerType("FsmVector2", typeof(Vector2)));
            Register(new PlaymakerType("FsmVector3", typeof(Vector3)));
            Register(new PlaymakerType("FsmQuaternion", typeof(Quaternion)));

            Register(new PlaymakerType("FsmGameObject", typeof(GameObject), true));
            Register(new PlaymakerType("FsmMaterial", typeof(Material), true));
            Register(new PlaymakerType("FsmTexture", typeof(Texture), true));

            Register(new PlaymakerType("FsmObject", typeof(AudioClip), true, true));
            Register(new PlaymakerType("FsmObject", typeof(Font), true, true));
            Register(new PlaymakerType("FsmObject", typeof(Texture2D), true, true));
            Register(new PlaymakerType("FsmObject", typeof(Sprite), true, true));
            RegisterField(typeof(BGFieldUnityObject), new PlaymakerType("FsmObject", typeof(Object), true)
            {
                customPropertyProcessor = (generator, field, property) =>
                {
                    var typedField = (BGFieldUnityObject)field;
                    if (typedField.AssetType != null) property.Attributes.Add(new BGCodeGenClass.Attribute("ObjectType", "typeof(" + GetTypeName(typedField.AssetType) + ")"));
                }
            });
            Register(new PlaymakerType("FsmArray", typeof(Sprite[]), true)
            {
                customGetter = (generator, field, playmakerType, b) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    var metaFieldName = GetFieldPropertyName(fieldName);

                    b.AppendLine("var list = $[$];", metaFieldName, VarIndex);
                    b.AppendLine("if (list != null && list.Length > 0) $.Values = list;", fieldName);
                    //else $.Values = null; ??????
                },
                customPropertyProcessor = (generator, field, property) =>
                {
                    property.Attributes.Add(new BGCodeGenClass.Attribute("ArrayEditor", "VariableType.Object"));
                }
            });
            //relations
            Register(new PlaymakerType("FsmInt", typeof(BGEntity))
            {
                SupportedFields = new List<Type> { typeof(BGFieldRelationSingle) },
                customSetter = (generator, field, playmakerType, b) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    var metaFieldName = GetFieldPropertyName(fieldName);

                    b.AppendLine("var v = $.Value;", fieldName);
                    b.AppendLine("if (v == -1) $[$] = null;", metaFieldName, VarIndex);
                    b.AppendLine("else");
                    using (b.Braces)
                    {
                        b.AppendLine("var r = (BGRelationI) $;", metaFieldName);
                        b.AppendLine("try");
                        using (b.Braces)
                        {
                            b.AppendLine("$[$] = r.RelatedMeta.GetEntity(v);", metaFieldName, VarIndex);
                        }

                        b.AppendLine("catch");
                        using (b.Braces)
                        {
                            b.AppendLine("$[$] = null;", metaFieldName, VarIndex);
                        }
                    }
                },
                customGetter = (generator, field, playmakerType, b) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    var metaFieldName = GetFieldPropertyName(fieldName);

                    b.AppendLine("var e = $[$];", metaFieldName, VarIndex);
                    b.AppendLine("if (e != null) $.Value = e.Index;", fieldName);
                    b.AppendLine("else $.Value = -1;", fieldName);
                }
            });
            Register(new PlaymakerType("FsmArray", typeof(List<BGEntity>))
            {
                SupportedFields = new List<Type> { typeof(BGFieldRelationMultiple), typeof(BGFieldNested) },
                customGetter = (generator, field, playmakerType, b) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    var metaFieldName = GetFieldPropertyName(fieldName);

                    b.AppendLine("var list = $[$];", metaFieldName, VarIndex);
                    b.AppendLine("if (list != null && list.Count > 0)");
                    using (b.Braces)
                    {
                        b.AppendLine("$.Resize(list.Count);", fieldName);
                        b.AppendLine("for (var i = 0; i < list.Count; i++)");
                        using (b.Braces)
                        {
                            b.AppendLine("var e = list[i];");
                            b.AppendLine("$.Set(i, e.Index);", fieldName);
                        }

                        b.AppendLine("$.SaveChanges();", fieldName);
                    }

                    b.AppendLine("else $.Reset();", fieldName);
                },
                customPropertyProcessor = (generator, field, property) =>
                {
                    property.Attributes.Add(new BGCodeGenClass.Attribute("ArrayEditor", "VariableType.Int"));
                },
                customSetter = (generator, field, playmakerType, b) =>
                {
                    //this setter works for multiple relations
                    var fieldName = generator.GetFieldName(field);
                    var metaFieldName = GetFieldPropertyName(fieldName);

                    b.AppendLine("if ($.Length == 0) $[$] = null;", fieldName, metaFieldName, VarIndex);
                    b.AppendLine("else");
                    using (b.Braces)
                    {
                        b.AppendLine("var r = (BGRelationI) $;", metaFieldName);
                        b.AppendLine("var l = new List<BGEntity>();");
                        b.AppendLine("foreach (var v in $.Values)", fieldName);
                        using (b.Braces)
                        {
                            b.AppendLine("try");
                            using (b.Braces)
                            {
                                b.AppendLine("var e = r.RelatedMeta.GetEntity((int)v);", metaFieldName);
                                b.AppendLine("if(e!=null) l.Add(e);");
                            }

                            b.AppendLine("catch{}");
                        }

                        b.AppendLine("$[$] = l;", metaFieldName, VarIndex);
                    }
                }
            });

            var enumType = new PlaymakerType("FsmEnum", typeof(Enum))
            {
                customGetter = (generator, field, playmakerType, b) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    var metaFieldName = GetFieldPropertyName(fieldName);
                    b.AppendLine("$.Value = ($) $[$];", fieldName, BGExtensionClassesFieldEnum.GetEnumTypeName(((BGFieldEnumI)field).EnumType), metaFieldName, VarIndex);
                },
                customSetter = (generator, field, playmakerType, b) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    var metaFieldName = GetFieldPropertyName(fieldName);
                    b.AppendLine("$[$] = ($) $.Value;", metaFieldName, VarIndex, BGExtensionClassesFieldEnum.GetEnumTypeName(((BGFieldEnumI)field).EnumType), fieldName);
                },

                customPropertyProcessor = (generator, field, property) =>
                {
                    var enumField = (BGFieldEnumI)field;
                    property.Attributes.Add(new BGCodeGenClass.Attribute("ObjectType", "typeof(" + BGExtensionClassesFieldEnum.GetEnumTypeName(((BGFieldEnumI)field).EnumType) + ")"));
                }
            };
            RegisterField(typeof(BGFieldEnum), enumType);
            RegisterField(typeof(BGFieldEnumByte), enumType);
            RegisterField(typeof(BGFieldEnumShort), enumType);

            RegisterField(typeof(BGFieldListBool), new ListType(typeof(BGFieldListBool), typeof(bool)));
            RegisterField(typeof(BGFieldListColor), new ListType(typeof(BGFieldListColor), typeof(Color)));
            RegisterField(typeof(BGFieldListFloat), new ListType(typeof(BGFieldListFloat), typeof(float)));
            RegisterField(typeof(BGFieldListInt), new ListType(typeof(BGFieldListInt), typeof(int)));
            RegisterField(typeof(BGFieldListString), new ListType(typeof(BGFieldListString), typeof(string)));
            RegisterField(typeof(BGFieldListVector2), new ListType(typeof(BGFieldListVector2), typeof(Vector2)));
            RegisterField(typeof(BGFieldListVector3), new ListType(typeof(BGFieldListVector3), typeof(Vector3)));
            RegisterField(typeof(BGFieldCalcList), new ListType(typeof(BGFieldCalcList), typeof(object)));

            BGLocalizationEditorUglyHacks.PlaymakerCustomProcessors(MetaClass2Processor);
        }

        private static string GetFieldPropertyName(string fieldName)
        {
            return "__generatedField__" + BGExtensionClassesFieldMeta.GetFieldPropertyName(fieldName);
        }

        private static void RegisterField(Type fieldType, PlaymakerType playmakerType)
        {
            FieldType2PlaymakerType.Add(fieldType, playmakerType);
        }

        private static void Register(PlaymakerType playmakerType)
        {
            Type2PlaymakerType.Add(playmakerType.Type, playmakerType);
        }

        public static bool IsMetaCreateDeleteSupported(BGMetaEntity meta)
        {
            return BGLocalizationEditorUglyHacks.PlaymakerIsSupported(meta);
        }

        //================================================================================================
        //                                              Fields
        //================================================================================================

        public override string Name => "Playmaker actions generator";

        public override BGCodeGenModel Settings => BGSettingsEditor.Model.CodeGenPlaymaker;

        public BGCodeGenPlaymakerModel RepoSettings => (BGCodeGenPlaymakerModel)Settings;

        public string SourceFile => BGEditorUtility.GetAbsolutePath(RepoSettings.SourceFile);

        //================================================================================================
        //                                              Protected
        //================================================================================================

        public override void CheckInputErrors(bool batch, bool checkCrossErrors)
        {
            BGEditorUtility.Throw(string.IsNullOrEmpty(RepoSettings.SourceFile), "Source File is not defined");
            BGEditorUtility.Throw(!Directory.Exists(Path.GetDirectoryName(SourceFile)), "Folder for source file does not exist");
            BGEditorUtility.Throw(
                !RepoSettings.GenerateCount &&
                !RepoSettings.GenerateGetById &&
                !RepoSettings.GenerateGetByIndex &&
                !RepoSettings.GenerateGetByName &&
                !RepoSettings.GenerateSetById &&
                !RepoSettings.GenerateSetByIndex &&
                !RepoSettings.GenerateSetByName &&
                !RepoSettings.GenerateCreate &&
                !RepoSettings.GenerateDelete,
                "You did not choose any actions to generate");
            base.CheckInputErrors(batch, checkCrossErrors);
        }

        protected override void GenerateInternal(BGCodeGeneratorIContext context)
        {
            var classes = new BGCodeGenClasses(Settings.Package,
                new[] { "System", "System.Collections.Generic", "Origine" , "Origine.BGDatabase" , "System.Threading.Tasks", "HutongGames.PlayMaker.Actions", "HutongGames.PlayMaker", "UnityEngine" })
            {
                IfDirective = "PLAYMAKER"
            };
            classes.AddPragmaWarning(0414);

            BGRepo.I.ForEachMeta(meta =>
            {
                if (RepoSettings.GenerateGetById) classes.AddClass(GetByIdMetaBuilder(meta));
                if (RepoSettings.GenerateSetById && !meta.UserDefinedReadonly) classes.AddClass(SetByIdMetaBuilder(meta));

                if (RepoSettings.GenerateGetByIndex) classes.AddClass(GetByIndexMetaBuilder(meta));
                if (RepoSettings.GenerateSetByIndex && !meta.UserDefinedReadonly) classes.AddClass(SetByIndexMetaBuilder(meta));

                if (RepoSettings.GenerateGetByName) classes.AddClass(GetByNameMetaBuilder(meta));
                if (RepoSettings.GenerateSetByName && !meta.UserDefinedReadonly) classes.AddClass(SetByNameMetaBuilder(meta));

                if (RepoSettings.GenerateCount) classes.AddClass(CountMetaBuilder(meta));
                if (RepoSettings.GenerateCreate && !meta.UserDefinedReadonly)
                {
                    var genClass = CreateMetaBuilder(meta);
                    if (genClass != null) classes.AddClass(genClass);
                }

                if (RepoSettings.GenerateDelete && !meta.UserDefinedReadonly)
                {
                    var genClass = DeleteMetaBuilder(meta);
                    if (genClass != null) classes.AddClass(genClass);
                }

                meta.ForEachKey(key => classes.AddClass(new BGPlaymakerGetByKey(this, key)), BGPlaymakerGetByKey.IsSupported);
                meta.ForEachIndex(index => classes.AddClass(new BGPlaymakerFindByIndex(this, index)), BGPlaymakerFindByIndex.IsSupported);
            });

            File.WriteAllText(SourceFile, classes.ToCSharpContent());

            if (context.paths == null) AssetDatabase.ImportAsset(RepoSettings.SourceFile);
            else context.paths.Add(RepoSettings.SourceFile);
        }

        //================================================================================================
        //                                              Count
        //================================================================================================
        private BGCodeGenClass CountMetaBuilder(BGMetaEntity meta)
        {
            var builder = new BGCodeGenClass(GetMetaClass(meta) + "Count") { IsPartial = true, Extends = "FsmStateAction" };
            AddActionCategoryWithTooltip(builder, "\"Get the number of rows for " + meta.Name + " meta\"");

            builder.Add(BGExtensionClassesMeta.GetMetaProperty(meta));

            builder.Add(new BGCodeGenClass.Property
            {
                IsPublic = true,
                VariableName = "Count",
                Type = "FsmInt",
                Attributes = new List<BGCodeGenClass.Attribute>(new[]
                {
                    new BGCodeGenClass.Attribute("UIHint", "UIHint.Variable"),
                    new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", "\"Entities count\"")
                })
            });

            builder.Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, RepoSettings.CCCountOnEnterStart);

                b.AppendLine("if(Count != null)");
                using (b.Braces)
                {
                    b.AppendLine("Count.Value = $.CountEntities;", BGExtensionClassesMeta.MetaPropertyName);
                }

                Finish(b);

                AppendNotNull(b, RepoSettings.CCCountOnEnterEnd);
            }) { IsOverride = true });

            builder.Add(new BGCodeGenClass.Method("Reset", "void", b =>
            {
                AppendNotNull(b, RepoSettings.CCCountResetStart);

                b.AppendLine("Count = null;");

                AppendNotNull(b, RepoSettings.CCCountResetEnd);
            }) { IsOverride = true });


            return builder;
        }

        //================================================================================================
        //                                              Create
        //================================================================================================
        private BGCodeGenClass CreateMetaBuilder(BGMetaEntity meta)
        {
            if (!IsMetaCreateDeleteSupported(meta)) return null;

            var customProcessor = GetCustomProcessor(meta);
            var builder = GetBase(meta, GetMetaClass(meta) + "Create", "Create new row", null, null,
                RepoSettings.CCCreateResetStart, RepoSettings.CCCreateResetEnd, customProcessor, true);

            AddAdditionalIndexField(builder);

            builder.Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, RepoSettings.CCCreateOnEnterStart);

                b.AppendLine("$.NewEntity(new BGMetaEntity.NewEntityContext(___e => {", BGExtensionClassesMeta.MetaPropertyName);
                b.Indent += 1;
                b.AppendLine("var $ = ___e.Index;", VarIndex);
                GetAdditionalIndexField(b, VarIndex);
                SetFields(b, meta);
                b.Indent -= 1;
                b.AppendLine("}));");
                // b.AppendLine("var entity = $.NewEntity();", BGExtensionClassesMeta.MetaPropertyName);
                // b.AppendLine("var $ = entity.Index;", VarIndex);
                // GetAdditionalIndexField(b, VarIndex);
                // SetFields(b, meta);

                Finish(b);

                AppendNotNull(b, RepoSettings.CCCreateOnEnterEnd);
            }) { IsOverride = true });


            return builder;
        }

        //================================================================================================
        //                                              Delete
        //================================================================================================
        private BGCodeGenClass DeleteMetaBuilder(BGMetaEntity meta)
        {
            if (!IsMetaCreateDeleteSupported(meta)) return null;

            var builder = new BGCodeGenClass(GetMetaClass(meta) + "Delete") { IsPartial = true, Extends = "FsmStateAction" };
            AddActionCategoryWithTooltip(builder, "\"Delete the row by its index for " + meta.Name + " meta\"");

            builder.Add(BGExtensionClassesMeta.GetMetaProperty(meta));

            builder.Add(new BGCodeGenClass.Property
            {
                IsPublic = true,
                VariableName = IndexFieldName,
                Type = "FsmInt",
                Attributes = new List<BGCodeGenClass.Attribute>(new[]
                {
                    new BGCodeGenClass.Attribute("RequiredField"),
                    new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", "\"Entity index\"")
                })
            });

            builder.Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, RepoSettings.CCDeleteOnEnterStart);

                b.AppendLine("if ($.IsNone)", IndexFieldName);
                using (b.Braces)
                {
                    b.AppendLine("Debug.LogWarning(\"Required field $ is not set\");", IndexFieldName);
                    ReturnWithFinish(b);
                }

                b.AppendLine("if ($.Value < 0)", IndexFieldName);
                using (b.Braces)
                {
                    b.AppendLine("Debug.LogWarning(\"Unable to delete, index is less than zero: \" + $.Value);", IndexFieldName);
                    ReturnWithFinish(b);
                }

                b.AppendLine("if ($.Value >= $.CountEntities)", IndexFieldName, BGExtensionClassesMeta.MetaPropertyName);
                using (b.Braces)
                {
                    b.AppendLine("Debug.LogWarning(\"Unable to delete, index is equal or greater than number of rows: \" + $.Value +\">=\" + $.CountEntities);", IndexFieldName,
                        BGExtensionClassesMeta.MetaPropertyName);
                    ReturnWithFinish(b);
                }

                b.AppendLine("var entity = $.GetEntity($.Value);", BGExtensionClassesMeta.MetaPropertyName, IndexFieldName);
                b.AppendLine("entity.Delete();");


                Finish(b);

                AppendNotNull(b, RepoSettings.CCDeleteOnEnterEnd);
            }) { IsOverride = true });

            builder.Add(new BGCodeGenClass.Method("Reset", "void", b =>
            {
                AppendNotNull(b, RepoSettings.CCDeleteResetStart);

                b.AppendLine("$ = null;", IndexFieldName);

                AppendNotNull(b, RepoSettings.CCDeleteResetEnd);
            }) { IsOverride = true });


            return builder;
        }

        //==============================================================
        //                                                By Id
        //==============================================================
        protected BGCodeGenClass GetByIdMetaBuilder(BGMetaEntity meta)
        {
            var customProcessor = GetCustomProcessor(meta);
            var builder = ByIdBase(meta, GetMetaClass(meta) + "GetById", "Fetch row data for $ meta from GameRepo database by row's id",
                RepoSettings.CCGetByIdResetStart, RepoSettings.CCGetByIdResetEnd, customProcessor, false);

            AddAdditionalIndexField(builder);
            AddNotFoundEvent(builder);

            builder.Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, RepoSettings.CCGetByIdOnEnterStart);

                GetEntityById(b, meta, false);

                GetAdditionalIndexField(b, VarIndex);

                GetFields(b, meta);

                customProcessor?.OnEnterGetById(b);

                Finish(b);

                AppendNotNull(b, RepoSettings.CCGetByIdOnEnterEnd);
            }) { IsOverride = true });

            return builder;
        }

        protected BGCodeGenClass SetByIdMetaBuilder(BGMetaEntity meta)
        {
            var builder = ByIdBase(meta, GetMetaClass(meta) + "SetById", "Set row data for $ meta from GameRepo database by row's id",
                RepoSettings.CCSetByIdResetStart, RepoSettings.CCSetByIdResetEnd, null, true);

            builder.Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, RepoSettings.CCSetByIdOnEnterStart);

                GetEntityById(b, meta, true);

                SetFields(b, meta);

                Finish(b);

                AppendNotNull(b, RepoSettings.CCSetByIdOnEnterEnd);
            }) { IsOverride = true });

            return builder;
        }

        private void GetEntityById(BGCodeGenBuilder.BuilderI b, BGMetaEntity meta, bool useWarningIfNotFound)
        {
            b.AppendLine("if (_Id.IsNone || _Id.Value==null)");
            using (b.Braces)
            {
                b.AppendLine("Debug.LogWarning(\"Required field _Id is not set\");");
                ReturnWithFinish(b);
            }

            b.AppendLine("var $ = BGId.Empty;", VarId);
            b.AppendLine("try");
            using (b.Braces)
            {
                b.AppendLine("$ = new BGId(_Id.Value);", VarId);
            }

            b.AppendLine("catch");
            using (b.Braces)
            {
                b.AppendLine("Debug.LogWarning(\"Unable to parse id \" + _Id.Value);");
                ReturnWithFinish(b);
            }

            b.AppendLine("var entity = $[$];", BGExtensionClassesMeta.MetaPropertyName, VarId);
            b.AppendLine("if (entity == null)");
            using (b.Braces)
            {
                if (useWarningIfNotFound) b.AppendLine("Debug.LogWarning(\"No entity found, id=\" + $);", VarId);
                else
                {
                    GetAdditionalIndexField(b, "-1");
                    FireNotFoundEvent(b);
                }

                ReturnWithFinish(b);
            }

            b.AppendLine("var $ = entity.Index;", VarIndex);
        }

        private BGCodeGenClass ByIdBase(BGMetaEntity meta, string className, string tooltip, string beforeReset, string afterReset,
            CustomPlaymakerProcessor customProcessor, bool forSet)
        {
            return GetBase(meta, className, tooltip, b =>
            {
                //entity Id
                b.Add(new BGCodeGenClass.Property
                {
                    IsPublic = true,
                    VariableName = "_Id",
                    Type = "FsmString",
                    Attributes = new List<BGCodeGenClass.Attribute>(new[]
                    {
//                    new BGCodeGenClass.Attribute("UIHint", "UIHint.Variable"),
                        new BGCodeGenClass.Attribute("RequiredField"),
                        new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", "\"Entity id\"")
                    })
                });
            }, null, beforeReset, afterReset, customProcessor, forSet);
        }

        //==============================================================
        //                                                By Index
        //==============================================================
        private BGCodeGenClass SetByIndexMetaBuilder(BGMetaEntity meta)
        {
            var builder = ByIndexBase(meta, GetMetaClass(meta) + "SetByIndex", "Set row data for $ meta from GameRepo database by row's index",
                RepoSettings.CCSetByIndexResetStart, RepoSettings.CCSetByIndexResetEnd, null, true);

            builder.Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, RepoSettings.CCSetByIndexOnEnterStart);

                GetEntityByIndex(b, meta, false);

                SetFields(b, meta);

                Finish(b);

                AppendNotNull(b, RepoSettings.CCSetByIndexOnEnterEnd);
            }) { IsOverride = true });

            return builder;
        }

        private BGCodeGenClass GetByIndexMetaBuilder(BGMetaEntity meta)
        {
            var customProcessor = GetCustomProcessor(meta);
            var builder = ByIndexBase(meta, GetMetaClass(meta) + "GetByIndex", "Fetch row data for $ meta from GameRepo database by row's index",
                RepoSettings.CCGetByIndexResetStart, RepoSettings.CCGetByIndexResetEnd, customProcessor,
                false);

            AddAdditionalIdField(builder);
            AddNotFoundEvent(builder);

            builder.Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, RepoSettings.CCGetByIndexOnEnterStart);

                GetEntityByIndex(b, meta, true);

                GetAdditionalIdFieldUsingMeta(b);

                GetFields(b, meta);

                customProcessor?.OnEnterGetByIndex(b);

                Finish(b);

                AppendNotNull(b, RepoSettings.CCGetByIndexOnEnterEnd);
            }) { IsOverride = true });

            return builder;
        }

        private BGCodeGenClass ByIndexBase(BGMetaEntity meta, string className, string tooltip, string beforeReset, string afterReset,
            CustomPlaymakerProcessor customProcessor, bool forSet)
        {
            return GetBase(meta, className, tooltip, b =>
            {
                //entity Index
                b.Add(new BGCodeGenClass.Property
                {
                    IsPublic = true,
                    VariableName = "_Index",
                    Type = "FsmInt",
                    Attributes = new List<BGCodeGenClass.Attribute>(new[]
                    {
                        new BGCodeGenClass.Attribute("RequiredField"),
//                    new BGCodeGenClass.Attribute("UIHint", "UIHint.Variable"),
                        new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", "\"Entity index\"")
                    })
                });
            }, null, beforeReset, afterReset, customProcessor, forSet);
        }

        private void GetEntityByIndex(BGCodeGenBuilder.BuilderI b, BGMetaEntity meta, bool fireEventIfNotFound)
        {
            b.AppendLine("if (_Index.IsNone)");
            using (b.Braces)
            {
                b.AppendLine("Debug.LogWarning(\"Required field _Index is not set\");");
                ReturnWithFinish(b);
            }

            b.AppendLine("var $ = _Index.Value;", VarIndex);
            b.AppendLine("if ($ < 0 || $ >= $.CountEntities)", VarIndex, VarIndex, BGExtensionClassesMeta.MetaPropertyName);
            using (b.Braces)
            {
                b.AppendLine("Debug.LogError(\"_Index is out of range, it's < 0 or >= entities count.\");");
                if (fireEventIfNotFound) FireNotFoundEvent(b);
                ReturnWithFinish(b);
            }
        }

        //==============================================================
        //                                                By Name
        //==============================================================
        private BGCodeGenClass SetByNameMetaBuilder(BGMetaEntity meta)
        {
            var builder = ByNameBase(meta, GetMetaClass(meta) + "SetByName", "Set row data for $ meta from GameRepo database by row's name",
                RepoSettings.CCSetByNameResetStart, RepoSettings.CCSetByNameResetEnd, null, true);

            builder.Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, RepoSettings.CCSetByNameOnEnterStart);


                GetEntityByName(b, meta, true);

                SetFields(b, meta);

                Finish(b);

                AppendNotNull(b, RepoSettings.CCSetByNameOnEnterEnd);
            }) { IsOverride = true });

            return builder;
        }

        private BGCodeGenClass GetByNameMetaBuilder(BGMetaEntity meta)
        {
            var customProcessor = GetCustomProcessor(meta);
            var builder = ByNameBase(meta, GetMetaClass(meta) + "GetByName", "Fetch row data for $ meta from GameRepo database by row's name",
                RepoSettings.CCGetByNameResetStart, RepoSettings.CCGetByNameResetEnd, customProcessor,
                false);

            AddAdditionalIndexField(builder);
            AddAdditionalIdField(builder);
            AddNotFoundEvent(builder);

            builder.Add(new BGCodeGenClass.Method("OnEnter", "void", b =>
            {
                AppendNotNull(b, RepoSettings.CCGetByNameOnEnterStart);


                GetEntityByName(b, meta, false);

                GetAdditionalIndexField(b, VarIndex);
                GetAdditionalIdField(b);

                GetFields(b, meta);

                customProcessor?.OnEnterGetByName(b);

                Finish(b);

                AppendNotNull(b, RepoSettings.CCGetByNameOnEnterEnd);
            }) { IsOverride = true });

            return builder;
        }

        private BGCodeGenClass ByNameBase(BGMetaEntity meta, string className, string tooltip, string beforeReset, string afterReset,
            CustomPlaymakerProcessor customProcessor, bool forSet)
        {
            return GetBase(meta, className, tooltip, b =>
            {
                //entity Name
                b.Add(new BGCodeGenClass.Property
                {
                    IsPublic = true,
                    VariableName = "_Name",
                    Type = "FsmString",
                    Attributes = new List<BGCodeGenClass.Attribute>(new[]
                    {
                        new BGCodeGenClass.Attribute("RequiredField"),
                        new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", "\"Entity Name\"")
                    })
                });
            }, b => b.AppendLine("_Name=null;"), beforeReset, afterReset, customProcessor, forSet);
        }

        private void GetEntityByName(BGCodeGenBuilder.BuilderI b, BGMetaEntity meta, bool useWarningIfNotFound)
        {
            b.AppendLine("if (_Name.IsNone)");
            using (b.Braces)
            {
                b.AppendLine("Debug.LogWarning(\"Required field _Name is not set\");");
                ReturnWithFinish(b);
            }

            b.AppendLine("var meta = BGRepo.I.GetMeta(\"$\");", meta.Name);
            b.AppendLine("if (meta == null)");
            using (b.Braces)
            {
                b.AppendLine("Debug.LogWarning(\"No meta found, name=$\");", meta.Name);
                ReturnWithFinish(b);
            }

            b.AppendLine("var entity = meta[_Name.Value];");
            b.AppendLine("if (entity == null)");
            using (b.Braces)
            {
                if (useWarningIfNotFound) b.AppendLine("Debug.LogWarning(\"No entity found, name=\" + _Name.Value);");
                else
                {
                    GetAdditionalIndexField(b, "-1");
                    FireNotFoundEvent(b);
                }

                ReturnWithFinish(b);
            }

            b.AppendLine("var $ = entity.Index;", VarIndex);
        }


        //================================================================================================
        //                                              Utils
        //================================================================================================
        private static void ForEachField(BGMetaEntity meta, Action<BGField, PlaymakerType> action, bool forSet)
        {
            ForEachField(meta, (field, playmakerType) =>
            {
                if (forSet && (field.ReadonlyFinal || playmakerType.isReadonly)) return;
                action(field, playmakerType);
            });
        }

        private static void ForEachField(BGMetaEntity meta, Action<BGField, PlaymakerType> action)
        {
            meta.ForEachField(field =>
            {
                if (!FieldType2PlaymakerType.TryGetValue(field.GetType(), out var playmakerType)) Type2PlaymakerType.TryGetValue(field.ValueType, out playmakerType);

                if (playmakerType == null) return;
                if (playmakerType.SupportedFields != null && !playmakerType.SupportedFields.Contains(field.GetType())) return;
                action(field, playmakerType);
            });
        }

        private BGCodeGenClass GetBase(BGMetaEntity meta, string className, string tooltip, Action<BGCodeGenClass> beforeAddingFields, Action<BGCodeGenBuilder.BuilderI> reset,
            string beforeReset, string afterReset,
            CustomPlaymakerProcessor customProcessor, bool forSet)
        {
            var builder = new BGCodeGenClass(className) { IsPartial = true, Extends = "FsmStateAction" };
            AddActionCategoryWithTooltip(builder, "\"" + tooltip + "\"");

            builder.Add(BGExtensionClassesMeta.GetMetaProperty(meta));

            //meta fields properties 
            ForEachField(meta, (field, playmakerType) => builder.Add(new BGExtensionClassesFieldMeta(field, GetFieldName(field)) { ProperyName = GetFieldPropertyName(GetFieldName(field)) }), forSet);

            beforeAddingFields?.Invoke(builder);

            ForEachField(meta, (field, playmakerType) =>
            {
                var property = new BGCodeGenClass.Property
                {
                    IsPublic = true,
                    VariableName = GetFieldName(field),
                    Type = playmakerType.Name
                };
                if (!forSet) property.Attributes = new List<BGCodeGenClass.Attribute>(new[] { new BGCodeGenClass.Attribute("UIHint", "UIHint.Variable") });
                playmakerType.customPropertyProcessor?.Invoke(this, field, property);
                if (playmakerType.castIsNeeded) property.Attributes.Add(new BGCodeGenClass.Attribute("ObjectType", "typeof(" + playmakerType.Type.FullName + ")"));
                builder.Add(property);
            }, forSet);

            customProcessor?.Created(builder);


            builder.Add(new BGCodeGenClass.Method("Reset", "void", b =>
            {
                AppendNotNull(b, beforeReset);

                if (!forSet)
                {
                    b.AppendLine("$ = null;", IdFieldName);
                    b.AppendLine("$ = null;", IndexFieldName);
                }

                reset?.Invoke(b);

                ForEachField(meta, (field, playmakerType) =>
                {
                    b.AppendLine("$ = null;", GetFieldName(field));
                }, forSet);

                customProcessor?.Reset(b);

                AppendNotNull(b, afterReset);
            }) { IsOverride = true });
            return builder;
        }

        public void AddActionCategoryWithTooltip(BGCodeGenClass builder, string tooltip)
        {
            builder.Add(new BGCodeGenClass.Attribute("ActionCategory", "\"" + RepoSettings.ActionCategory + "\""));
            builder.Add(new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", tooltip));
        }

        private void GetFields(BGCodeGenBuilder.BuilderI b, BGMetaEntity meta)
        {
            ForEachField(meta, (field, playmakerType) =>
            {
                var fieldName = GetFieldName(field);
                b.AppendLine("if(!$.IsNone)", fieldName);
                using (b.Braces)
                {
                    var metaFieldName = GetFieldPropertyName(fieldName);
                    if (playmakerType.customGetter != null) playmakerType.customGetter(this, field, playmakerType, b);
                    else b.AppendLine("$.Value = $[$];", fieldName, metaFieldName, VarIndex);
                }
            });
        }

        private void SetFields(BGCodeGenBuilder.BuilderI b, BGMetaEntity meta)
        {
            ForEachField(meta, (field, playmakerType) =>
            {
                var fieldName = GetFieldName(field);
                var metaFieldName = GetFieldPropertyName(fieldName);
                b.AppendLine("if(!$.IsNone)", fieldName);
                using (b.Braces)
                {
                    if (playmakerType.customSetter != null) playmakerType.customSetter(this, field, playmakerType, b);
                    else
                    {
                        if (playmakerType.castIsNeeded) b.AppendLine("$[$] = ($) $.Value;", metaFieldName, VarIndex, playmakerType.Type.FullName, fieldName);
                        else b.AppendLine("$[$] = $.Value;", metaFieldName, VarIndex, fieldName);
                    }
                }
            }, true);
        }

        private static void AddAdditionalIndexField(BGCodeGenClass builder)
        {
            builder.Add(new BGCodeGenClass.Property
            {
                IsPublic = true,
                VariableName = IndexFieldName,
                Type = "FsmInt",
                Attributes = new List<BGCodeGenClass.Attribute>(new[]
                {
                    new BGCodeGenClass.Attribute("UIHint", "UIHint.Variable"),
                    new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", "\"Entity index\"")
                })
            });
        }

        private static void GetAdditionalIndexField(BGCodeGenBuilder.BuilderI builder, string value)
        {
            builder.AppendLine("if(!$.IsNone)", IndexFieldName);
            using (builder.Braces)
            {
                builder.AppendLine("$.Value = $;", IndexFieldName, value);
            }
        }

        private static void AddAdditionalIdField(BGCodeGenClass builder)
        {
            builder.Add(new BGCodeGenClass.Property
            {
                IsPublic = true,
                VariableName = IdFieldName,
                Type = "FsmString",
                Attributes = new List<BGCodeGenClass.Attribute>(new[]
                {
                    new BGCodeGenClass.Attribute("UIHint", "UIHint.Variable"),
                    new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", "\"Entity id\"")
                })
            });
        }

        private static void GetAdditionalIdField(BGCodeGenBuilder.BuilderI builder)
        {
            builder.AppendLine("if(!$.IsNone)", IdFieldName);
            using (builder.Braces)
            {
                builder.AppendLine("$.Value = entity.Id.ToString();", IdFieldName);
            }
        }

        private static void GetAdditionalIdFieldUsingMeta(BGCodeGenBuilder.BuilderI b)
        {
            b.AppendLine("if(!$.IsNone)", IdFieldName);
            using (b.Braces)
            {
                b.AppendLine("$.Value = $.GetEntity($).Id.ToString();", IdFieldName, BGExtensionClassesMeta.MetaPropertyName, VarIndex);
            }
        }

        private static void Finish(BGCodeGenBuilder.BuilderI b)
        {
            b.AppendLine("Finish();");
        }


        private static CustomPlaymakerProcessor GetCustomProcessor(BGMetaEntity meta)
        {
            MetaClass2Processor.TryGetValue(meta.GetType().FullName, out var customProcessor);
            if (customProcessor != null && !customProcessor.Supported(meta)) customProcessor = null;
            return customProcessor;
        }


        private static void AppendNotNull(BGCodeGenBuilder.BuilderI builder, string s)
        {
            if (!string.IsNullOrEmpty(s)) builder.AppendLine(s);
        }

        public static void FireNotFoundEvent(BGCodeGenBuilder.BuilderI b)
        {
            b.AppendLine("Fsm.Event($);", NotFoundEventName);
        }

        public static void AddNotFoundEvent(BGCodeGenClass b)
        {
            b.Add(new BGCodeGenClass.Property
            {
                IsPublic = true,
                VariableName = NotFoundEventName,
                Type = "FsmEvent",
                Attributes = new List<BGCodeGenClass.Attribute>(new[]
                {
                    new BGCodeGenClass.Attribute("HutongGames.PlayMaker.Tooltip", "\"Event is fired if entity was not found\"")
                })
            });
        }

        private static void ReturnWithFinish(BGCodeGenBuilder.BuilderI b)
        {
            Finish(b);
            b.AppendLine("return;");
        }

        //================================================================================================
        //                                              Helper classes
        //================================================================================================

        private class PlaymakerType
        {
            public readonly string Name;
            public readonly Type Type;
            public readonly bool isReadonly;
            public readonly bool castIsNeeded;
            public Action<BGPlaymakerActionsGenerator, BGField, PlaymakerType, BGCodeGenBuilder.BuilderI> customGetter;
            public Action<BGPlaymakerActionsGenerator, BGField, PlaymakerType, BGCodeGenBuilder.BuilderI> customSetter;
            public Action<BGPlaymakerActionsGenerator, BGField, BGCodeGenClass.Property> customPropertyProcessor;
            public List<Type> SupportedFields;

            public PlaymakerType(string name, Type type)
            {
                Name = name;
                Type = type;
            }

            public PlaymakerType(string name, Type type, bool isReadonly) : this(name, type)
            {
                this.isReadonly = isReadonly;
            }

            public PlaymakerType(string name, Type type, bool isReadonly, bool castIsNeeded) : this(name, type, isReadonly)
            {
                this.castIsNeeded = castIsNeeded;
            }
        }

        private class ListType : PlaymakerType
        {
            public ListType(Type fieldType, Type listType) : base("FsmArray", typeof(List<>).MakeGenericType(listType))
            {
                customGetter = (generator, field, playmakerType, b) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    var metaFieldName = GetFieldPropertyName(fieldName);
                    b.AppendLine("var _rtzxxdzzsdf_fieldValue = $[$];", metaFieldName, VarIndex);
                    b.AppendLine("var _rtzxxdzzsdf_values = new object[_rtzxxdzzsdf_fieldValue == null ? 0 : _rtzxxdzzsdf_fieldValue.Count];");
                    b.AppendLine("if (_rtzxxdzzsdf_fieldValue != null)");
                    using (b.Braces)
                    {
                        b.AppendLine("for (var i = 0; i < _rtzxxdzzsdf_fieldValue.Count; i++) _rtzxxdzzsdf_values[i] = _rtzxxdzzsdf_fieldValue[i];");
                    }

                    b.AppendLine("$.Values = _rtzxxdzzsdf_values;", fieldName);
                    b.AppendLine("$.SaveChanges();", fieldName);
                };
                customSetter = (generator, field, playmakerType, b) =>
                {
                    var fieldName = generator.GetFieldName(field);
                    var metaFieldName = GetFieldPropertyName(fieldName);
                    b.AppendLine("List<$> _rtzxxdzzsdf_values = null;", listType.FullName);
                    b.AppendLine("var _rtzxxdzzsdf_arrayValue = $.Values;", fieldName);
                    b.AppendLine("if (_rtzxxdzzsdf_arrayValue != null && _rtzxxdzzsdf_arrayValue.Length > 0)");
                    using (b.Braces)
                    {
                        b.AppendLine("_rtzxxdzzsdf_values = new List<$>(_rtzxxdzzsdf_arrayValue.Length);", listType.FullName);
                        b.AppendLine("foreach (var o in _rtzxxdzzsdf_arrayValue) _rtzxxdzzsdf_values.Add(($) o);", listType.FullName);
                    }

                    b.AppendLine("$[$] = _rtzxxdzzsdf_values;", metaFieldName, VarIndex);
                };

                customPropertyProcessor = (generator, field, property) =>
                {
                    var arrayEditor = "";
                    if (fieldType == typeof(BGFieldListBool)) arrayEditor = "VariableType.Bool";
                    else if (fieldType == typeof(BGFieldListColor)) arrayEditor = "VariableType.Color";
                    else if (fieldType == typeof(BGFieldListFloat)) arrayEditor = "VariableType.Float";
                    else if (fieldType == typeof(BGFieldListInt)) arrayEditor = "VariableType.Int";
                    else if (fieldType == typeof(BGFieldListString)) arrayEditor = "VariableType.String";
                    else if (fieldType == typeof(BGFieldListVector2)) arrayEditor = "VariableType.Vector2";
                    else if (fieldType == typeof(BGFieldListVector3)) arrayEditor = "VariableType.Vector3";

                    if (property.Attributes.Find(attribute => string.Equals(attribute.Name, "UIHint")) == null) property.Attributes.Add(new BGCodeGenClass.Attribute("UIHint", "UIHint.Variable"));
                    if (arrayEditor != "") property.Attributes.Add(new BGCodeGenClass.Attribute("ArrayEditor", arrayEditor));
                };
            }
        }

        public interface CustomPlaymakerProcessor
        {
            bool Supported(BGMetaEntity meta);
            void Created(BGCodeGenClass builder);
            void OnEnterGetById(BGCodeGenBuilder.BuilderI builder);
            void OnEnterGetByName(BGCodeGenBuilder.BuilderI builder);
            void OnEnterGetByIndex(BGCodeGenBuilder.BuilderI builder);
            void Reset(BGCodeGenBuilder.BuilderI builder);
        }
    }
}