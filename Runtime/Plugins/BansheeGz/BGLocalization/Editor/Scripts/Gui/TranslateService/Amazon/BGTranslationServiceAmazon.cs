/*
<copyright file="BGTranslationServiceAmazon.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGTranslationServiceAmazon : BGTranslationServiceA
    {
        private const string DelegateImplementation = "Origine.BGDatabase.Editor.BGTranslationServiceAmazonDelegate";

        //as of August 2020
        private static readonly List<Language> LanguageList = new List<Language>
        {
            new Language("en", "English"),
            new Language("ar", "Arabic"),
            new Language("zh", "Chinese (Simplified)"),
            new Language("zh-TW", "Chinese (Traditional)"),
            new Language("fr", "French"),
            new Language("it", "Italian"),
            new Language("ja", "Japanese"),
            new Language("pt", "Portuguese"),
            new Language("ru", "Russian"),
            new Language("es", "Spanish"),
            new Language("tr", "Turkish"),

            //added on Aug 2020
            new Language("af", "Afrikaans"),
            new Language("sq", "Albanian"),
            new Language("am", "Amharic"),
            new Language("az", "Azerbaijani"),
            new Language("bn", "Bengali"),
            new Language("bs", "Bosnian"),
            new Language("bg", "Bulgarian"),
            new Language("hr", "Croatian"),
            new Language("cs", "Czech"),
            new Language("da", "Danish"),
            new Language("fa-AF", "Dari"),
            new Language("nl", "Dutch"),
            new Language("et", "Estonian"),
            new Language("fi", "Finnish"),
            new Language("fr-CA", "French (Canada)"),
            new Language("ka", "Georgian"),
            new Language("de", "German"),
            new Language("el", "Greek"),
            new Language("ha", "Hausa"),
            new Language("he", "Hebrew"),
            new Language("hi", "Hindi"),
            new Language("hu", "Hungarian"),
            new Language("id", "Indonesian"),
            new Language("ko", "Korean"),
            new Language("lv", "Latvian"),
            new Language("ms", "Malay"),
            new Language("no", "Norwegian"),
            new Language("fa", "Persian"),
            new Language("ps", "Pashto"),
            new Language("pl", "Polish"),
            new Language("ro", "Romanian"),
            new Language("sr", "Serbian"),
            new Language("sk", "Slovak"),
            new Language("sl", "Slovenian"),
            new Language("so", "Somali"),
            new Language("es-MX", "Spanish (Mexico)"),
            new Language("sw", "Swahili"),
            new Language("sv", "Swedish"),
            new Language("tl", "Tagalog"),
            new Language("ta", "Tamil"),
            new Language("th", "Thai"),
            new Language("uk", "Ukrainian"),
            new Language("ur", "Urdu"),
            new Language("vi", "Vietnamese")
        };

        private BGTranslationServiceAmazonI translationDelegate;

        public override string Name => "Amazon";

        public override string ExecutionError =>
            //AWS does not return any error by some reason!!
            null;

        private BGTranslationServiceAmazonI Delegate
        {
            get
            {
                try
                {
                    if (translationDelegate != null) return translationDelegate;
                    var type = BGUtil.GetType(DelegateImplementation);
                    if (type == null) return null;
                    translationDelegate = Activator.CreateInstance(type) as BGTranslationServiceAmazonI;
                    return translationDelegate;
                }
                catch
                {
                    return null;
                }
            }
        }

        public override string Error
        {
            get
            {
                var error = base.Error;
                if (error != null) return error;

                var settings = BGSettingsLocalization.Model;
                if (string.IsNullOrEmpty(settings.AmazonKey)) return "Amazon Access key is not set";
                if (string.IsNullOrEmpty(settings.AmazonSecret)) return "Amazon Secret is not set";
                if (Delegate == null)
                    return "Amazon plugin is not installed (Plugins->Amazon Translation plugin " +
                           "or download it at https://www.Origine.com/BGDatabase/Downloads/)";

                return null;
            }
        }

        public override string LanguageFieldName => "amazonLanguage";

        public override List<Language> Languages => LanguageList;

        public override void EntityViewGui()
        {
            var error = Error;
            if (error != null) BGEditorUtility.HelpBox(error, MessageType.Error);
        }

        public override void SettingsViewGui()
        {
            BGSettingsEditor.TextField(new GUIContent("Access Key (*)", "Access key ID must be obtained from Amazon"), BGSettingsLocalization.Model.AmazonKey, value =>
            {
                BGSettingsLocalization.Model.AmazonKey = value;
            });
            BGSettingsEditor.TextField(new GUIContent("Access Secret (*)", "Access secret must be obtained from Amazon"), BGSettingsLocalization.Model.AmazonSecret, value =>
            {
                BGSettingsLocalization.Model.AmazonSecret = value;
            });
            base.SettingsViewGui();
        }

        public override void Translate(TranslateRequest request, Action onComplete)
        {
            if (request.CountText == 0) return;
            Delegate.Translate(request, onComplete);
        }

        public override void EntityViewTitleGui()
        {
            if (!BGEditorUtility.Button(new GUIContent("Powered by Amazon.Translate", "Click to open help page in your browser"), 200)) return;

            Application.OpenURL("https://aws.amazon.com/translate/");
        }

        public interface BGTranslationServiceAmazonI
        {
            void Translate(TranslateRequest request, Action onComplete);
        }
    }
}