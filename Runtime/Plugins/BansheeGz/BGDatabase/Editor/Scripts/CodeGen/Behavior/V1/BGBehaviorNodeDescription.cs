/*
<copyright file="BGBehaviorNodeDesription.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public static class BGBehaviorNodeDescription
    {
        /*private static Type nodeInspectorAttributeType;

        private static Type NodeInspectorAttributeType
        {
            get
            {
                if (nodeInspectorAttributeType != null) return nodeInspectorAttributeType;
                const string typeName = "Unity.Behavior.NodeDescriptionAttribute";
                nodeInspectorAttributeType = AppDomain.CurrentDomain.GetAssemblies()
                    .Select(a => a.GetType(typeName))
                    .FirstOrDefault(t => t != null);
                if (nodeInspectorAttributeType == null) throw new Exception($"Can not find an attribute type {typeName}");
                return nodeInspectorAttributeType;
            }
        }*/

        public static string CalculateId(string typeName)
        {
            /*
            var existingType = BGUtil.GetType(typeName);
            string id = null;
            var attributeInstance = existingType?.GetCustomAttribute(NodeInspectorAttributeType);
            if (attributeInstance != null)
            {
                attributeInstance.GetType().GetField("")
            }
            return id ?? Hash128.Compute(Guid.NewGuid().ToByteArray()).ToString();
        */
            //it can result in collision but there is no other choice(?) 
            var hash = new System.Security.Cryptography.MD5CryptoServiceProvider().ComputeHash(Encoding.UTF8.GetBytes(typeName));
            return Hash128.Compute(hash).ToString();
        }
    }
}