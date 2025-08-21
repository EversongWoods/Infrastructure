/*
<copyright file="BGBehaviorSetByNameV1.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

namespace Origine.BGDatabase.Editor
{
    public class BGBehaviorSetByNameV1 : BGBehaviorSetterV1
    {
        protected override BGBehaviorLocatorV1 Locator => new BGBehaviorLocatorV1.LocateByName();


        public BGBehaviorSetByNameV1(BuildContext context) : base(context)
        {
        }
    }
}