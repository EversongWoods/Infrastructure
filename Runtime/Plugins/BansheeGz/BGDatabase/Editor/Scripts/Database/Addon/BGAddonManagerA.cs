/*
<copyright file="BGAddonManagerA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGAddonManagerA
    {
        private static readonly Dictionary<Type, BGAddonManagerA> type2Manager = new Dictionary<Type, BGAddonManagerA>();

        public static Dictionary<Type, BGAddonManagerA> Type2Manager
        {
            get
            {
                if (type2Manager.Count == 0) BGEditorUtility.LoadManagers<BGAddonManagerA, BGAddon.AddonDescriptor>(BGAddon.AddonTypes, type2Manager);
                return type2Manager;
            }
        }

        public static BGAddonManagerA GetManager(Type addonType)
        {
            return BGUtil.Get(Type2Manager, addonType);
        }

        public abstract BGView GetView();

        public virtual void Save(BGRepoSavingContext repoSavingContext)
        {
        }

        public virtual void OnBeforeSave()
        {
        }
    }
}