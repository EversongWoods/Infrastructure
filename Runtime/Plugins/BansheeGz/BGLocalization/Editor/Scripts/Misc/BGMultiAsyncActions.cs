/*
<copyright file="BGMultiAsyncActions.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public partial class BGMultiAsyncActions
    {
        private readonly List<Action> actions = new List<Action>();
        private int index;

        public float Progress => index / (float)(actions.Count + 1);

        public int CountAction => actions.Count;

        private Action current;

        private readonly Action finalAction;

        public BGMultiAsyncActions(Action finalAction)
        {
            this.finalAction = finalAction;
        }

        public void AddAction(Action action)
        {
            actions.Add(action);
        }

        public void Start()
        {
            index = 0;
            if (actions.Count == 0) return;
            current = actions[index];
        }

        public void Next()
        {
            index++;
            if (index >= actions.Count)
            {
                index = 0;
                finalAction();
            }
            else current = actions[index];
        }

        public void Tick()
        {
            if (current != null)
            {
                var task = current;
                current = null;
                try
                {
                    task();
                }
                catch
                {
                    finalAction();
                }
            }
        }
    }
}