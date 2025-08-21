/*
<copyright file="BGTranslationServiceWatson.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGTranslationServiceWatson : BGTranslationServiceA
    {
        // public const string BaseUrl = "https://gateway.watsonplatform.net/language-translator/api/v2/";

        private readonly BGWatsonRequestGetLanguages getLanguagesRequest = new BGWatsonRequestGetLanguages();
        private readonly BGWatsonRequestTranslate translateRequest = new BGWatsonRequestTranslate();

        public override string Name => "Watson";

        public override string LanguageFieldName => "watsonLanguage";

        public override List<Language> Languages => getLanguagesRequest.Languages;

        public override string ExecutionError => getLanguagesRequest.Error ?? translateRequest.Error;

        public override string Error
        {
            get
            {
                var error = base.Error;
                if (error != null) return error;

                // if (string.IsNullOrEmpty(BGSettingsLocalization.Model.WatsonTranslatorUser)) 
                // return "Watson User is not set. Go to Settings->Translation and fill user  for Watson service. ";

                if (string.IsNullOrEmpty(BGSettingsLocalization.Model.WatsonTranslatorUrl)) return "Watson Url is not set. Go to Settings->Translation and fill Url parameter for Watson service. ";

                if (string.IsNullOrEmpty(BGSettingsLocalization.Model.WatsonTranslatorPassword)) return "Watson API KEY is not set. Go to Settings->Translation and fill API KEY for Watson service. ";

                return null;
            }
        }

        public override void EntityViewGui()
        {
            var error = Error;
            if (error != null) BGEditorUtility.HelpBox(error, MessageType.Error);
        }

        public override void SettingsViewGui()
        {
            using (BGUsingEditor.DisableGUI(true))
            {
                BGSettingsEditor.TextField(new GUIContent("User", "User name is set to apiKey by default"), "apikey", value =>
                {
                });
            }

            BGSettingsEditor.TextField(new GUIContent("Url (*)", "Url must be obtained from IBM Watson"), BGSettingsLocalization.Model.WatsonTranslatorUrl, value =>
            {
                BGSettingsLocalization.Model.WatsonTranslatorUrl = value;
            });
            BGSettingsEditor.TextField(new GUIContent("API KEY (*)", "API Key must be obtained from IBM Watson"), BGSettingsLocalization.Model.WatsonTranslatorPassword, value =>
            {
                BGSettingsLocalization.Model.WatsonTranslatorPassword = value;
            });
            base.SettingsViewGui();
        }

        public override void Translate(TranslateRequest request, Action onComplete)
        {
            if (request.CountText == 0) return;
            translateRequest.Request(request, onComplete);
        }

        public override void EntityViewTitleGui()
        {
            if (!BGEditorUtility.Button(new GUIContent("Powered by IBM.Watson", "Click to open help page in your browser"), 200)) return;

            Application.OpenURL("https://www.ibm.com/watson/services/language-translator/");
        }
    }
}