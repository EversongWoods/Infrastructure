/*
<copyright file="BGTreeViewFilter.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGTreeViewFilter : BGTreeView<BGFilterFunctionA>
    {
        private readonly BGFilterFunctionRoot root;

        public BGTreeViewFilter(BGFilterFunctionRoot root, string name) : base(name)
        {
            this.root = root;
            ReConstruct();
        }

        protected override void ItemUi(BGFilterFunctionA obj, GUIStyle style, bool isCurrent)
        {
            if (obj is BGFilterFunctionGroup) base.ItemUi(obj, style, isCurrent);
            else
            {
                var funcObj = (BGFilterFunction)obj;
                if (funcObj.Error == null) base.ItemUi(obj, style, isCurrent);
                else
                    //has error
                    GUILayout.Label(obj.Name,
                        Equals(Selected, obj) ? new GUIStyle(BGStyle.CellSelected) { normal = { textColor = Color.red } } : new GUIStyle(BGStyle.Cell) { normal = { textColor = Color.red } });
            }
        }

        public void ReConstruct()
        {
            Roots.Clear();
            var rootNode = new BGTreeNode<BGFilterFunctionA>(this, root);
            Gather(rootNode);
            Roots.Add(rootNode);
        }

        private void Gather(BGTreeNode<BGFilterFunctionA> current)
        {
            var model = current.Model;
            if (model is BGFilterFunctionGroup @group)
            {
                @group.ForEachFunctionGroup(functionGroup => Gather(new BGTreeNode<BGFilterFunctionA>(this, functionGroup) { Parent = current }));
                @group.ForEachFunction(function => new BGTreeNode<BGFilterFunctionA>(this, function) { Parent = current });
            }
        }
    }
}