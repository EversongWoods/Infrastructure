/*
<copyright file="BGValidation.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static partial class BGValidation
    {
        private const int MaxEntities = 20000;

        private const int MaxErrorInTooltip = 10;

        private static readonly BGIdDictionary<BGValidationLog> MetaId2MetaLog = new BGIdDictionary<BGValidationLog>();
        private static readonly BGIdDictionary<BGValidationLog> EntityId2EntityLog = new BGIdDictionary<BGValidationLog>();
        private static readonly BGIdDictionary<BGValidationLog> FieldId2FieldLog = new BGIdDictionary<BGValidationLog>();

        private static readonly BGValidationLog DatabaseLog = new BGValidationLog();
        private static readonly BGValidationLog SceneLog = new BGValidationLog();

        private static bool @on;
        private static bool filterOn;
        private static GUIContent validationGuiContent;
        private static bool dirty = true;

        private static GUIContent settingsErrorContent;
        private static GUIContent databaseErrorContent;
        private static GUIContent sceneExplorerErrorContent;

        public static bool On => @on;

        //=================================================================================================================
        //                      Controls
        //=================================================================================================================

        public static void ControlsGui(BGTabbedView tabbedView)
        {
            if (dirty) Validate();
            AssignContent();
            var pressed = GUILayout.Button(validationGuiContent, /*@on ? new GUIStyle(BGStyle.Button) {normal = {textColor = Color.red}} :*/ BGStyle.Button, GUILayout.Width(20));
            if (BGEditorUtility.EventIsRepaint)
            {
                var lastRect = GUILayoutUtility.GetLastRect();
                var texture = @on ? BGBinaryResources.BGValOn.Texture : BGBinaryResources.BGValOff.Texture;
                GUI.DrawTexture(BGEditorUtility.Fit(lastRect, new Vector2(texture.width, texture.height)), texture);
            }

            if (!pressed) return;

            if (!@on && BGRepo.I.CountEntities > MaxEntities) BGEditorUtility.Exit("Repo is too big for validation.");

            dirty = true;
            @on = !@on;
            AssignContent(true);
            AttachListeners();

            if (!@on) tabbedView.ClearDecorations();

            BGEditorUtility.ExitGui();
        }

        private static void AttachListeners()
        {
            if (on) BGRepo.I.Events.OnAnyChange += MarkDirty;
            else BGRepo.I.Events.OnAnyChange -= MarkDirty;
        }

        private static void MarkDirty(object sender, BGEventArgsAnyChange e)
        {
            dirty = true;
        }

        private static void AssignContent(bool force = false)
        {
            if (force) validationGuiContent = null;
            BGEditorUtility.Assign(ref validationGuiContent, () => new GUIContent(
                // "Validation " + (@on ? "on" : "off"),
                "",
                "Validation let you highlight records/GameObjects, which are not valid. " +
                "Both 'Database' and 'Scene Explorer' support highlighting of not valid records/GameObjects."));
        }

        public static void ShowTabsErrors(BGTabbedView tabbedView)
        {
            if (!On) return;

            if (!BGRepo.Ok || !BGSettingsEditor.Ok)
                //settings
                ShowSettingsError(tabbedView);
            else
            {
                //clear settings error if any
                tabbedView.DecorateTab(false, 7, ref settingsErrorContent, null);

                //database
                ShowDatabaseError(tabbedView);

                //scene
                ShowSceneError(tabbedView);
            }
        }

        private static void ShowErrors(BGTabbedView tabbedView)
        {
            if (!BGRepo.Ok || !BGSettingsEditor.Ok)
                //settings
                ShowSettingsError(tabbedView);
            else
            {
                //clear settings error if any
                tabbedView.DecorateTab(false, 7, ref settingsErrorContent, null);

                //database
                ShowDatabaseError(tabbedView);

                //scene
                ShowSceneError(tabbedView);
            }
        }

        private static void ClearDecoration(BGTabbedView tabbedView)
        {
            tabbedView.ClearDecorations();
        }

        //=================================================================================================================
        //                      Validate
        //=================================================================================================================

        //This is very expensive function!
        public static void Validate()
        {
            dirty = false;
            if (!On) return;

            if (BGRepo.I.CountEntities > MaxEntities)
            {
                @on = false;
                return;
            }

            Clear();

            BGRepo.I.ForEachMeta(meta =>
            {
                var metaLog = GetLog(meta.Id, MetaId2MetaLog);
                var metaValidator = BGMetaEntityValidator.GetValidator(meta);
                metaValidator.Start(DatabaseLog, metaLog);

                var fieldValidators = new BGFieldValidator[meta.CountFields];
                var fieldLogs = new BGValidationLog[meta.CountFields];
                for (var i = 0; i < fieldValidators.Length; i++)
                {
                    var field = meta.GetField(i);
                    fieldValidators[i] = BGFieldValidator.GetValidator(field);
                    fieldLogs[i] = new BGValidationLog();
                    FieldId2FieldLog[field.Id] = fieldLogs[i];
                }

                var keyValidators = new BGKeyValidator[meta.CountKeys];
                for (var i = 0; i < keyValidators.Length; i++)
                {
                    var key = meta.GetKey(i);
                    keyValidators[i] = new BGKeyValidator(key);
                }

                meta.ForEachEntity(entity =>
                {
                    metaValidator.Validate(entity, DatabaseLog, metaLog);

                    BGValidationLog entityLog = null;
                    for (var i = 0; i < fieldValidators.Length; i++)
                    {
                        var fieldValidator = fieldValidators[i];
                        fieldValidator.Validate(entity, () =>
                        {
                            if (entityLog == null) entityLog = GetLog(entity.Id, EntityId2EntityLog);
                            return new[] { DatabaseLog, metaLog, fieldLogs[i], entityLog };
                        });
                    }

                    for (var i = 0; i < keyValidators.Length; i++)
                    {
                        var keyValidator = keyValidators[i];
                        keyValidator.Validate(entity, () =>
                        {
                            if (entityLog == null) entityLog = GetLog(entity.Id, EntityId2EntityLog);
                            return new[] { entityLog };
                        });
                    }
                });

                foreach (var keyValidator in keyValidators) keyValidator.Finish(DatabaseLog, metaLog);

                metaValidator.Finish(DatabaseLog, metaLog);
            });

            var goList = Object.FindObjectsOfType<BGEntityGo>();
            if (goList != null)
                foreach (var go in goList)
                    if (go.Entity == null)
                        SceneLog.Add("Game object [$] does not define Entity", go.gameObject.name);

            var bindersList = Object.FindObjectsOfType<BGDataBinderGoA>();
            if (bindersList != null)
                foreach (var binder in bindersList)
                {
                    var binderError = binder.Error;
                    if (binderError != null) SceneLog.Add("Binder error: $", binderError);
                }
        }

        private static void Clear()
        {
            MetaId2MetaLog.Clear();
            EntityId2EntityLog.Clear();
            FieldId2FieldLog.Clear();

            DatabaseLog.Clear();
            SceneLog.Clear();
        }

        public static bool IsEntityValid(BGEntity entity)
        {
            if (!EntityId2EntityLog.TryGetValue(entity.Id, out var log)) return true;
            return !log.HasError;
        }

        //=================================================================================================================
        //                      Tabs
        //=================================================================================================================
        private static void ShowDatabaseError(BGTabbedView tabbedView)
        {
            tabbedView.DecorateTab(DatabaseLog.HasError, 0, ref databaseErrorContent, BGBinaryResources.BGNotValid.Texture);
        }

        private static void ShowSettingsError(BGTabbedView tabbedView)
        {
            var log = new BGValidationLog();
            log.Add("Error in settings");
            tabbedView.DecorateTab(true, 7, ref settingsErrorContent, BGBinaryResources.BGNotValid.Texture);
        }

        private static void ShowSceneError(BGTabbedView tabbedView)
        {
            tabbedView.DecorateTab(SceneLog.HasError, 3, ref sceneExplorerErrorContent, BGBinaryResources.BGNotValid.Texture);
        }

        //=================================================================================================================
        //                      Individual
        //=================================================================================================================
        public static BGValidationLog GetFieldLog(BGId fieldId)
        {
            return BGUtil.Get(FieldId2FieldLog, fieldId);
        }


        public static void ShowMetaValid(BGId metaId)
        {
            ShowError(metaId, MetaId2MetaLog);
        }

        public static void ShowFieldValid(BGId fieldId, bool atRectStart = false)
        {
            ShowError(fieldId, FieldId2FieldLog, atRectStart);
        }

        public static void ShowEntityValid(BGId entityId)
        {
            ShowError(entityId, EntityId2EntityLog);
        }

        private static void ShowError(BGId id, Dictionary<BGId, BGValidationLog> id2Log, bool atRectStart = false)
        {
            if (!On || !BGEditorUtility.EventIsRepaint) return;

            var log = BGUtil.Get(id2Log, id);
            if (log == null || !log.HasError) return;

            Show(GetErrorRectFromLastRect(atRectStart), log);
        }

        public static Rect GetErrorRectFromLastRect(bool atRectStart = false)
        {
            var lastRect = GUILayoutUtility.GetLastRect();
            var result = new Rect(lastRect) { x = lastRect.xMax - BGEditorUtility.MinRowHeight, width = BGEditorUtility.MinRowHeight, height = BGEditorUtility.MinRowHeight };
            if (atRectStart) result.x = lastRect.x;
            return result;
        }

        public static void Show(Rect rect, BGValidationLog log)
        {
            var tooltip = log.ToString(MaxErrorInTooltip);
            GUI.Label(rect, new GUIContent("", BGBinaryResources.BGNotValid.Texture, tooltip));
        }

        private static BGValidationLog GetLog(BGId id, BGIdDictionary<BGValidationLog> id2Log)
        {
            var log = BGUtil.Get(id2Log, id);
            if (log == null)
            {
                log = new BGValidationLog();
                id2Log.Add(id, log);
            }
            // else log.Clear();

            return log;
        }
    }
}