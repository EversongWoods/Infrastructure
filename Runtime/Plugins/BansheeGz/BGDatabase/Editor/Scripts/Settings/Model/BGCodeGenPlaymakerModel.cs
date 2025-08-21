/*
<copyright file="BGCodeGenPlaymakerModel.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    [Serializable]
    public partial class BGCodeGenPlaymakerModel : BGCodeGenModel
    {
        public string SourceFile;
        public string ActionCategory = "Origine";

        public bool UseAddonClasses;
        
        public bool GenerateGetById = true;
        public bool GenerateSetById = true;
        public bool GenerateGetByIndex = true;
        public bool GenerateSetByIndex = true;
        public bool GenerateGetByName = true;
        public bool GenerateSetByName = true;
        public bool GenerateCount = true;
        public bool GenerateCreate = true;
        public bool GenerateDelete = true;

        // ----------------------------- get by id
        public string CCGetByIdOnEnterStart;
        public string CCGetByIdOnEnterEnd;
        public string CCGetByIdResetStart;
        public string CCGetByIdResetEnd;

        // ----------------------------- set by id

        public string CCSetByIdOnEnterStart;
        public string CCSetByIdOnEnterEnd;
        public string CCSetByIdResetStart;
        public string CCSetByIdResetEnd;


        // ----------------------------- get by index
        public string CCGetByIndexOnEnterStart;
        public string CCGetByIndexOnEnterEnd;
        public string CCGetByIndexResetStart;
        public string CCGetByIndexResetEnd;

        // ----------------------------- set by index
        public string CCSetByIndexOnEnterStart;
        public string CCSetByIndexOnEnterEnd;
        public string CCSetByIndexResetStart;
        public string CCSetByIndexResetEnd;

        // ----------------------------- get by name
        public string CCGetByNameOnEnterStart;
        public string CCGetByNameOnEnterEnd;
        public string CCGetByNameResetStart;
        public string CCGetByNameResetEnd;

        // ----------------------------- set by name
        public string CCSetByNameOnEnterStart;
        public string CCSetByNameOnEnterEnd;
        public string CCSetByNameResetStart;
        public string CCSetByNameResetEnd;

        // ----------------------------- Count
        public string CCCountOnEnterStart;
        public string CCCountOnEnterEnd;
        public string CCCountResetStart;
        public string CCCountResetEnd;

        // ----------------------------- Create
        public string CCCreateOnEnterStart;
        public string CCCreateOnEnterEnd;
        public string CCCreateResetStart;
        public string CCCreateResetEnd;

        // ----------------------------- Delete
        public string CCDeleteOnEnterStart;
        public string CCDeleteOnEnterEnd;
        public string CCDeleteResetStart;
        public string CCDeleteResetEnd;
    }
}