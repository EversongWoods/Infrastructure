/*
<copyright file="BGEditorJobStatusManager.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGEditorJobStatusManager
    {
        private static List<BGEditorJobStatusCallbackI> callbacks;

        private static List<BGEditorJobStatusCallbackI> Callbacks
        {
            get
            {
                if (callbacks != null) return callbacks;
                callbacks = new List<BGEditorJobStatusCallbackI>();
                var callbackTypes = BGUtil.GetAllImplementations(typeof(BGEditorJobStatusCallbackI));
                if (callbackTypes != null && callbackTypes.Count > 0)
                    foreach (var callbackType in callbackTypes)
                    {
                        BGEditorJobStatusCallbackI obj;
                        try
                        {
                            obj = Activator.CreateInstance(callbackType) as BGEditorJobStatusCallbackI;
                        }
                        catch (Exception e)
                        {
                            Debug.LogException(e);
                            continue;
                        }

                        if (obj == null) continue;
                        callbacks.Add(obj);
                    }

                return callbacks;
            }
        }

        public static void OnFinished(BGEditorJobStatusContext context)
        {
            var callbacksList = Callbacks;
            if (callbacksList == null || callbacksList.Count == 0) return;
            foreach (var callback in callbacksList) callback.OnFinished(context);
        }
    }
}