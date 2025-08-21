using System;
using System.Collections.Generic;

namespace Origine.BGDatabase
{
    public interface BGMetaEntityWithEntitiesI<T> : BGMetaEntityContract where T:BGEntity
    {
        T[] RawArrayTyped { get; } 
        T GetEntityTyped(int index);
        T GetEntityTyped(BGId id);
        T GetEntityTyped(string name);
        void ForEachEntityTyped(Action<T> action, Predicate<T> filter = null, Comparison<T> sort = null);
        T FindEntityTyped(Predicate<T> filter);
        List<T> FindEntitiesTyped(Predicate<T> filter, List<T> result = null, Comparison<T> sort = null);
    }
}