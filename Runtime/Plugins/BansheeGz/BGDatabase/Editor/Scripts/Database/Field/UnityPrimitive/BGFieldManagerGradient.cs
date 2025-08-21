/*
<copyright file="BGFieldManagerGradient.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGFieldManagerGradient : BGFieldManagerUnityClassInlinedA<Gradient>
    {
        private static MethodInfo editorMethod;

        private static MethodInfo EditorMethod
        {
            get
            {
                if (editorMethod != null) return editorMethod;

                editorMethod = typeof(EditorGUI).GetMethod(
                    "GradientField",
                    BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                    null,
                    new[]
                    {
                        typeof(Rect), typeof(Gradient)
                    },
                    null
                );
                return editorMethod;
            }
        }

        protected override Gradient Edit(Rect position, Gradient value)
        {
            //we need to use reflection because Unity 2017 has this method as private 
            return EditorMethod.Invoke(null, new object[] { position, value }) as Gradient;
        }
    }
}