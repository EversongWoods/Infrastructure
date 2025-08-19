/*
<copyright file="BGSaverA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGSaverA
    {
        protected float saveRequested = -1;
        private readonly Action refresh;
        private bool changed;

        protected BGSaverA(Action refresh)
        {
            this.refresh = refresh;
        }

        public bool SaveInProgress => saveRequested > 0;

        public bool Changed
        {
            get => changed;
            set => changed = value;
        }

        public abstract bool Autosave { get; }

        protected abstract float Delay { get; }

        protected void SaveCallback()
        {
            if (Delay > Time.realtimeSinceStartup - saveRequested) return;

            ForceSave();
        }

        protected void ForceSave()
        {
            Save();
            refresh();
        }

        protected void SaveRequest()
        {
            changed = true;

            if (!Autosave || SaveInProgress) return;

            //no autosave during play mode!
            if (EditorApplication.isPlaying) return;

            refresh();
            saveRequested = Time.realtimeSinceStartup;
            EditorApplication.update += SaveCallback;
        }

        public virtual void Save()
        {
            MarkSaved();
        }

        protected void MarkSaved()
        {
            EditorApplication.update -= SaveCallback;
            saveRequested = -1;
            changed = false;
        }

        public void Reset()
        {
            changed = false;
        }
    }
}