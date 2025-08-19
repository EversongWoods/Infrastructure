/*
<copyright file="BGAddressablesMonitorGo.cs" company="Origine">
    Copyright (c) 2018-2020 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase
{
    /// <summary>
    /// This component is used to enable addressables assets monitoring (how much times assets are loaded)
    /// </summary>
    [DefaultExecutionOrder(-1)]
    public class BGAddressablesMonitorGo : MonoBehaviour
    {
        public bool UnloadOnRowDelete;
        public bool DebugOn;
        
        private static BGAddressablesMonitorGo instance;
        private void Awake()
        {
            if (instance != null) return;
            DontDestroyOnLoad(gameObject);
            instance = this;
            BGAddressablesMonitor.UnloadDelegate = new BGAddressablesMonitorDelegate();
            BGAddressablesMonitor.UnloadOnRowDelete = UnloadOnRowDelete;
            BGAddressablesMonitor.DebugOn = DebugOn;
        }

        private void OnDestroy()
        {
            if (instance != this) return;
            instance = null;
            BGAddressablesMonitor.UnloadDelegate = null;
            BGAddressablesMonitor.UnloadOnRowDelete = false;
            BGAddressablesMonitor.DebugOn = false;
        }
    }
}