/*
<copyright file="BGCodeGenBoltModel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public class BGCodeGenBoltModel : BGCodeGenModel
    {
        public string SourceFile;
        public string UnitCategory = "Origine";
        public BoltCodeGenTarget TargetPlatform;
        public bool UseAddonClasses;

        public BoltCodeGenTarget CalculatedTargetPlatform
        {
            get
            {
                var platform = TargetPlatform;
                if (platform != BoltCodeGenTarget.InferPlatform) return platform;

                platform = BoltCodeGenTarget.UnityVisualScripting;

                var unityVersion = Application.unityVersion;
                if (unityVersion != null && unityVersion.Length >= 4)
                {
                    var yearString = unityVersion.Substring(0, 4);

                    if (int.TryParse(yearString, out var year))
                        if (year >= 2017 && year <= 2020)
                            platform = BoltCodeGenTarget.Bolt;
                }

                return platform;
            }
        }

        public enum BoltCodeGenTarget
        {
            InferPlatform,
            UnityVisualScripting,
            Bolt
        }
    }
}