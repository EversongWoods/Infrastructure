
using Cysharp.Threading.Tasks;

using R3;

using System.Collections.Generic;
using System.Linq;


namespace Origine
{
    public class RedDotSystem : GameModule, IRedDotSystem
    {
        private Dictionary<string, RedDotNode> redDotNodes = new Dictionary<string, RedDotNode>();
        private DisposableBag disposableBag = new DisposableBag();

        public RedDotNode CreateNode(string id, IList<IRedDotCondition> conditions = null)
        {
            if (!redDotNodes.TryGetValue(id, out var node))
            {
                node = new RedDotNode(id, conditions);
                redDotNodes[id] = node;
                SetupNodeObservables(node);
            }
            return node;
        }

        public void AddChild(string parentId, string childId)
        {
            if (redDotNodes.TryGetValue(parentId, out var parent) 
                && redDotNodes.TryGetValue(childId, out var child))
            {
                parent.AddChild(child);
                UpdateParentObservable(parent);
            }
        }

        private void SetupNodeObservables(RedDotNode node)
        {
            var obs = Observable
                .CombineLatest(node.Conditions
                .Select(c => c.Observe()))
                .Select(results => results.Any(r => r));

            obs.Subscribe(isActive => node.IsActive.Value = isActive).AddTo(ref disposableBag);
        }

        private void UpdateParentObservable(RedDotNode parent)
        {
            var childrenObservable = Observable.CombineLatest(parent.Children
                .Select(child => child.IsActive))
                .Select(results => results.Any(r => r));

            var conditionsObservable = Observable.CombineLatest(parent.Conditions
                .Select(c => c.Observe()))
                .Select(results => results.Any(r => r));

            Observable.CombineLatest(childrenObservable, conditionsObservable, (childrenActive, conditionsMet) => childrenActive || conditionsMet)
                .Subscribe(isActive => parent.IsActive.Value = isActive)
                .AddTo(ref disposableBag);
        }

        public Observable<bool> GetRedDotObservable(string id) => redDotNodes.TryGetValue(id, out var node) ? node.IsActive : Observable.Return(false);

        public void Dispose()
        {
            disposableBag.Dispose();
        }
    }
}
