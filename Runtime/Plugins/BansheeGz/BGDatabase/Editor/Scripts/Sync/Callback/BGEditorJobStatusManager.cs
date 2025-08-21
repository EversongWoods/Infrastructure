/*
<copyright file="BGEditorJobStatusManager.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGEditorJobStatusManager
    {
        private static List<BGEditorJobStatusCallbackI> finishedCallbacks;
        private static List<BGEditorJobStartedCallbackI> startCallbacks;
        private static List<BGEditorJobCompletedCallbackI> completedCallbacks;

        private static List<BGEditorJobStatusCallbackI> FinishedCallbacks
        {
            get
            {
                if (finishedCallbacks != null) return finishedCallbacks;
                finishedCallbacks = GatherCallbacks<BGEditorJobStatusCallbackI>();
                return finishedCallbacks;
            }
        }
        private static List<BGEditorJobStartedCallbackI> StartCallbacks
        {
            get
            {
                if (startCallbacks != null) return startCallbacks;
                startCallbacks = GatherCallbacks<BGEditorJobStartedCallbackI>();
                return startCallbacks;
            }
        }        
        private static List<BGEditorJobCompletedCallbackI> CompletedCallbacks
        {
            get
            {
                if (completedCallbacks != null) return completedCallbacks;
                completedCallbacks = GatherCallbacks<BGEditorJobCompletedCallbackI>();
                return completedCallbacks;
            }
        }

        private static List<T> GatherCallbacks<T>() where T : class
        {
            var result = new List<T>();
            var callbackTypes = BGUtil.GetAllImplementations(typeof(T));
            if (callbackTypes != null && callbackTypes.Count > 0)
                foreach (var callbackType in callbackTypes)
                {
                    T obj;
                    try
                    {
                        obj = Activator.CreateInstance(callbackType) as T;
                    }
                    catch (Exception e)
                    {
                        Debug.LogException(e);
                        continue;
                    }

                    if (obj == null) continue;
                    result.Add(obj);
                }
            return result;
        }

        public static void OnFinished(BGEditorJobStatusContext context)
        {
            var callbacksList = FinishedCallbacks;
            if (callbacksList == null || callbacksList.Count == 0) return;
            foreach (var callback in callbacksList) callback.OnFinished(context);
        }        
        public static void OnStarted(BGEditorJobStatusContext context)
        {
            var callbacksList = StartCallbacks;
            if (callbacksList == null || callbacksList.Count == 0) return;
            foreach (var callback in callbacksList) callback.OnStarted(context);
        }
        public static void OnCompleted(BGEditorJobCompletedContext context)
        {
            var callbacksList = CompletedCallbacks;
            if (callbacksList == null || callbacksList.Count == 0) return;
            foreach (var callback in callbacksList) callback.OnCompleted(context);
        }
    }
}