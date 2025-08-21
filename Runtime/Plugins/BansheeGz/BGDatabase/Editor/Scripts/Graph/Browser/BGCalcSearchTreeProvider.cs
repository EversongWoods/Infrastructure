/*
<copyright file="BGCalcSearchTreeProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    public class BGCalcSearchTreeProvider : ScriptableObject, ISearchWindowProvider
    {
        public Func<SearchTreeEntry, SearchWindowContext, bool> OnSelect;
        public Func<BGCalcUnitDefinition, bool> Filter;
        public BGCalcGraphViewContext context;

        public List<SearchTreeEntry> CreateSearchTree(SearchWindowContext ctx)
        {
            var nodes = new List<SearchTreeEntry>
            {
                new SearchTreeGroupEntry(new GUIContent("Create Node"), 0)
            };

            var types = BGCalcUnitDefinition.AllUnitTypes;

            var customProviders = BGUtil.GetAllImplementations(typeof(BGCalcCustomNodeProviderI));
            foreach (var providerType in customProviders)
            {
                var provider = (BGCalcCustomNodeProviderI)Activator.CreateInstance(providerType);
                var list = provider.GetDefinitions(context);
                if (list == null) continue;
                types.AddRange(list);
            }


            if (Filter != null) types = types.Where(Filter).ToList();
            // Sort menu by alphabetical order and submenus
            var nodeDefinitions = types.OrderBy(k => k.UnitPath);
            var paths = new HashSet<string>();

            foreach (var nodeDefinition in nodeDefinitions)
            {
                var nodeName = nodeDefinition.UnitPath;
                var nodePath = nodeName;
                var level = 0;
                var parts = nodePath.Split('/');

                if (parts.Length > 1)
                {
                    level++;
                    nodeName = parts[parts.Length - 1];
                    var fullTitle = "";

                    for (var i = 0; i < parts.Length - 1; i++)
                    {
                        var title = parts[i];
                        fullTitle += title;
                        level = i + 1;

                        if (!paths.Contains(fullTitle))
                        {
                            //group
                            nodes.Add(new SearchTreeGroupEntry(new GUIContent((string)title))
                            {
                                level = level
                            });
                            paths.Add(fullTitle);
                        }
                    }
                }

                nodes.Add(new SearchTreeEntry(new GUIContent((string)nodeName))
                {
                    level = level + 1,
                    userData = nodeDefinition
                });
            }

            return nodes;
        }

        public bool OnSelectEntry(SearchTreeEntry SearchTreeEntry, SearchWindowContext context)
        {
            return OnSelect(SearchTreeEntry, context);
        }

        public static BGCalcSearchTreeProvider Get(BGCalcGraphViewContext context)
        {
            var provider = CreateInstance<BGCalcSearchTreeProvider>();
            provider.context = context;
            return provider;
        }
    }
}