/*
<copyright file="BGPaneDataBinding.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPaneDataBinding : BGVerticalPane, BGSettingsViewI
    {
        public int Order => 110;

        public string Name => "Data Binding";

        private static List<Type> soTypes;
        private List<Type> binderTypes;
        private string lastLog;

        private static List<Type> SOTypes => soTypes ?? (soTypes = BGToolScanScriptableObjects.InjectableSOList);

        private List<Type> BinderTypes => binderTypes ?? (binderTypes = BGUtil.GetAllSubTypes(typeof(BGDataBinderGoA)));

        public BGPaneDataBinding()
        {
            UseScrollView = true;

            var tabbed = new BGTabbedViewCompact(new[] { "Overview", "Scriptable Objects" }, new BGView[]
            {
                new DefaultView(GuiOverview),
                new DefaultView(GuiSO)
            });

            Add(tabbed);
        }

        private void GuiOverview()
        {
            BGEditorUtility.TabPanel("Binders in opened scenes", () =>
            {
                var allBinders = new List<BGDataBinderGoA>();
                foreach (var bindersType in BinderTypes)
                {
                    var binders = GetBinders(bindersType);
                    if (binders != null) allBinders.AddRange(binders);
                    BindersRow(bindersType.Name, binders);
                }

                BindersRow("All binders", allBinders);
            });
        }

        private void BindersRow(string name, List<BGDataBinderGoA> binders)
        {
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label(name, 180);
                var count = 0;
                var enabled = 0;
                if (binders != null)
                {
                    count = binders.Count;
                    foreach (var binder in binders)
                        if (binder.enabled)
                            enabled++;
                }

                BGEditorUtility.Label(new GUIContent(enabled + "/" + count, "Number of loaded binders (number of enabled binders/total count)"), 60);

                using (BGUsingEditor.DisableGUI(count == 0))
                {
                    SourceButton(BGDataBinderGoA.SourceMethodEnum.Start, binders);
                    SourceButton(BGDataBinderGoA.SourceMethodEnum.Awake, binders);
                    SourceButton(BGDataBinderGoA.SourceMethodEnum.Manual, binders);

                    GUILayout.Space(10);

                    if (BGEditorUtility.Button("Disable", 60))
                        BGEditorUtility.Confirm("Are you sure you want to disable " + count + " binders components?", () =>
                        {
                            foreach (var binder in binders) binder.enabled = false;
                        });

                    if (BGEditorUtility.Button("Enable", 60))
                        BGEditorUtility.Confirm("Are you sure you want to enable " + count + " binders components?", () =>
                        {
                            foreach (var binder in binders) binder.enabled = true;
                        });

                    GUILayout.Space(10);

                    if (BGEditorUtility.Button("Bind", 60))
                        BGEditorUtility.Confirm("Are you sure you want to execute " + count + " binders Bind method? All target fields values will be replaced by database values!", () =>
                        {
                            foreach (var binder in binders) binder.Bind();
                        });

                    if (BGEditorUtility.Button("Reverse Bind", 100))
                        BGEditorUtility.Confirm("Are you sure you want to execute " + count + " binders ReverseBind method? All database values will be replaced by target components values!", () =>
                        {
                            foreach (var binder in binders) binder.ReverseBind();
                        });
                }
            });
        }

        private void SourceButton(BGDataBinderGoA.SourceMethodEnum sourceMethod, List<BGDataBinderGoA> binders)
        {
            if (!BGEditorUtility.Button(sourceMethod.ToString(), 60)) return;
            BGEditorUtility.ExitIf(binders == null || binders.Count == 0, "No binders found.");
            var count = binders.Count;
            BGEditorUtility.Confirm("Are you sure you want to set auto-run to " + sourceMethod + " for " + count + " loaded binders?", () =>
            {
                foreach (var binder in binders) binder.SourceMethod = sourceMethod;
            });
        }

        private void GuiSO()
        {
            BGEditorUtility.HelpBox("This utility inject values to Scriptable Objects, which have " +
                                    BGDataBinderDatabaseGo.IdFieldName + " string field with valid entity id. " +
                                    "It uses naming convention to map fields (e.g. scriptable object should have fields with the same name and type as database ones), " +
                                    "except name field (which should be named entityName). " +
                                    "If \"Enable SO injecting on saving\" is turned on, values are injected when database is saved", MessageType.Info);

            GUILayout.Label("This is a legacy page. Use export/import to scriptable objects instead", BGStyle.Attention);
            
            var inject = BGSettingsEditor.Model.InjectScriptableObjects;
            BGEditorUtility.Toggle("Enable SO injecting on saving", inject, b =>
            {
                BGSettingsEditor.Model.InjectScriptableObjects = b;
                BGSettingsEditor.FireChange();
            });
            var detailedLog = BGSettingsEditor.Model.SODetailedLog;
            BGEditorUtility.Toggle("Detailed log", detailedLog, b =>
            {
                BGSettingsEditor.Model.SODetailedLog = b;
                BGSettingsEditor.FireChange();
            });

            if (SOTypes.Count == 0) BGEditorUtility.HelpBox("You do not have any ScriptableObject with required [" + BGDataBinderDatabaseGo.IdFieldName + "] string field", MessageType.Warning);
            else
            {
                var info = "" + SOTypes.Count + " [";
                for (var i = 0; i < SOTypes.Count; i++)
                {
                    var type = SOTypes[i];
                    if (i != 0) info += ", ";
                    info += type.FullName;
                }

                info += "]";
                EditorGUILayout.LabelField("Mapped classes:", info);
            }


            using (BGUsingEditor.DisableGUI(SOTypes.Count == 0))
            {
                if (BGEditorUtility.Button("Inject now!"))
                {
                    BGDBAutoMapRegistry.Instance.Invalidate();
                    lastLog = BindSO();
                }
            }

            if (string.IsNullOrEmpty(lastLog)) EditorGUILayout.LabelField("Last log:", "N/a");
            else
            {
                BGEditorUtility.Label("Last log:");
                BGEditorUtility.Log(lastLog);
            }
        }

        private List<BGDataBinderGoA> GetBinders(Type binderType)
        {
            var result = new List<BGDataBinderGoA>();
            var objects = UnityEngine.Object.FindObjectsOfType(binderType);
            if (objects != null) result.AddRange(objects.Cast<BGDataBinderGoA>());

            return result;
        }

        public static string BindSO()
        {
            if (!BGRepo.Ok)
            {
                Debug.Log("Can not bind: BGDatabase is not loaded!");
                return null;
            }

            var types = SOTypes;
            if (types.Count == 0) return null;

            var logger = new BGLogger();
            var detailedLog = BGSettingsEditor.Model.SODetailedLog;
            logger.AppendLine("Processed ScriptableObjects types count: " + types.Count);
            try
            {
                foreach (var type in types)
                {
                    FieldInfo idFieldInfo = null;
                    logger.Section("Processing " + type.FullName, () =>
                    {
                        var subLogger = new BGLogger
                        {
                            Indent = logger.Indent + 1
                        };
                        var count = BGEditorUtility.ForEachAssetOfType(type, asset =>
                        {
                            var id = BGDataBinderDatabaseGo.GetId(asset, ref idFieldInfo);

                            if (id.IsEmpty) subLogger.AppendLine("ScriptableObject at path $ has empty or invalid id ", AssetDatabase.GetAssetPath(asset));
                            else
                            {
                                var entity = BGRepo.I.GetEntity(id);
                                if (entity == null) subLogger.AppendLine("ScriptableObject at path $ has id $ of non-existent entity", AssetDatabase.GetAssetPath(asset), id);
                                else
                                {
                                    BGDBAutoMapRegistry.Instance.GetAutoMappedConfig(entity.Meta, type, true).Bind(entity, asset, detailedLog, s => subLogger.AppendLine(s));
                                    EditorUtility.SetDirty(asset);
                                }
                            }
                        });

                        logger.AppendLine("Found ScriptableObjects of type $ : $ assets", type.FullName, count);
                        logger.Append(subLogger);
                    });
                }

                logger.AppendLine("Finished.");
            }
            catch (Exception e)
            {
                if (e is ExitGUIException) throw;
                logger.AppendWarning("Exception while binding ScriptableObjects!!! $", e.Message);
                Debug.LogException(e);
            }

            return logger.Log;
        }
    }
}