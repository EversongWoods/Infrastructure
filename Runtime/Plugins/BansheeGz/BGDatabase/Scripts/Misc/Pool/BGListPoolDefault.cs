using System.Collections.Generic;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Generic default list pool with static instance  
    /// </summary>
    public class BGListPoolDefault<T> : BGObjectPool<List<T>>
    {
        private static readonly BGListPoolDefault<T> I = new BGListPoolDefault<T>();

        private BGListPoolDefault() : base(() => new List<T>(), null)
        {
        }

        /// <summary>
        /// To be used with using operator
        /// </summary>
        public static BGSharedListValue<T> SharedList => new BGSharedListValue<T>(I);

    }
}