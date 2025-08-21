/*
<copyright file="BGPaneLocalizationSettings.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneLocalizationSettings : BGView
    {
        private readonly BGMetaLocalizationSettings meta;
        private readonly BGEntityViewContext context;
        private readonly BGTableLocales table;
        private bool skipMouseMove;

        public BGPaneLocalizationSettings(BGMetaLocalizationSettings meta, BGEntityViewContext context)
        {
            this.meta = meta;
            this.context = context;
            if (meta.CountEntities == 0) meta.NewEntity();
            var localizationEntity = meta[0];

            table = new BGTableLocales(BGLocalizationDna.Instance.Locale.NestedDnaMeta.MetaAs<BGMetaNested>(), context, () =>
            {
                skipMouseMove = true;
            }, localizationEntity);
        }

        public override void Gui()
        {
            var eType = Event.current.type;
            if (skipMouseMove && (eType == EventType.MouseMove || eType == EventType.Repaint))
            {
                //UGLY HACKING: ExitGUI DOES NOT help to avoid MouseMove or Repaint event after adding locale!!
                skipMouseMove = false;
                GUIUtility.ExitGUI();
            }

            // BGEditorUtility.HelpBox("This is settings for localization addon. Manage your locales here.", MessageType.Info);

            /*
            var fieldContext = new BGFieldViewContext(200, BGEditorUtility.MinRowHeight, 0, 1);
            meta.ForEachField(field =>
            {
                if (field is BGFieldEntityName) return;
                if (field.Id == BGLocalizationDna.Instance.Locale.Field.Id) return;

                BGEditorUtility.Horizontal(() =>
                {
                    EditorGUILayout.LabelField(field.Name, GUILayout.Width(EditorGUIUtility.labelWidth));
                    BGFieldManagerA.GetManager(field.GetType()).Edit(context, field, entity, fieldContext);
                });
            });
            */

            table.Gui();
        }

        private class BGTableLocales : BGTableEntities
        {
            private readonly List<BGTranslationServiceA.Language> languagesList = new List<BGTranslationServiceA.Language>();
            private string newLocale;
            private Action repaintRequest;
            private readonly BGEntity localizationEntity;

            private readonly BGFieldRelationSingle currentField;
            // private readonly BGFieldViewContext currentFieldContext;
            // private readonly BGEntityViewContext currentFieldEntityContext;

            public BGTableLocales(BGMetaNested meta, BGEntityViewContext context, Action repaintRequest, BGEntity localizationEntity) : base(meta, context)
            {
                //after locale deletion GUI is not updating properly!!
                // GetColumn(1).IsDisabled = entity => true;
                this.repaintRequest = repaintRequest;
                this.localizationEntity = localizationEntity;
                if (localizationEntity != null) currentField = localizationEntity.Meta.GetField(BGLocalizationDna.FieldCurrent, false) as BGFieldRelationSingle;
                // currentFieldContext = new BGFieldViewContext(100, 18, 0, 1);
                // currentFieldEntityContext=new BGEntityViewContext(BGEntityViewContext.ModeEnum.Editor, null);

                BatchNotAllowed = true;
                SettingsNotAllowed = true;
            }

            public override void AddEntity()
            {
                var transferFocus = new BGTableFocusController.TransferFocus();
                BGPopup.Popup("Add locale", 300, 80, popup =>
                {
                    transferFocus.Start();
                    newLocale = EditorGUILayout.TextField("Locale name (8 chars max)", newLocale, BGStyle.Editor_textField);
                    transferFocus.End();
                    BGEditorUtility.Horizontal(() =>
                    {
                        GUILayout.FlexibleSpace();
                        if (BGEditorUtility.Button("Create"))
                        {
                            if (!BGEditorUtility.CatchException(() => BGRepo.I.Addons.Get<BGAddonLocalization>().Add(newLocale)))
                            {
                                popup.Close();
                                repaintRequest();
                            }
                        }
                    });
                });
            }

            public override void OnHeaderDraw()
            {
                GUILayout.Label("Manage your locales here", new GUIStyle(BGStyle.Attention) { fontSize = 11 }, GUILayout.Height(BGEditorUtility.TableHeaderHeight));
                if (currentField == null) return;


                GUILayout.Space(8);
                GUILayout.Label("Current locale", new GUIStyle(BGStyle.Editor_label) { fontSize = 11 }, GUILayout.Height(BGEditorUtility.TableHeaderHeight));
                // BGFieldManagerA.GetManager(currentField.GetType()).Edit(currentFieldEntityContext, currentField, localizationEntity, currentFieldContext);
                var locale = currentField[localizationEntity.Index];
                if (!GUILayout.Button(locale == null ? "[None]" : locale.Name, BGStyle.Button, GUILayout.Height(BGEditorUtility.TableHeaderHeight))) return;

                var manager = BGMetaManagerA.GetManager(Meta.GetType());
                var choser = manager.GetEntityChoser(Meta);

                if (locale != null) choser.Selected = locale;

                var closeRequested = false;
                choser.OnSelect = e =>
                {
                    currentField[localizationEntity.Index] = e;
                    closeRequested = true;
                };
                BGPopup.Popup("Choose entity", 600, 600, popup =>
                {
                    choser.Gui();

                    if (closeRequested) popup.Close();
                });
            }

            public override BGEntity NewEntity() => throw new NotImplementedException();

            public override void OnHeaderClick(int index)
            {
            }

            public override void AddColumns()
            {
                Renderer.Clear();
                
                // Id
                Renderer.Add(new BGTableEntitiesColumn(Meta, new BGTableView<BGEntity>.ColumnId("Id", o => o.Id)
                {
                    GetWidth = () => BGSettingsEditor.Model.GetColumnWidthId(Meta.Id),
                    SetWidth = i => BGSettingsEditor.Model.SetColumnWidthId(Meta.Id, i)
                }));

                var list = new List<BGTableEntitiesColumn>();
                new BGColumnsProvider(this, GetColumn).AddFieldsColumns(list);
                foreach (var column in list) Renderer.Add(column);

                // Del service column
                Renderer.Add(new BGTableEntitiesColumn(Meta, new BGTableView<BGEntity>.ColumnWithButton("D", () => BGStyle.ButtonDelete, entity => "", entity =>
                {
                    BGEditorUtility.Confirm("Deleting locale [" + entity.Name + "] will delete ALL localization data for this locale! Are you sure?", () =>
                    {
                        BGRepo.I.Addons.Get<BGAddonLocalization>().Delete(entity.Name);
                        MarkDataDirty();
                        BGRepoWindow.RepaintInstance();
                        repaintRequest();
                    });
                })
                {
                    IsServiceColumn = true,
                    GetWidth = () => BGEditorUtility.MinRowHeight
                }));
            }

            private BGTableView<BGEntity>.Column GetColumn(BGField field, BGFieldManagerA editor)
            {
                switch (field)
                {
                    case BGFieldEntityName _:
                        return new DisabledNameColumn(Context, field, editor, EntitySelection, DataProtectionUi, new BGKeyboardNavigationHolder(null)){rowHighLighter = rowHighLighter};
                    /* && !string.Equals("name", field.Name)*/
                    case BGFieldString _:
                    {
                        var services = BGTranslationServiceA.TranslationServices;
                        foreach (var service in services)
                        {
                            var fieldName = service.LanguageFieldName;
                            if (!string.Equals(field.Name, fieldName)) continue;

                            var column = new BGTableView<BGEntity>.ColumnWithButton(field.Name, () => BGStyle.CellButton, entity => entity.Get<string>(field), entity =>
                            {
                                var error = service.Error;
                                BGEditorUtility.ExitIf(!string.IsNullOrEmpty(error), service.Name + " is not set properly: error=" + error);

                                BGPopup.Popup("", 400, 100, popup =>
                                {
                                    var languages = service.Languages;
                                    if (languages.Count == 0)
                                    {
                                        BGEditorUtility.Label(service.ExecutionError != null ? "Error:" + service.ExecutionError : "Languages are loading, please wait...");
                                        popup.Repaint();
                                    }
                                    else
                                    {
                                        languagesList.Clear();
                                        languagesList.AddRange(languages);
                                        languagesList.Sort((l1, l2) => l1.code[0].CompareTo(l2.code[0]));

                                        var value = entity.Get<string>(field);
                                        var index = languagesList.FindIndex(s => string.Equals(value, s.code));

                                        BGEditorUtility.Horizontal(() =>
                                        {
                                            BGEditorUtility.Label("Language");
                                            string message;
                                            if (index < 0) message = "None";
                                            else
                                            {
                                                var lang = languagesList[index];
                                                message = lang.code + " : " + lang.language;
                                            }

                                            if (BGEditorUtility.Button(message))
                                            {
                                                var menu = new GenericMenu();
                                                for (var i = 0; i < languagesList.Count; i++)
                                                    menu.AddItem(GetLanguageMenuItem(languagesList[i]), index == i, data =>
                                                    {
                                                        var newValue = (int)data;
                                                        var newLang = languagesList[newValue].code;
                                                        entity.Set(field, newLang);
                                                        popup.Close();
                                                    }, i);

                                                menu.ShowAsContext();
                                            }
                                        });


/*
                                        var newIndex = EditorGUILayout.Popup("Language", index, list.ToArray());
                                        if (index != newIndex)
                                        {
                                            var newValue = newIndex == 0 ? null : languages[newIndex - 1];
                                            entity.Set(field, newValue);
                                            popup.Close();
                                        }
*/
                                    }
                                });
                            });

                            BGColumnsProvider.AssignColumnWidthHandlers(column, Meta, field.Id);
                            return column;
                        }

                        break;
                    }
                }

                return null;
            }

            private static GUIContent GetLanguageMenuItem(BGTranslationServiceA.Language language)
            {
                var firstChar = char.ToUpper(language.code[0]);
                var folder = "";
                if (firstChar >= 'A' && firstChar <= 'D') folder = "A-D";
                else if (firstChar >= 'E' && firstChar <= 'J') folder = "E-J";
                else if (firstChar >= 'K' && firstChar <= 'N') folder = "K-N";
                else if (firstChar >= 'O' && firstChar <= 'T') folder = "O-T";
                else if (firstChar >= 'U' && firstChar <= 'Z') folder = "U-Z";
                return new GUIContent(folder + "/" + language.code + " : " + language.language);
            }

            private class DisabledNameColumn : BGColumnField
            {
                public DisabledNameColumn(BGEntityViewContext Context, BGField field, BGFieldManagerA editor, BGEntitySelection selection, BGDataProtectionUI protectionUi, 
                    BGKeyboardNavigationHolder keyboardNavigationProvider)
                    : base(Context, field, editor, selection, protectionUi, null, keyboardNavigationProvider)
                {
                }

                public override void OnGui(BGEntity entity, BGFieldViewContext viewContext)
                {
                    var style = viewContext.Last ? BGStyle.CellNoValue : BGStyle.CellNoValueLB;
                    style = new GUIStyle(style) { normal = { textColor = Color.gray } };
                    GUILayout.Label(entity.Name, style, viewContext.Options);
                }
            }
        }
    }
}