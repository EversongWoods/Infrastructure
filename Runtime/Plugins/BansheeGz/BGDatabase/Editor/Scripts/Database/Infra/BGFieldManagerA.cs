/*
<copyright file="BGFieldManagerA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGFieldManagerA
    {
        //================================================================================================
        //                                              Static
        //================================================================================================

        private static readonly Dictionary<Type, BGFieldManagerA> type2Manager = new Dictionary<Type, BGFieldManagerA>();

        private static Dictionary<Type, BGFieldManagerA> Type2Manager
        {
            get
            {
                if (type2Manager.Count == 0) BGEditorUtility.LoadManagers<BGFieldManagerA, BGField.FieldDescriptor>(BGField.FieldTypes, type2Manager);
                return type2Manager;
            }
        }

        public static BGFieldManagerA GetManager(Type fieldType, bool createNew = false)
        {
            var manager = BGUtil.Get(Type2Manager, fieldType);
            if (!createNew || manager == null) return manager;

            try
            {
                manager = (BGFieldManagerA)Activator.CreateInstance(manager.GetType());
            }
            catch (Exception e)
            {
                Debug.Log("Can not create a manager " + manager.GetType());
                Debug.LogException(e);
                return null;
            }

            return manager;
        }

        //================================================================================================
        //                                              field editing
        //================================================================================================


        public virtual Action<BGField> GetEditSettings()
        {
            return null;
        }


        public virtual string SettingsToString(BGField field)
        {
            return field.ConfigToString();
        }

        public virtual AddHandler GetAddHandler()
        {
            return null;
        }


        //================================================================================================
        //                                              field Value editing
        //================================================================================================

        public abstract void Edit(BGEntityViewContext context, BGField field, BGEntity entity, BGFieldViewContext fieldContext);

        //================================================================================================
        //                                              inner classes
        //================================================================================================

        public abstract class AddHandler
        {
            public virtual bool HasGUI => true;

            public abstract void OnGui(BGMetaEntity meta, Type fieldType);
            public abstract void AddField(BGMetaEntity meta, string name, Type fieldType);
        }

        public interface PopupEditorI
        {
            event Action<object, BGField, BGEntity> OnOpen;
            void Open(BGField field, BGEntity entity);
        }

        public interface FieldPostProcessor
        {
            void PostProcess();
        }
    }
}