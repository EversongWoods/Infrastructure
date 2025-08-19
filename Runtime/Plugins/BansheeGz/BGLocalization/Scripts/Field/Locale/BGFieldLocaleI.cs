/*
<copyright file="BGFieldLocaleI.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;

namespace Origine.BGDatabase
{
    public partial interface BGFieldLocaleI : BGFieldLocalizationI
    {
        void EnsureStore();
        void DestroyStore();
    }

    public partial interface BGFieldLocaleWithDelegateI : BGFieldLocaleI
    {
        BGField FieldDelegate { get; }

        // void ResetFieldDelegate();
        int EnsureDelegateEntity(BGId entityId);
    }
}