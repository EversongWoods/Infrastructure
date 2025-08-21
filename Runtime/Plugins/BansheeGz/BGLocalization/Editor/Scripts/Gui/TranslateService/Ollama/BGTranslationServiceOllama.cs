using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGTranslationServiceOllama : BGTranslationServiceA
    {
        private readonly BGOllamaRequestGetLanguages getLanguagesRequest = new BGOllamaRequestGetLanguages();
        private readonly BGOllamaRequestTranslate translateRequest = new BGOllamaRequestTranslate();
        public override string Name => "Ollama";
        public override string ExecutionError => null;
        public override string LanguageFieldName => "ollamaLanguage";
        public override List<Language> Languages => getLanguagesRequest.Languages;
        private Action OnGuiAction;
        private string lastAnswer;

        public override string Error
        {
            get
            {
                var error = base.Error;
                if (error != null) return error;

                if (string.IsNullOrEmpty(BGSettingsLocalization.Model.OllamaUrl)) return "Ollama API Url is not set. Go to Settings->Translation and fill Url parameter for Ollama server. ";
                if (string.IsNullOrEmpty(BGSettingsLocalization.Model.OllamaModel)) return "Ollama model is not set. Go to Settings->Translation and fill parameter for Ollama model. ";

                return null;
            }
        }

        public override void EntityViewGui()
        {
            var error = Error;
            if (error != null) BGEditorUtility.HelpBox(error, MessageType.Error);
        }

        public override void Translate(TranslateRequest request, Action onComplete)
        {
            if (request.CountText == 0) return;
            translateRequest.Request(request, onComplete);
        }

        public override void SettingsViewGui()
        {
            BGEditorUtility.Horizontal(() =>
            {
                BGSettingsEditor.TextField(new GUIContent("Url (*)", "Ollama web server API endpoint"), BGSettingsLocalization.Model.OllamaUrl,
                    value => BGSettingsLocalization.Model.OllamaUrl = value);
                if (BGEditorUtility.Button(new GUIContent("Reset", "Reset Url parameter to its default value=http://localhost:11434/api"), 60))
                {
                    BGSettingsLocalization.Model.OllamaUrl = "http://localhost:11434/api";
                    BGEditorUtility.ResetHotControl();
                    BGSettingsEditor.FireChange();
                }
            });
            BGEditorUtility.Horizontal(() =>
            {
                BGSettingsEditor.TextField(new GUIContent("Model (*)", "Ollama model to use for translation. Model can be installed with ollama run [modelName] command"),
                    BGSettingsLocalization.Model.OllamaModel, value =>
                    {
                        BGSettingsLocalization.Model.OllamaModel = value;
                        BGOllamaRequestGetLanguages.Reset();
                    });
                if (BGEditorUtility.Button(new GUIContent("Select", "Query the server for installed models and select one"), 80))
                {
                    BGEditorUtility.CatchException(() =>
                    {
                        var getModelsRequest = new BGOllamaRequestGetModels();
                        getModelsRequest.GetModels(models =>
                        {
                            if (models.Count == 0) BGEditorUtility.ShowInfo("No installed models found.");
                            else
                            {
                                var menu = new GenericMenu();
                                foreach (var model in models)
                                {
                                    menu.AddItem(new GUIContent(model), BGSettingsLocalization.Model.OllamaModel == model, () =>
                                    {
                                        BGSettingsLocalization.Model.OllamaModel = model;
                                        BGOllamaRequestGetLanguages.Reset();
                                        BGEditorUtility.ResetHotControl();
                                        BGSettingsEditor.FireChange();
                                    });
                                }

                                OnGuiAction = () => menu.ShowAsContext();
                            }
                        });
                    });
                }
            });
            BGEditorUtility.IntField(new GUIContent("Seed",
                    "Seed is used for reproducible outputs (see seed parameter in Ollama docs). Set the value != 0 to use this parameter "),
                BGSettingsLocalization.Model.OllamaSeed, newValue =>
                {
                    BGSettingsLocalization.Model.OllamaSeed = newValue;
                    BGSettingsEditor.FireChange();
                });
            BGEditorUtility.Horizontal(() =>
            {
                BGEditorUtility.IntField(new GUIContent("Keep alive (min)",
                        "Controls how long (in minutes) the model will stay loaded into memory following the request (see keep_alive parameter in Ollama docs) "),
                    BGSettingsLocalization.Model.OllamaKeepAlive, newValue =>
                    {
                        BGSettingsLocalization.Model.OllamaKeepAlive = newValue;
                        BGSettingsEditor.FireChange();
                    });
            });
            BGEditorUtility.Horizontal(() =>
            {
                EditorGUILayout.LabelField("Tools");
                
                if (BGEditorUtility.Button(new GUIContent("Unload the model", "Unload the model from memory (VRAM)"), 120))
                {
                    new BGOllamaRequestUnloadModel().Unload(() => BGEditorUtility.ShowInfo("Unload request was sent"));
                }
                if (BGEditorUtility.Button(new GUIContent("Load the model and check connection", 
                        "Load the model to VRAM if it's not already loaded and send a test message to check connection"), 240))
                {
                    BGEditorUtility.CatchException(() =>
                    {
                        var checkConnection = new BGOllamaRequestCheckConnection();
                        checkConnection.GetAnswer(s => lastAnswer = s);
                        BGPopup.Popup("Check connection", 500, 100, popup =>
                        {
                            if (checkConnection.Error != null) BGEditorUtility.HelpBox(checkConnection.Error, MessageType.Error);
                            else
                            {
                                if (checkConnection.Running)
                                {
                                    BGEditorUtility.Label("Request is running, please, wait and do not close the window...");
                                    popup.Repaint();
                                }
                                else
                                {
                                    if (string.Compare(lastAnswer, "yes", StringComparison.OrdinalIgnoreCase) == 0 ||
                                        string.Compare(lastAnswer, "yes.", StringComparison.OrdinalIgnoreCase) == 0) BGEditorUtility.Label("Connected ok!");
                                    else
                                    {
                                        BGEditorUtility.Label("Test request is finished");
                                        BGEditorUtility.Label("Question: " + BGOllamaRequestCheckConnection.RequestText);
                                        BGEditorUtility.Label("Answer: " + lastAnswer);
                                    }
                                }
                            }
                        });
                    });
                }
                
            });
            if (OnGuiAction != null)
            {
                OnGuiAction();
                OnGuiAction = null;
            }

            base.SettingsViewGui();
        }

        public override void EntityViewTitleGui()
        {
            if (!BGEditorUtility.Button(new GUIContent("Powered by Ollama", "Click to open help page in your browser"), 200)) return;

            Application.OpenURL("https://www.ollama.com/");
        }
    }
}