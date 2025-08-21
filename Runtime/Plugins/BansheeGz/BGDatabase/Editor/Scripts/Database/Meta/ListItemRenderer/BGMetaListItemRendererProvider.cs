/*
<copyright file="BGMetaListItemRendererProvider.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    internal class BGMetaListItemRendererProvider
    {
        private static BGMetaListItemRendererI renderer;

        static BGMetaListItemRendererProvider() => Init();

        public static void Init()
        {
            var customRenderers = BGUtil.GetAllImplementations(typeof(BGMetaListItemRendererI), type => type != typeof(BGMetaListItemColoringDecorator));
            if (customRenderers.Count != 0)
            {
                if (customRenderers.Count > 1)
                {
                    Debug.Log("Multiple implementations of BGMetaListItemRendererI interface found. " +
                              "Only one implementation per project is allowed.");
                    return;
                }
                try
                {
                    renderer = (BGMetaListItemRendererI)Activator.CreateInstance(customRenderers[0]);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }
            else
            {
                BGColoringSettings.TryToLoad();
                if(BGColoringSettings.Enabled) renderer = new BGMetaListItemColoringDecorator();
            }
        }

        public static BGMetaListItemRendererI Renderer => renderer;
    }
}