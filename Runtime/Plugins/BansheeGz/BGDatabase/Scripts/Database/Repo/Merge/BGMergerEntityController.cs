/*
<copyright file="BGMergerEntityController.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGMergerEntityController
    {
        private BGMergeSettingsEntity.IMergeReceiver mergeReceiver = null;
        BGMergeSettingsEntity.IAddMissingReceiver addMissingReceiver = null;
        private bool addMissingReceiverError = false;
        BGMergeSettingsEntity.IRemoveOrphanedReceiver removeOrphanedReceiver = null;
        private bool removeOrphanedReceiverError = false;
        BGMergeSettingsEntity.IUpdateMatchingReceiver updateMatchingReceiver = null;
        private bool updateMatchingReceiverError = false;
        BGMergeSettingsEntity.IUpdateMatchingFieldReceiver updateMatchingFieldReceiver = null;
        private bool updateMatchingFieldReceiverError = false;
        BGMergeSettingsEntity.ICopyValueProcessor copyValueProcessor = null;
        private bool copyValueProcessorError = false;

        private readonly BGLogger logger;
        private readonly object controller;

        public object Controller => controller;

        public BGMergeSettingsEntity.ICopyValueProcessor CopyValueProcessor => copyValueProcessor;

        public static BGMergerEntityController Create(BGMergeSettingsEntity settings, BGLogger logger)
        {
            //setup controller
            var controller = settings.NewController(logger);

            if (controller == null) return null;
            var result = new BGMergerEntityController(controller, logger);

            var controllerLog = "";
            CheckInterface(controller, ref result.mergeReceiver, ref controllerLog);
            CheckInterface(controller, ref result.addMissingReceiver, ref controllerLog);
            CheckInterface(controller, ref result.removeOrphanedReceiver, ref controllerLog);
            CheckInterface(controller, ref result.updateMatchingReceiver, ref controllerLog);
            CheckInterface(controller, ref result.updateMatchingFieldReceiver, ref controllerLog);
            CheckInterface(controller, ref result.copyValueProcessor, ref controllerLog);

            if (string.IsNullOrEmpty(controllerLog))
                result.AppendLine("Controller was set up $, however controller does not implement any controller interfaces.", settings.ControllerType);
            else
            {
                result.AppendLine("Controller was set up $. The following receivers was assigned: $.", settings.ControllerType, controllerLog);
                return result;
            }

            return null;
        }

        private BGMergerEntityController(object controller, BGLogger logger)
        {
            this.controller = controller;
            this.logger = logger;
        }

        private static void CheckInterface<T>(object controller, ref T receiverInterface, ref string log) where T : class
        {
            if (!(controller is T controller1)) return;

            receiverInterface = controller1;
            log += typeof(T).Name + " ";
        }

        public bool OnBeforeMerge(BGRepo from, BGRepo to)
        {
            if (mergeReceiver == null) return false;
            var cancelMerge = false;
            try
            {
                cancelMerge = mergeReceiver.OnBeforeMerge(from, to);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                AppendWarning("Error from mergeReceiver.OnBeforeMerge:" + e.Message);
            }

            if (cancelMerge)
            {
                AppendLine("Attention!!! Merge was cancelled by a controller.");
                return true;
            }

            return false;
        }

        protected void AppendLine(string message, params object[] parameters) => logger?.AppendLine(message, parameters);
        protected void AppendWarning(string message, params object[] parameters) => logger?.AppendWarning(message, parameters);

        public bool OnBeforeAdd(BGEntity entity)
        {
            try
            {
                if (addMissingReceiver != null && addMissingReceiver.OnBeforeAdd(entity)) return true;
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                if (!addMissingReceiverError)
                {
                    addMissingReceiverError = true;
                    AppendWarning("addMissingReceiver controller raised an error: $ ", ex.Message);
                }
            }

            return false;
        }

        public bool OnBeforeDelete(BGEntity entity)
        {
            try
            {
                if (removeOrphanedReceiver != null && removeOrphanedReceiver.OnBeforeDelete(entity)) return true;
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                if (!removeOrphanedReceiverError)
                {
                    removeOrphanedReceiverError = true;
                    AppendWarning("removeOrphanedReceiver controller raised an error: $ ", ex.Message);
                }
            }

            return false;
        }

        public bool OnBeforeUpdate(BGEntity fromEntity, BGEntity toEntity)
        {
            try
            {
                if (updateMatchingReceiver != null && updateMatchingReceiver.OnBeforeUpdate(fromEntity, toEntity)) return true;
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                if (!updateMatchingReceiverError)
                {
                    updateMatchingReceiverError = true;
                    AppendWarning("updateMatchingReceiverError controller raised an error: $ ", ex.Message);
                }
            }

            return false;
        }

        public bool OnBeforeFieldUpdateDefined => updateMatchingFieldReceiver != null;

        public bool OnBeforeFieldUpdate(BGField fieldFrom, BGField fieldTo, BGEntity fromEntity, BGEntity toEntity)
        {
            try
            {
                if (updateMatchingFieldReceiver != null && updateMatchingFieldReceiver.OnBeforeFieldUpdate(fieldFrom, fieldTo, fromEntity, toEntity))
                    return true;
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                if (!updateMatchingFieldReceiverError)
                {
                    updateMatchingFieldReceiverError = true;
                    AppendWarning("updateMatchingFieldReceiverError controller raised an error: $ ", ex.Message);
                }
            }

            return false;
        }

        public void OnAfterMerge(BGRepo from, BGRepo to)
        {
            if (mergeReceiver == null) return;
            try
            {
                mergeReceiver.OnAfterMerge(from, to);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                AppendWarning("Error from mergeReceiver.OnAfterMerge:" + e.Message);
            }
        }
    }
}