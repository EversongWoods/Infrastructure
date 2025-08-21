/*
<copyright file="BGButtonTextRequest.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase.Editor
{
    public class BGButtonTextRequest : IDisposable
    {
        private static readonly BGButtonTextRequest I = new BGButtonTextRequest();

        public BGEntity Entity;
        public BGField Field;

        private BGButtonTextRequest()
        {
        }

        public static BGButtonTextRequest Get(BGEntity entity, BGField field)
        {
            I.Entity = entity;
            I.Field = field;
            return I;
        }

        public void Dispose()
        {
            Entity = null;
            Field = null;
        }
    }
}