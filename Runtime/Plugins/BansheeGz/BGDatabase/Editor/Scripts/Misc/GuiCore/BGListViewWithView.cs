/*
<copyright file="BGListViewWithView.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;

namespace Origine.BGDatabase.Editor
{
    public partial class BGListViewWithView : BGListView<BGListViewWithView.ListItemWithView>
    {
        protected BGListViewWithView(string name, List<ListItemWithView> list) : base(name, () => list)
        {
        }

        public class ListItemWithView : BGObjectWithNameI
        {
            private readonly BGId id;
            protected readonly string name;
            protected readonly BGView view;

            public ListItemWithView(string name, BGView view)
            {
                this.name = name;
                this.view = view;
                id = BGId.NewId;
            }

            public BGId Id => id;

            public string Name => name;

            public BGView View => view;
        }
    }
}