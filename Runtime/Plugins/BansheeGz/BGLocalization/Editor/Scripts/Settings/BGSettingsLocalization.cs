/*
<copyright file="BGSettingsLocalization.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public partial class BGSettingsLocalization : BGEditorSettingsI
    {
        public static BGSettingsLocalization Model => BGSettingsEditor.Get<BGSettingsLocalization>();

        public string TranslationLocaleSourceId;
        public string TranslationLocaleDestinationIds;

        public bool TranslateOnlyIfDestinationIsEmpty;
        public string TranslatorService;

        //watson
        public string WatsonTranslatorUser;

        public string WatsonTranslatorPassword;

        public string WatsonTranslatorUrl;
//        public string WatsonLanguageField;

        //yandex
        public string YandexAPIKey;
//        public string YandexLanguageField;

        public string AmazonKey;
        public string AmazonSecret;
        
        //ollama
        public string OllamaUrl = "http://localhost:11434/api";
        public string OllamaModel;
        public int OllamaKeepAlive = 600;
        public int OllamaSeed;

        public void BeforeSave()
        {
        }

        public void AddTranslationDestinationLocale(BGId id)
        {
            if (id.IsEmpty) return;
            if (string.IsNullOrEmpty(TranslationLocaleDestinationIds)) TranslationLocaleDestinationIds = id.ToString();
            else
            {
                var addon = BGRepo.I.Addons.Get<BGAddonLocalization>();
                if (addon == null) return;
                var locales = addon.Locales;

                var targetEntity = locales.Find(e => e.Id == id);
                if (targetEntity == null) return;

                var destinationLocales = GetDestinationLocales(locales);
                if (destinationLocales.Contains(targetEntity)) return;

                destinationLocales.Add(targetEntity);
                RemoveNonExistent(locales, destinationLocales);
                TranslationLocaleDestinationIds = ToString(destinationLocales);
            }

            BGSettingsEditor.FireChange();
        }

        public void RemoveTranslationDestinationLocale(BGId id)
        {
            if (id.IsEmpty) return;

            var addon = BGRepo.I.Addons.Get<BGAddonLocalization>();
            if (addon == null) return;
            var locales = addon.Locales;
            var targetEntity = locales.Find(e => e.Id == id);
            if (targetEntity == null) return;

            var destinationLocales = GetDestinationLocales(locales);
            if (!destinationLocales.Contains(targetEntity)) return;

            destinationLocales.Remove(targetEntity);
            RemoveNonExistent(locales, destinationLocales);
            TranslationLocaleDestinationIds = ToString(destinationLocales);

            BGSettingsEditor.FireChange();
        }

        public List<BGEntity> GetDestinationLocales(List<BGEntity> locales)
        {
            var result = new List<BGEntity>();
            var destinationIds = TranslationLocaleDestinationIds;
            if (!string.IsNullOrEmpty(destinationIds))
            {
                var ids = destinationIds.Split(',');
                foreach (var id in ids)
                {
                    var bgId = BGId.Parse(id);
                    if (!bgId.IsEmpty)
                    {
                        var locale = locales.Find(entity => entity.Id == bgId);
                        if (locale != null && !result.Contains(locale) && !string.Equals(TranslationLocaleSourceId, locale.Id.ToString())) result.Add(locale);
                    }
                }
            }

            return result;
        }


        private string ToString(List<BGEntity> locales)
        {
            if (locales.Count == 0) return null;
            var result = "";
            for (var i = 0; i < locales.Count; i++)
            {
                var locale = locales[i];
                if (i != 0) result += ',';
                result += locale.Id;
            }

            return result;
        }

        private void RemoveNonExistent(List<BGEntity> locales, List<BGEntity> destinationLocales)
        {
            for (var i = destinationLocales.Count - 1; i >= 0; i--)
            {
                var locale = destinationLocales[i];
                if (locales.Contains(locale)) continue;
                destinationLocales.RemoveAt(i);
            }
        }
    }
}