/*
<copyright file="BGDeltaManager.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.IO;
using Origine.BGDatabase;
using Origine.BGDatabase.Editor;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGDeltaManager
    {
        private static bool deltaAdded;

        public static bool IndicatorOn => Ok && !Application.isPlaying && !BGUtil.IsAboutToStartInEditor;

        public static bool Ok => Error == null;

        public static string Error
        {
            get
            {
                if (!BGSettingsEditor.OkWithLoad) return "Settings not loaded";
                var settingsEditorModel = BGSettingsEditor.Model;
                if (!settingsEditorModel.DeltaMode) return "Delta mode is disabled";
                if (string.IsNullOrEmpty(settingsEditorModel.DeltaPath)) return "Delta file is not set";
                if (!File.Exists(settingsEditorModel.DeltaPath)) return "Delta file does not exist";
                return null;
            }
        }

        private static BGRepo savedRepo;

        public static BGRepo SavedRepo
        {
            get
            {
                if (savedRepo != null) return savedRepo;
                savedRepo = new BGRepo();
                savedRepo.Load(File.ReadAllBytes(BGRepoSaver.DatabaseAssetPath));
                return savedRepo;
            }
        }

        private static Texture addedTexture;

        public static Texture TextureAdded
        {
            get
            {
                Color color;
                switch (BGStyle.GuiSkin)
                {
                    case BGGuiSkin.Light:
                        color = new Color(0f, 1f, 0f, 0.07f);
                        break;
                    case BGGuiSkin.Dark:
                        color = new Color(0.36f, 1f, 0.67f, 0.24f);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                return BGEditorUtility.GetTexture(ref addedTexture, color);
            }
        }


        private static Texture changedTexture;

        public static Texture TextureChanged
        {
            get
            {
                Color color;
                switch (BGStyle.GuiSkin)
                {
                    case BGGuiSkin.Light:
                        color = new Color(0f, 0.02f, 1f, 0.07f);
                        break;
                    case BGGuiSkin.Dark:
                        color = new Color(0.78f, 0.47f, 1f, 0.4f);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }

                return BGEditorUtility.GetTexture(ref changedTexture, color);
            }
        }

        public static bool IsAdded(BGEntity entity)
        {
            var meta = SavedRepo.GetMeta(entity.MetaId);
            if (meta == null) return false;
            return !meta.HasEntity(entity.Id);
        }

        public static bool IsChanged(BGField field, BGEntity entity, BGField savedField, ref int savedEntityIndex)
        {
            if (entity == null || field == null || savedField == null) return false;

            var savedEntity = savedField.Meta.GetEntity(entity.Id);
            if (savedEntity == null) return false;
            savedEntityIndex = savedEntity.Index;

            return !field.AreStoredValuesEqual(savedField, entity.Index, savedEntityIndex);
        }


        public static void OnSave(string databaseAssetPath)
        {
            if (BGEditorPrefs.RepoAutosave)
            {
                Debug.LogError("BGDatabase: Repo autosave is not supported. Please select Settings->Saving and toggle off 'Repo autosave' parameter");
                return;
            }

            BGEditorUtility.ExitIf(Application.isPlaying, "Can not save delta in playmode");
            BGEditorUtility.ExitIf(!deltaAdded, "Unexpected error: can not save delta file because it was not loaded: try to Reload database");

            var savedRepo = new BGRepo();
            savedRepo.Load(File.ReadAllBytes(databaseAssetPath));

            var delta = BGRepoDelta.Create(savedRepo, BGRepo.I);
            var data = delta.Save();
            File.WriteAllBytes(BGSettingsEditor.Model.DeltaPath, data);
        }

        public static void OnEnable()
        {
            LoadDelta();
        }

        public static void OnLoad()
        {
            deltaAdded = false;
//        Debug.Log("OnLoad! " + EditorApplication.isPlayingOrWillChangePlaymode + " " + EditorApplication.isPlaying);
            LoadDelta();
        }

        private static void LoadDelta()
        {
            if (!Ok || !BGRepo.Ok) return;
            if (deltaAdded) return;
            if (Application.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isPlaying) return;
//        Debug.Log("Loading delta! ");
            try
            {
                var addon = BGRepo.I.Addons.Get<BGAddonModding>();
                var delta = BGRepoDelta.LoadStatic(File.ReadAllBytes(BGSettingsEditor.Model.DeltaPath));
                BGRepo.I.Events.WithEventsDisabled(() => { delta.ApplyTo(BGRepo.I, addon?.RepoProtection); });

                deltaAdded = true;
            }
            catch (Exception e)
            {
                if (e is ExitGUIException) throw;
                deltaAdded = false;
                Debug.Log("Can not load delta file! see exception below");
                Debug.LogException(e);
            }
        }

        public static void Unload()
        {
            savedRepo = null;
            BGRepo.Load();
        }

        public static void Load()
        {
            savedRepo = null;
            BGRepo.Load();
            LoadDelta();
        }

        public static void GetStatistics(BGId metaId, out int added, out int updated, out int deleted)
        {
            added = updated = deleted = 0;
            var savedMeta = SavedRepo.GetMeta(metaId);
            if (savedMeta == null) return;
            var meta = BGRepo.I[metaId];
            if (meta == null) return;

            var count = meta.CountEntities;
            for (var i = 0; i < count; i++)
            {
                var e = meta.GetEntity(i);
                var e2 = savedMeta.GetEntity(e.Id);
                if (e2 == null) added++;
                else if (BGRepoDeltaUtils.IsChanged(e, e2)) updated++;
            }


            count = savedMeta.CountEntities;
            for (var i = 0; i < count; i++)
            {
                var e = savedMeta.GetEntity(i);
                if (BGRepoDeltaUtils.IsDeleted(meta, e.Id)) deleted++;
            }
        }

        public static void ResetStyles()
        {
            addedTexture = null;
            changedTexture = null;
        }
    }
}