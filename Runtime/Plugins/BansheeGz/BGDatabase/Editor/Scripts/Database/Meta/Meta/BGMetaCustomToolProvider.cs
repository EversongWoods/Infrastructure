/*
<copyright file="BGMetaCustomToolProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public abstract class BGMetaCustomToolProvider
    {
        private static List<BGMetaCustomToolProvider> allProviders;

        public static List<BGMetaCustomToolProvider> Providers
        {
            get
            {
                if (allProviders != null) return allProviders;
                
                allProviders = new List<BGMetaCustomToolProvider>();
                var subtypes = BGUtil.GetAllSubTypes(typeof(BGMetaCustomToolProvider));
                foreach (var subtype in subtypes)
                {
                    try
                    {
                        var provider = BGUtil.Create<BGMetaCustomToolProvider>(subtype, true);
                        allProviders.Add(provider);
                    }
                    catch
                    {
                        //ignore
                    }
                }

                return allProviders;
            }
        }

        public abstract BGMetaCustomTool[] GetTools(BGMetaEntity meta);
    }

    public abstract class BGMetaCustomTool
    {
        private readonly BGMetaEntity meta;

        public BGMetaEntity Meta => meta;
        public abstract string Name { get; }

        public BGMetaCustomTool(BGMetaEntity meta) => this.meta = meta;

        public abstract void Run();
    }
}