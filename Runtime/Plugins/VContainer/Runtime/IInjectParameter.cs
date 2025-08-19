using System;

namespace Origine
{
    public interface IInjectParameter
    {
        bool Match(Type parameterType, string parameterName);
        object Value { get; }
    }
}