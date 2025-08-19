using R3;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using UnityEngine;

namespace Origine
{
    public class RedDotNode
    {
        public string ID { get; private set; }
        public ReactiveProperty<bool> IsActive { get; private set; }
        public IList<RedDotNode> Children { get; private set; }
        public IList<IRedDotCondition> Conditions { get; private set; }

        public RedDotNode(string id, IList<IRedDotCondition> conditions = null)
        {
            ID = id;
            IsActive = new ReactiveProperty<bool>(false);
            Children = new List<RedDotNode>();
            Conditions = conditions ?? new List<IRedDotCondition>();
        }

        public void AddChild(RedDotNode child) => Children.Add(child);
    }
}
