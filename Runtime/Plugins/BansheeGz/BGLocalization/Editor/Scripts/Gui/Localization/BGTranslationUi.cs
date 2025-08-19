/*
<copyright file="BGTranslationUi.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGTranslationUi
    {
        private readonly BGMetaLocalizationA meta;

        private BGTranslationServiceA service;
        private BGMultiAsyncActions multiActions;
        private bool progressShown = true;
        private int errorCount;
        private GUIStyle okStyle;
        private GUIStyle errorStyle;
        private BGEntity sourceLocale;
        private List<BGEntity> destinationLocales;

        private BGFieldString serviceLangField;

        public BGTranslationUi(BGMetaLocalizationA meta)
        {
            this.meta = meta;
        }

        public bool IsRunning => multiActions != null;

        private BGField ServiceLanguageField
        {
            get
            {
                if (service == null) return null;

                //this is slow!
//                var dna = BGLocalizationDna.Instance;
//                var languageField = dna.Locale.NestedDnaMeta.Meta.GetField(service.LanguageFieldId, false);
                if (serviceLangField == null || serviceLangField.IsDeleted || serviceLangField.Name != service.LanguageFieldName)
                {
                    var addon = BGRepo.I.Addons.Get<BGAddonLocalization>();
                    if (addon == null) throw new Exception("Localization addon is not enabled");
                    serviceLangField = addon.LocalesMeta.GetField(service.LanguageFieldName, false) as BGFieldString;
                }

                return serviceLangField;
//
//                BGField<string> result = null;
//                if (languageField != null && languageField.ValueType == typeof(string)) result = (BGField<string>) languageField;
//                return result;
            }
        }

        public BGTranslationServiceA Service => service;

        public BGEntity SourceLocale => sourceLocale;

        public List<BGEntity> DestinationLocales => destinationLocales;

        public void Gui()
        {
            var style = new GUIStyle(BGStyle.Editor_label) { fontSize = 11 };
            var heightOptions = GUILayout.Height(BGEditorUtility.TableHeaderHeight);

            if (meta.FieldType != typeof(BGFieldLocaleString) && meta.FieldType != typeof(BGFieldLocaleText))
            {
                GUILayout.Label("Machine translation is not supported for this field (only string or text fields are supported)", style);
                return;
            }

            GUILayout.Label("Machine translation: ", style);

            var error = GetAddonError();
            if (error != null)
            {
                GUILayout.Label("Error: " + error, new GUIStyle(style) { normal = { textColor = Color.red } });
                return;
            }

            var addon = BGRepo.I.Addons.Get<BGAddonLocalization>();

            //running
            if (multiActions != null)
            {
                progressShown = true;
                EditorUtility.DisplayProgressBar("Please, wait", "", multiActions.Progress);
                multiActions.Tick();
            }
            else if (progressShown)
            {
                progressShown = false;
                EditorUtility.ClearProgressBar();
            }

            //----------------------------------------Model
            //--service
            var currentService = BGSettingsLocalization.Model.TranslatorService;
            var services = BGTranslationServiceA.TranslationServices;
            var serviceOptions = new List<BGTranslationServiceA> { null };
            serviceOptions.AddRange(services);
            var serviceOption = string.IsNullOrEmpty(currentService) ? 0 : serviceOptions.FindIndex(s => s != null && string.Equals(s.Name, currentService));
            if (serviceOption < 0) serviceOption = 0;
            service = serviceOptions[serviceOption];
            var serviceLanguageField = ServiceLanguageField;


            //-------- source
            var locales = addon.Locales;
            var sourceLocaleId = BGId.Parse(BGSettingsLocalization.Model.TranslationLocaleSourceId);
            var sourceList = new List<BGEntity> { null };
            var sourceIndex = 0;
            for (var i = 0; i < locales.Count; i++)
            {
                var locale = locales[i];
                sourceList.Add(locale);
                if (locale.Id == sourceLocaleId) sourceIndex = i + 1;
            }

            sourceLocale = sourceList[sourceIndex];
            var sourceLanguage = sourceLocale == null
                ? null
                : !(serviceLanguageField is BGFieldString)
                    ? null
                    : sourceLocale.Get<string>(serviceLanguageField);


            //-------- destination
            destinationLocales = BGSettingsLocalization.Model.GetDestinationLocales(locales);
            var destinationFields = "";
            foreach (var includedLocale in destinationLocales)
            {
                if (destinationFields.Length > 0) destinationFields += ",";
                destinationFields += includedLocale.Name;
            }

            //------------------------------------------- View
            //-------------status
            var errorStatus = "";
            if (service == null) errorStatus = "Translation Service is not chosen";
            else if (serviceLanguageField == null) errorStatus = "Service language field [" + service.LanguageFieldName + "] is not found";
            else if (!(serviceLanguageField is BGFieldString)) errorStatus = "Service language field [" + service.LanguageFieldName + "] has wrong type (should be string)";
            else if (service.Error != null) errorStatus = "Service error: " + service.Error;
            else if (sourceLocale == null) errorStatus = "Source locale is not defined";
            else if (sourceLanguage == null)
                errorStatus = "Service language [" + serviceLanguageField.Name + "] is not set for source locale [" + sourceLocale.Name + "]. Set it under Database->Localization";
            else if (destinationLocales.Count == 0) errorStatus = "Destination locales are not set";
            else
                foreach (var entity in destinationLocales)
                {
                    if (!string.IsNullOrEmpty(entity.Get<string>(serviceLanguageField))) continue;
                    errorStatus = "Service language is not set for destination locale [" + entity.Name + "]. Set it under Database->Localization";
                    break;
                }

            if (!string.IsNullOrEmpty(errorStatus))
                GUILayout.Label("Error: " + errorStatus, new GUIStyle(style) { normal = { textColor = BGStyle.GuiSkin == BGGuiSkin.Light ? Color.red : new Color(1f, 0.61f, 0.63f) } }, heightOptions);
            else
            {
                GUILayout.Label(sourceLocale.Name + "->" + destinationFields, style);

                if (GUILayout.Button("Run", BGStyle.Button, heightOptions)
                    && BGEditorUtility.Confirm("Are you sure you want to run machine translation?")) TryToStart(serviceLanguageField, sourceLanguage);
            }

            //-------------setup
            if (GUILayout.Button("Setup", BGStyle.Button, heightOptions)) Setup(serviceOptions, serviceOption, sourceIndex, sourceList);

            GUILayout.Space(8);
        }

        private void Setup(List<BGTranslationServiceA> serviceOptions, int serviceOption, int sourceIndex, List<BGEntity> sourceList)
        {
            var serviceLanguageField = ServiceLanguageField;
            var destinationTable = new FieldsTable(serviceLanguageField);
            var scrollView = new BGScrollView.DefaultScrollView(() =>
            {
                //============================= SERVICE
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("Service");
                    var newServiceOption = EditorGUILayout.Popup(serviceOption, serviceOptions.ConvertAll(s => s == null ? "None" : s.Name).ToArray(),
                        BGStyle.Editor_MiniPopup);
                    if (serviceOption != newServiceOption)
                    {
                        serviceOption = newServiceOption;
                        // service = newServiceOption == 0 ? null : services[newServiceOption - 1];
                        service = serviceOptions[newServiceOption];
                        BGSettingsLocalization.Model.TranslatorService = service?.Name;
                        BGSettingsEditor.FireChange();
                    }
                });

                service?.EntityViewGui();


                //============================= SOURCE LOCALE
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("Source Locale");

                    var serviceFieldProblem = !(serviceLanguageField is BGFieldString);

                    var newSourceIndex = EditorGUILayout.Popup(sourceIndex, sourceList.ConvertAll(e =>
                    {
                        if (e == null) return "None";
                        var result = e.Name;
                        if (serviceFieldProblem) return result;

                        var serviceSourceLanguage = e.Get<string>(serviceLanguageField);

                        if (!string.IsNullOrEmpty(serviceSourceLanguage)) result += "->[" + serviceSourceLanguage + "]";
                        else result += "->[Not set]";

                        return result;
                    }).ToArray(), BGStyle.Editor_MiniPopup, GUILayout.Width(100));

                    if (newSourceIndex != sourceIndex)
                    {
                        sourceIndex = newSourceIndex;
                        var locale = sourceList[newSourceIndex];
                        var newId = locale?.Id ?? BGId.Empty;
                        BGSettingsLocalization.Model.TranslationLocaleSourceId = newId.ToString();
                        BGSettingsEditor.FireChange();
                    }
                });

                //============================= DESTINATION LOCALE
                BGEditorUtility.Toggle("Only if target value is empty", BGSettingsLocalization.Model.TranslateOnlyIfDestinationIsEmpty, b =>
                {
                    BGSettingsLocalization.Model.TranslateOnlyIfDestinationIsEmpty = b;
                    BGSettingsEditor.FireChange();
                });
                // GUILayout.Space(8);
                destinationTable.Gui();

                /*
                BGEditorUtility.Horizontal(() =>
                {
                    BGEditorUtility.Label("Target locales");
                    if (BGEditorUtility.Button(destinationFields, 140))
                    {
                        var table = new FieldsTable(serviceLanguageField);

                        BGPopup.Popup("Destination locales", 500, 500, popup2 => table.Gui());
                    }
                });
                */
            }, false, false);

            BGPopup.Popup("Translation", 400, 400, popup =>
            {
                scrollView.Gui();
            });
        }

        private void TryToStart(BGField serviceLanguageField, string sourceLanguage)
        {
            BGEditorUtility.ResetHotControl();

            //run
            multiActions = new BGMultiAsyncActions(() =>
            {
                multiActions = null;
                BGEditorUtility.ExitIf(errorCount > 0, "$ errors while translating: see log for more details", errorCount);
            });
            var sourceField = meta.GetField(sourceLocale.Name, false);
            BGEditorUtility.ExitIf(sourceField == null, "Can not find field for source locale [$]", sourceLocale.Name);
            foreach (var destination in destinationLocales)
            {
                var destinationField = meta.GetField(destination.Name);
                var destinationLanguage = destination.Get<string>(serviceLanguageField);
                var request = new BGTranslationServiceA.TranslateRequest(sourceLanguage, destinationLanguage);

                meta.ForEachEntity(entity =>
                {
                    var sourceValue = entity.Get<string>(sourceField);
                    if (string.IsNullOrEmpty(sourceValue)) return;

                    if (BGSettingsLocalization.Model.TranslateOnlyIfDestinationIsEmpty && !string.IsNullOrEmpty(entity.Get<string>(destinationField))) return;

                    request.AddText(entity.Id, sourceValue);
                });

                if (request.CountText == 0) continue;

                multiActions.AddAction(() =>
                {
                    service.Translate(request, () =>
                    {
                        request.ForEachError((id, err) =>
                        {
                            errorCount++;
                            Debug.Log("Error: " + err);
                        });
                        request.ForEachResult((id, result) =>
                        {
                            meta[id].Set(destinationField, result);
                        });
                        multiActions.Next();
                    });
                });
            }

            errorCount = 0;
            if (multiActions.CountAction == 0)
            {
                multiActions = null;
                BGEditorUtility.Exit("Nothing to translate.");
            }
            else multiActions.Start();
        }

        /*
        private void ShowStatus(string status, bool isError = true)
        {
            BGEditorUtility.Assign(ref okStyle, () => new GUIStyle {normal = {textColor = new Color(0f, 0.64f, 0.15f)}});
            BGEditorUtility.Assign(ref errorStyle, () => new GUIStyle {normal = {textColor = Color.red}});

            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.Label("Status", LabelWidth);
                GUILayout.Label(status, isError ? errorStyle : okStyle);
            });
        }
        */

        private static string GetAddonError()
        {
            var addon = BGRepo.I.Addons.Get<BGAddonLocalization>();
            string error = null;
            if (addon == null) error = "Localization addon is not enabled";
            else
            {
                if (addon.CountLocales < 2) error = "You need at least 2 locales to use translation service";
            }

            return error;
        }

        public void Translate(BGId entityId, string targetLocale)
        {
            BGEditorUtility.ExitIf(multiActions != null, "Translating is currently running");
            BGEditorUtility.ExitIf(service == null, "Service is not chosen");
            BGEditorUtility.ExitIf(!string.IsNullOrEmpty(service.Error), "Service error: " + service.Error);
            BGEditorUtility.ExitIf(sourceLocale == null, "Source locale is not chosen");
            BGEditorUtility.ExitIf(destinationLocales == null || destinationLocales.Count == 0, "Destination locale is not chosen");

            var serviceLanguageField = ServiceLanguageField;
            BGEditorUtility.ExitIf(serviceLanguageField == null, "Service language field is not set (Settings->Translation)");
            var sourceLanguage = sourceLocale.Get<string>(serviceLanguageField);
            BGEditorUtility.ExitIf(string.IsNullOrEmpty(sourceLanguage), "Service source language is not set, no mapping for [$] locale (Database->Localization)", sourceLocale.Name);

            List<string> destinationLanguages;
            List<BGEntity> destinationLocalesList;
            if (targetLocale == null)
            {
                destinationLanguages = new List<string>(destinationLocales.Count);
                destinationLocalesList = destinationLocales;
                foreach (var destinationLocale in destinationLocales)
                {
                    var destinationLanguage = destinationLocale.Get<string>(serviceLanguageField);
                    BGEditorUtility.ExitIf(string.IsNullOrEmpty(destinationLanguage), "Service destination language is not set, no mapping for [$] locale (Database->Localization)",
                        destinationLocale.Name);
                    destinationLanguages.Add(destinationLanguage);
                }
            }
            else
            {
                destinationLanguages = new List<string>(1);
                destinationLocalesList = new List<BGEntity>(1);
                var destinationLocale = destinationLocales.Find(e => string.Equals(e.Name, targetLocale));
                BGEditorUtility.ExitIf(destinationLocale == null, "Can not find destination locale $", targetLocale);
                var destinationLanguage = destinationLocale.Get<string>(serviceLanguageField);
                BGEditorUtility.ExitIf(string.IsNullOrEmpty(destinationLanguage), "Service destination language is not set, no mapping for [$] locale (Database->Localization)",
                    destinationLocale.Name);

                destinationLocalesList.Add(destinationLocale);
                destinationLanguages.Add(destinationLanguage);
            }

            var entity = meta[entityId];
            BGEditorUtility.ExitIf(entity == null, "Entity is null ");
            foreach (var destinationLocale in destinationLocalesList) BGEditorUtility.ExitIf(!meta.HasField(destinationLocale.Name), "Field [$] for locale is not found ", destinationLocale.Name);

            var sourceValue = entity.Get<string>(sourceLocale.Name);
            BGEditorUtility.ExitIf(string.IsNullOrEmpty(sourceValue), "Source value is null ");

            errorCount = 0;
            multiActions = new BGMultiAsyncActions(() =>
            {
                multiActions = null;
                BGEditorUtility.ExitIf(errorCount > 0, "$ errors while translating: see log for more details", errorCount);
            });

            BGEditorUtility.ResetHotControl();
            var request = new BGTranslationServiceA.TranslateRequest(sourceLanguage);
            for (var i = 0; i < destinationLanguages.Count; i++)
            {
                var destinationLanguage = destinationLanguages[i];
                var destinationLocale = destinationLocalesList[i];
                var fieldId = meta.GetFieldId(destinationLocale.Name);
                request.AddText(fieldId, sourceValue, destinationLanguage);
            }

            multiActions.AddAction(() =>
            {
                service.Translate(request, () =>
                {
                    request.ForEachError((id, err) =>
                    {
                        errorCount++;
                        Debug.Log("Error: " + err);
                    });
                    request.ForEachResult((id, result) =>
                    {
                        entity.Set(id, result);
                    });
                    multiActions.Next();
                });
            });

            multiActions.Start();
        }

        //fields for inclusion
        private class FieldsTable : BGTableView<BGEntity>
        {
//            private readonly List<BGEntity> localesList = new List<BGEntity>();
            private readonly List<BGEntity> includedLocalesList = new List<BGEntity>();

            public FieldsTable(BGField languageField) : base("Target locales", null)
            {
                UseScrollView = true;

                var addon = BGRepo.I.Addons.Get<BGAddonLocalization>();

                Provider = () =>
                {
                    var sourceLocaleId = BGId.Parse(BGSettingsLocalization.Model.TranslationLocaleSourceId);
                    return sourceLocaleId.IsEmpty ? addon.Locales : addon.Locales.Where(entity => entity.Id != sourceLocaleId).ToList();
                };
                includedLocalesList.AddRange(BGSettingsLocalization.Model.GetDestinationLocales(addon.Locales));

                Add(new ColumnString("Name", e => e.Name)
                {
                    GetWidth = () => 200
                });
                if (languageField is BGFieldString)
                    Add(new ColumnString("Service Language", e => e.Get<string>(languageField))
                    {
                        GetWidth = () => 100
                    });

                Add(new ColumnBool("Included", e => includedLocalesList.Contains(e), (e, val) =>
                {
                    if (val) BGSettingsLocalization.Model.AddTranslationDestinationLocale(e.Id);
                    else BGSettingsLocalization.Model.RemoveTranslationDestinationLocale(e.Id);


                    includedLocalesList.Clear();
                    includedLocalesList.AddRange(BGSettingsLocalization.Model.GetDestinationLocales(addon.Locales));
                })
                {
                    GetWidth = () => 60
                });
            }

            protected override void AdditionalHeader()
            {
                BGEditorUtility.Horizontal(BGStyle.TableBack, () =>
                {
                    if (BGEditorUtility.Button("Select all"))
                    {
                        var addon = BGRepo.I.Addons.Get<BGAddonLocalization>();

                        addon.Locales.ForEach(e => BGSettingsLocalization.Model.AddTranslationDestinationLocale(e.Id));
                        includedLocalesList.Clear();
                        includedLocalesList.AddRange(BGSettingsLocalization.Model.GetDestinationLocales(addon.Locales));
                        GUIUtility.ExitGUI();
                    }

                    if (BGEditorUtility.Button("Unselect all"))
                    {
                        var addon = BGRepo.I.Addons.Get<BGAddonLocalization>();
                        addon.Locales.ForEach(e => BGSettingsLocalization.Model.RemoveTranslationDestinationLocale(e.Id));
                        includedLocalesList.Clear();
                        includedLocalesList.AddRange(BGSettingsLocalization.Model.GetDestinationLocales(addon.Locales));
                        GUIUtility.ExitGUI();
                    }
                });
            }
        }
    }
}