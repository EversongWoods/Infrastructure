/*
<copyright file="IntegrationExcelImportExport.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEngine;

namespace Origine.BGDatabase
{
    public static class IntegrationExcelImportExport
    {
        private static bool inited;
        private static Type excelManagerType;
        private static MethodInfo exportMethod;
        private static MethodInfo importMethod;
        private static UnityEngine.Object managerInstance;

        public static bool Inited
        {
            set => inited = value;
        }

        private static void Init()
        {
            if (inited) return;
            inited = true;
            excelManagerType = BGUtil.GetType("Origine.BGDatabase.BGExcelImportGo");
            if (excelManagerType != null)
            {
                managerInstance = UnityEngine.Object.FindObjectOfType(excelManagerType);
                if (managerInstance != null)
                {
                    exportMethod = excelManagerType.GetMethod("Export", BindingFlags.Public | BindingFlags.Instance);
                    importMethod = excelManagerType.GetMethod("Import", BindingFlags.Public | BindingFlags.Instance);
                }
            }
        }
        
        public static bool Enabled
        {
            get
            {
                Init();
                return managerInstance!=null && exportMethod != null && importMethod != null;
            }
        }

        public static void Export()
        {
            exportMethod.Invoke(managerInstance, null);
        }

        public static void Import()
        {
            importMethod.Invoke(managerInstance, null);
        }
    }
}