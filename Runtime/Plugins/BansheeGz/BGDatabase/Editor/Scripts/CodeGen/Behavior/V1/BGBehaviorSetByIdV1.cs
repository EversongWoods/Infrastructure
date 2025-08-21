/*
<copyright file="BGBehaviorSetByIdV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBehaviorSetByIdV1 : BGBehaviorSetterV1
    {
        protected override BGBehaviorLocatorV1 Locator => new BGBehaviorLocatorV1.LocateById();


        public BGBehaviorSetByIdV1(BuildContext context) : base(context)
        {
        }
    }
}