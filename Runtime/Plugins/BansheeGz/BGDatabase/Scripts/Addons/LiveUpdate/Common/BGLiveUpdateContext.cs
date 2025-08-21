/*
<copyright file="BGLiveUpdateContext.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/


using System;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Live-update context data, shared by all atomic requests
    /// </summary>
    public class BGLiveUpdateContext
    {
        public BGRepo Repo;
        public BGAddonLiveUpdate addon;
        public int timeOut;
        public bool isAsynchronous;
        public Action asyncComplete;
        public BGLiveUpdateLoaderA loader;

        public BGLiveUpdateContext(BGRepo repo, BGAddonLiveUpdate addon, int timeOut, bool isAsynchronous, Action asyncComplete)
        {
            Repo = repo;
            this.addon = addon;
            this.timeOut = timeOut;
            this.isAsynchronous = isAsynchronous;
            this.asyncComplete = asyncComplete;
        }

        /// <summary>
        /// creates a clone context 
        /// </summary>
        public BGLiveUpdateContext Clone()
        {
            return new BGLiveUpdateContext(Repo, addon, timeOut, isAsynchronous, asyncComplete)
            {
                loader = loader
            };
        }
    }
}