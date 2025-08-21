/*
<copyright file="BGGUIPerformanceMonitor.cs" company="Origine">
    Copyright (c) 2018-2024 All Rights Reserved
</copyright>
*/

using System;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase
{
    public static class BGGUIPerformanceMonitor
    {
        public static BGRuntimeEntitiesTableContext context;
        private static readonly Stopwatch stopwatch = new Stopwatch();
        
        private static  long lastFrame;  
        private static  long allFrames;
        private static  long framesCount;
        private static  long elapsed;
        
        private static  readonly long[] tenFrames = new long[10];
        private static  int tenFramesPointer;
        public static bool HideGui;


        public static long LastFrame => lastFrame;
        public static long AllFrames => allFrames/framesCount;
        public static long FramesCount => framesCount;

        public static long LastTenFrames => tenFrames.Sum() / tenFrames.Length;

        public static void Measure(Action action)
        {
            stopwatch.Reset();
            stopwatch.Start();
            try
            {
                action();
            }
            finally
            {
                stopwatch.Stop();
                elapsed += stopwatch.ElapsedMilliseconds;
                if (BGRuntimeUtility.EventIsRepaint)
                {
                    lastFrame = elapsed;
                    elapsed = 0;
                    framesCount++;
                    allFrames += lastFrame;
                    tenFrames[tenFramesPointer] = lastFrame;
                    tenFramesPointer++;
                    if (tenFramesPointer == tenFrames.Length) tenFramesPointer = 0;
                }
            }
        }

        public static void Gui()
        {
            if (HideGui) return;
            if (GUILayout.Button("Benchmarks", context.guiCustomization.GetToolbarStyle(BGRuntimeStyle.Button)))
            {
                BGRuntimeDialog.Info(
                    $"Last frame: {LastFrame} mls.{Environment.NewLine}" +
                    $"Last 10 frames (average): {LastTenFrames} mls.{Environment.NewLine}" +
                    $"All ({FramesCount}) frames (average): {AllFrames} mls."
                );
            }

        }
    }
}