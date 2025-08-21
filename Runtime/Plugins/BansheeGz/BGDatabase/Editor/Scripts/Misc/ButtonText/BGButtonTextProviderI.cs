/*
<copyright file="BGButtonTextProviderI.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public interface BGButtonTextProviderI
    {
        BGButtonTextResponse GetButtonText(BGButtonTextRequest request);
    }
}