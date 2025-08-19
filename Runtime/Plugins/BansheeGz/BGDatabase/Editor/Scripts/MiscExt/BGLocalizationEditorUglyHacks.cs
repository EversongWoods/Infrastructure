/*
<copyright file="BGLocalizationEditorUglyHacks.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    //this is ugly localization addons hacks to be removed!!!
    public static partial class BGLocalizationEditorUglyHacks
    {
        //========================================================================
        //                 Playmaker
        //========================================================================
        public static void PlaymakerCustomProcessors(Dictionary<string, BGPlaymakerActionsGenerator.CustomPlaymakerProcessor> metaClass2Processor)
        {
            try
            {
                // localization addon
                metaClass2Processor["Origine.BGDatabase.BGMetaLocalizationSingleValue"] =
                    BGUtil.Create<BGPlaymakerActionsGenerator.CustomPlaymakerProcessor>("Origine.BGDatabase.Editor.BGLocalizationPlaymaker", false);
            }
            catch
            {
                //ignore
            }
        }

        //========================================================================
        //                 Bolt
        //========================================================================
        public static void BoltCustomProcessors(Dictionary<string, Type> metaClass2Processor)
        {
            try
            {
                // localization addon
                var type = BGUtil.GetType("Origine.BGDatabase.Editor.BGLocalizationBolt");
                if (type != null) metaClass2Processor["Origine.BGDatabase.BGMetaLocalizationSingleValue"] = type;
            }
            catch
            {
                //ignore
            }
        }

        //========================================================================
        //                 Flow Canvas
        //========================================================================
        public static void FlowCanvasCustomProcessors(Dictionary<string, Type> metaClass2Processor)
        {
            try
            {
                // localization addon
                var type = BGUtil.GetType("Origine.BGDatabase.Editor.BGLocalizationFlowCanvas");
                if (type != null) metaClass2Processor["Origine.BGDatabase.BGMetaLocalizationSingleValue"] = type;
            }
            catch
            {
                //ignore
            }
        }
    }
}