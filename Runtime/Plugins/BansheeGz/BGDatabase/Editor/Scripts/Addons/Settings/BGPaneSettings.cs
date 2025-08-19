/*
<copyright file="BGPaneSettings.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGPaneSettings : BGAddonPane<BGAddonSettings>
    {
        private const string None = "[None]";
        private readonly List<string> encryptors = new List<string>();
        private int selectedIndex;

        protected override string Description => "Addon adds customizable settings for the database";

        protected override string HelpUrl => "www.Origine.com/BGDatabase/Addons/Settings/";

        protected override void GuiEnabled(BGAddonSettings addon)
        {
            if (encryptors.Count == 0)
            {
                encryptors.Add(None);
                encryptors.AddRange(BGUtil.GetAllImplementations(typeof(BGEncryptor), type => !typeof(BGUtil.SkipMeInEditor).IsAssignableFrom(type)).ConvertAll(t => t.FullName));
                if (!string.IsNullOrEmpty(addon.EncryptorType))
                    for (var i = 1; i < encryptors.Count; i++)
                    {
                        if (!string.Equals(encryptors[i], addon.EncryptorType)) continue;
                        selectedIndex = i;
                    }
            }

            BGEditorUtility.Toggle("Multi-Threaded loading", addon.MultiThreadedLoading, b => addon.MultiThreadedLoading = b);
            BGEditorUtility.HelpBox("'Multi-Threaded loading' can boost loading time in case your database is big enough", MessageType.Info);

            BGEditorUtility.Toggle("Zipped content", addon.ZippedContent, b => addon.ZippedContent = b);
            BGEditorUtility.HelpBox("'Zipped content' means, that database is compressed before saving, and uncompressed before loading. " +
                                    "This can reduce the size of the database, however loading/saving will be a little bit slower", MessageType.Info);

            BGEditorUtility.HelpBox("Please, before changing encryption parameters below 1) backup your database 2) make sure encryptor works correctly!", MessageType.Warning);
            var newIndex = selectedIndex;
            BGEditorUtility.Horizontal(() =>
            {
                newIndex = EditorGUILayout.Popup(new GUIContent("Encryptor class", "Full name for C# class, implementing BGEncryptor interface"),
                    selectedIndex, encryptors.ConvertAll(input => new GUIContent(input)).ToArray(), BGStyle.Editor_MiniPopup);
                if (BGEditorUtility.Button("Check encryptor", 140))
                {
                    BGEditorUtility.ExitIf(selectedIndex == 0, "Please, select an encryptor first");
                    Check(encryptors[selectedIndex]);
                }
            });

            if (newIndex != selectedIndex)
            {
                if (newIndex == 0)
                {
                    addon.EncryptorType = null;
                    selectedIndex = newIndex;
                }
                else
                    BGEditorUtility.CatchException(() =>
                    {
                        addon.EncryptorType = encryptors[newIndex];
                        selectedIndex = newIndex;
                    });

                BGEditorUtility.ExitGui();
            }

            if (selectedIndex != 0)
            {
                BGEditorUtility.Label("Encryptor config:");
                addon.EncryptorConfig = BGTextAreaFieldEditor.TextArea(addon.EncryptorConfig, BGStyle.Editor_textArea, ref scrollPos, 65);
                // addon.EncryptorConfig = EditorGUILayout.TextArea(addon.EncryptorConfig, BGStyle.Editor_textArea, GUILayout.Height(30));
                BGEditorUtility.Toggle(new GUIContent("Encrypt SaveLoad addon data", "If this toggle is on, SaveLoad addon also encrypt its data"),
                    addon.EncryptSaveLoadAddon, b => addon.EncryptSaveLoadAddon = b);
            }
        }

        private Vector2 scrollPos;

        private void Check(string encryptorType)
        {
            try
            {
                var encryptor = Activator.CreateInstance(BGUtil.GetType(encryptorType)) as BGEncryptor;
                if (encryptor == null) throw new BGException("Can not create encryptor instance using Activator.CreateInstance!");
                var array = new byte[UnityEngine.Random.Range(1000, 2000)];
                RandomNumberGenerator.Create().GetBytes(array);
                var offset = UnityEngine.Random.Range(10, 20);
                var arraySegment = new ArraySegment<byte>(array, offset, array.Length - offset);
                var encrypted = encryptor.Encrypt(arraySegment, null);
                var dencrypted = encryptor.Decrypt(encrypted, null);
                if (arraySegment.Count != dencrypted.Count) throw new BGException("Data length mismatch after roundtrip encryption/decryption!");
                for (var i = 0; i < arraySegment.Count; i++)
                {
                    var original = arraySegment.Array[i + arraySegment.Offset];
                    var decrypted = dencrypted.Array[i + dencrypted.Offset];
                    if (original != decrypted) throw new BGException("Data mismatch after roundtrip encryption/decryption!");
                }

                BGEditorUtility.ExitOk("It seems like it works ok.");
            }
            catch (Exception e)
            {
                if (e is ExitGUIException) throw;
                BGEditorUtility.Exit("Check failed! $", e.Message);
            }
        }
    }
}