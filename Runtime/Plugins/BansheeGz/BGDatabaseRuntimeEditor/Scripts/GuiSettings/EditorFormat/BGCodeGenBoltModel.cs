/*
<copyright file="BGCodeGenBoltModel.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.EF
{
    [Serializable]
    public class BGCodeGenBoltModel : BGCodeGenModel
    {
        public string SourceFile;
        public string UnitCategory = "Origine";
        public BoltCodeGenTarget TargetPlatform;


        public BoltCodeGenTarget CalculatedTargetPlatform
        {
            get
            {
                var platform = TargetPlatform;
                if (platform != BGCodeGenBoltModel.BoltCodeGenTarget.InferPlatform) return platform;

                platform = BGCodeGenBoltModel.BoltCodeGenTarget.UnityVisualScripting;

                var unityVersion = Application.unityVersion;
                if (unityVersion != null && unityVersion.Length >= 4)
                {
                    var yearString = unityVersion.Substring(0, 4);

                    int year;
                    if (int.TryParse(yearString, out year))
                    {
                        if (year >= 2017 && year <= 2020) platform = BGCodeGenBoltModel.BoltCodeGenTarget.Bolt;
                    }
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