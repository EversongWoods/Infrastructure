/*
<copyright file="BGPlasticSCMException.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGPlasticSCMException : Exception
    {
        public BGPlasticSCMException()
        {
        }

        public BGPlasticSCMException(string message) : base(message)
        {
        }
        
        public static void Throw(bool condition, string message)
        {
            if (!condition) return;
            throw new BGPlasticSCMException(message);
        }
        
        public static bool CatchException(Action action)
        {
            try
            {
                action();
                return false;
            }
            catch (ExitGUIException)
            {
                throw;
            }
            catch (BGPlasticSCMException e)
            {
                EditorUtility.DisplayDialog("Error", e.Message, "ok");
            }
            catch (Exception e)
            {
                EditorUtility.DisplayDialog("Error", e.Message, "ok");
                Debug.LogException(e);
            }

            return true;
        }
    }
}