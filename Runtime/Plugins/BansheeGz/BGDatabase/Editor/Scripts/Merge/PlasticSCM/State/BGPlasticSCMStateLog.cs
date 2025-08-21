/*
<copyright file="BGPlasticSCMStateLog.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Threading;

namespace Origine.BGDatabase.Editor
{
    //one thread is writing, another one is reading
    public class BGPlasticSCMStateLog
    {
        private string log = "";

        public string Log
        {
            get => log;
            private set => Interlocked.Exchange(ref log, value);
        }

        public void AddLog(string log) => Log += log + Environment.NewLine;
        public void Clear() => Log = "";
    }
}