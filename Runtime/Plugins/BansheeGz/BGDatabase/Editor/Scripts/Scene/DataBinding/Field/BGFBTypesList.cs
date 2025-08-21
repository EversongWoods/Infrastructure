/*
<copyright file="BGFBTypesList.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    internal class BGFBTypesList : BGFBCloseableList<Type>
    {
        private readonly BGFBFilter<Type> filter = new BGFBFilter<Type>((type, s) => type.FullName.IndexOf(s, StringComparison.OrdinalIgnoreCase) != -1);

        public BGFBTypesList(List<Type> types, Type selected) : base("Type", null, selected)
        {
            Provider = () => filter.DoFilter(types);
            CustomNameProvider = TypeNameProvider;
            Selected = selected;
            HeightProvider = () => BGEditorDataBinderFieldGo.DefaultListHeight;
        }

        private static string TypeNameProvider(Type t)
        {
            if (t == null) return "None";
            switch (t.IsGenericType)
            {
                case true when t.GetGenericTypeDefinition() == typeof(List<>):
                    return "List<" + t.GetGenericArguments()[0].FullName + ">";
                case true when t.GetGenericTypeDefinition() == typeof(Nullable<>):
                    return t.GetGenericArguments()[0].FullName + "?";
                default:
                    return t.FullName;
            }
        }

        public override void Gui()
        {
            using (BGUsingEditor.DisableGUI(Selected == null))
            {
                if (GUILayout.Button("Clear value", BGStyle.Button)) Selected = null;
            }

            filter.Gui();
            base.Gui();
        }
    }
}