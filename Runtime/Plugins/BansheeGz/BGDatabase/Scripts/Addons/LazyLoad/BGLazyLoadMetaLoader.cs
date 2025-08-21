/*
<copyright file="BGLazyLoadMetaLoader.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

/*
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase
{
    public class BGLazyLoadMetaLoader
    {
        private readonly BGMetaEntity meta;
        private readonly List<Action> loadActions = new List<Action>();
        private string error;

        public BGLazyLoadMetaLoader(BGMetaEntity meta) => this.meta = meta;

        public void AddAction(Action action) => loadActions.Add(action);

        public void Load()
        {
            if (error != null) throw new Exception(error);
            if (loadActions.Count == 0) throw new Exception("Can not load because loading is already in progress!");
            try
            {
                meta.Repo.Events.WithEventsDisabled(() =>
                {
                    foreach (var action in loadActions) action();
                });
            }
            catch (Exception e)
            {
                error = e.Message ?? "unknown error while lazy loading data: " + e.GetType().FullName;
                Debug.LogException(e);
                throw;
            }

            loadActions.Clear();
        }
    }
}*/