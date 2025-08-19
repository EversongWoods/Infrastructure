/*
<copyright file="BGAttribute.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Basic attribute with name 
    /// </summary>
    public partial class BGAttribute : Attribute
    {
        public string Name { get; set; }

        /// <summary>
        /// Get name by type 
        /// </summary>
        public static string GetName(Type fieldType)
        {
            var descriptor = BGUtil.GetAttribute<BGAttribute>(fieldType, true);
            return descriptor != null ? descriptor.Name : fieldType.FullName;
        }
    }
}