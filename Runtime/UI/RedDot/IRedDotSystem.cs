using R3;

using System;
using System.Collections.Generic;

namespace Origine
{
    public interface IRedDotCondition
    {
        Observable<bool> Observe();
    }

    public interface IRedDotSystem : IDisposable
    {
        RedDotNode CreateNode(string id, IList<IRedDotCondition> conditions = null);
        void AddChild(string parentId, string childId);
        Observable<bool> GetRedDotObservable(string id);
    }
}
