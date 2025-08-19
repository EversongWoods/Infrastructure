using System.Collections.Generic;

namespace Origine.Diagnostics
{
    public sealed class ResolveInfo
    {
        public Registration Registration { get; }
        public List<object> Instances { get; } = new List<object>();
        public int MaxDepth { get; set; } = -1;
        public int RefCount { get; set; }

        public ResolveInfo(Registration registration)
        {
            Registration = registration;
        }
    }
}
