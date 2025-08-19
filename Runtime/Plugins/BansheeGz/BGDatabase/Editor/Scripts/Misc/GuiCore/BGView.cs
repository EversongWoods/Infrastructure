/*
<copyright file="BGView.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public abstract partial class BGView : IDisposable
    {
        public abstract void Gui();

        public virtual void Reset()
        {
        }

        public virtual void Dispose()
        {
        }

        public virtual int ChildrenCount => 0;


        public class DefaultView : BGView
        {
            private readonly Action action;

            public DefaultView(Action action)
            {
                this.action = action;
            }

            public override void Gui()
            {
                action();
            }
        }
    }
}