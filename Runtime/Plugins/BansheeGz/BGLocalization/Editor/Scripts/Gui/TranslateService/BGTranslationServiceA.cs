/*
<copyright file="BGTranslationServiceA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGTranslationServiceA
    {
        private static readonly List<BGTranslationServiceA> Services = new List<BGTranslationServiceA>();

        public static List<BGTranslationServiceA> TranslationServices
        {
            get
            {
                if (Services.Count == 0)
                {
                    var types = BGUtil.GetAllSubTypes(typeof(BGTranslationServiceA));
                    foreach (var type in types) Services.Add(BGUtil.Create<BGTranslationServiceA>(type, false));
                }

                return Services;
            }
        }

        private string MissingFieldError => "Error: missing field. String field must be named [" + LanguageFieldName + "]. " +
                                            "Open \"Configuration\"->\"Locale\" meta and create new string field with name [" + LanguageFieldName + "]";

        private string WrongFieldType => "Error: wrong field type. Field [" + LanguageFieldName + "] must have type string, but it's not";

        public abstract string Name { get; }
        public abstract string ExecutionError { get; }

        public virtual string Error
        {
            get
            {
                var field = LanguageField;
                if (field == null) return MissingFieldError;
                if (!(field is BGFieldString)) return WrongFieldType;

                return null;
            }
        }

        public abstract string LanguageFieldName { get; }
        public BGField LanguageField => BGRepo.I.Addons.Get<BGAddonLocalization>().LocalesMeta.GetField(LanguageFieldName, false);

        public abstract List<Language> Languages { get; }

        public abstract void EntityViewGui();

        public virtual void SettingsViewGui()
        {
            var languageField = LanguageField;
            var labeLanguageField = new GUIContent("Language field (*)", "Language field- is a string field, containing language name, which is used by Translation Service natively.");
            if (languageField == null)
            {
                EditorGUILayout.LabelField(labeLanguageField, new GUIContent("Missing."));
                BGEditorUtility.HelpBox(MissingFieldError, MessageType.Error);
            }
            else if (!(languageField is BGFieldString)) EditorGUILayout.LabelField(labeLanguageField, new GUIContent(WrongFieldType));
            else EditorGUILayout.LabelField(labeLanguageField, new GUIContent("Found. Field name is [" + LanguageFieldName + "]"));
        }

        public abstract void Translate(TranslateRequest request, Action onComplete);


        public class TranslateRequest
        {
            private readonly string sourceLanguage;
            private readonly string destinationLanguage;
            private readonly Dictionary<BGId, string> id2Text = new Dictionary<BGId, string>();
            private readonly Dictionary<BGId, string> id2Result = new Dictionary<BGId, string>();
            private readonly Dictionary<BGId, string> id2Error = new Dictionary<BGId, string>();
            private readonly Dictionary<BGId, string> id2DestinationLocale = new Dictionary<BGId, string>();

            public string SourceLanguage => sourceLanguage;


            public TranslateRequest(string sourceLanguage, string destinationLanguage) : this(sourceLanguage)
            {
                this.destinationLanguage = destinationLanguage;
            }

            public TranslateRequest(string sourceLanguage)
            {
                this.sourceLanguage = sourceLanguage;
            }

            public int CountText => id2Text.Count;

            public void AddText(BGId id, string text)
            {
                id2Text[id] = text;
            }

            public void AddText(BGId id, string text, string destinationLanguage)
            {
                AddText(id, text);
                id2DestinationLocale[id] = destinationLanguage;
            }

            public void AddResult(BGId id, string text)
            {
                id2Result[id] = text;
            }

            public void AddError(BGId id, long code, string text)
            {
                id2Error[id] = "Http Response code: " + code + ": Error=" + text;
            }

            public string GetDestination(BGId id)
            {
                if (!string.IsNullOrEmpty(destinationLanguage)) return destinationLanguage;
                return BGUtil.Get(id2DestinationLocale, id);
            }

            public void ForEachText(Action<BGId, string> action)
            {
                foreach (var pair in id2Text) action(pair.Key, pair.Value);
            }

            public void ForEachResult(Action<BGId, string> action)
            {
                foreach (var pair in id2Result) action(pair.Key, pair.Value);
            }

            public void ForEachError(Action<BGId, string> action)
            {
                foreach (var pair in id2Error) action(pair.Key, pair.Value);
            }
        }

        public class Language
        {
            public string code;
            public string language;

            public Language(string code, string language)
            {
                this.code = code;
                this.language = language;
            }
        }

        public abstract void EntityViewTitleGui();
    }
}