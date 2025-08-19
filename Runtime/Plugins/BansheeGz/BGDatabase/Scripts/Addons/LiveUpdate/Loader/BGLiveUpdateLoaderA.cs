/*
<copyright file="BGLiveUpdateLoaderA.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net;
using Debug = UnityEngine.Debug;

namespace Origine.BGDatabase
{
    /// <summary>
    /// Abstract loader to use for LiveUpdate addon
    /// </summary>
    public abstract class BGLiveUpdateLoaderA
    {
        /// <summary>
        /// Method is called after all individual requests are complete (at the end of data loading)
        /// Can be used for delayed data loading if batching is used
        /// </summary>
        public abstract void Complete();
        /// <summary>
        /// Loads text data using parameters, provided by the context object
        /// </summary>
        public abstract void Load(LoadContext context, Action<LoadResultText> callback);
        /// <summary>
        /// Loads binary data using parameters, provided by the context object
        /// </summary>
        public abstract void Load(LoadContext context, Action<LoadResultBinary> callback);

        /// <summary>
        /// Abstract container for the loaded data
        /// </summary>
        public abstract class LoadResult<T>
        {
            public readonly string Error;
            public readonly T Result;

            public bool IsError => Error != null;

            public LoadResult(string error, T result)
            {
                Error = error;
                Result = result;
            }
        }

        /// <summary>
        /// Container for text result
        /// </summary>
        public class LoadResultText : LoadResult<string>
        {
            public LoadResultText(string error, string result) : base(error, result)
            {
            }
        }

        /// <summary>
        /// Container for binary result
        /// </summary>
        public class LoadResultBinary : LoadResult<byte[]>
        {
            public LoadResultBinary(string error, byte[] result) : base(error, result)
            {
            }
        }

        /// <summary>
        /// Data container for load request context
        /// </summary>
        public class LoadContext
        {
            /// <summary>
            /// Request URL
            /// </summary>
            public readonly string Url;
            /// <summary>
            /// Request HTTP Method
            /// </summary>
            public readonly BGLiveUpdateHttpMethodEnum Method;
            /// <summary>
            /// Request HTTP parameters
            /// </summary>
            public readonly List<Tuple<string, string>> httpParameters = new List<Tuple<string, string>>();
            /// <summary>
            /// Request HTTP headers
            /// </summary>
            public readonly List<Tuple<string, string>> httpHeaders = new List<Tuple<string, string>>();

            public LoadContext(string url, BGLiveUpdateHttpMethodEnum method = BGLiveUpdateHttpMethodEnum.Default)
            {
                Url = url;
                Method = method;
            }

            public LoadContext(string url, BGLiveUpdateHttpMethodEnum method, List<Tuple<string, string>> httpParameters, List<Tuple<string, string>> httpHeaders)
            {
                Url = url;
                Method = method;
                if (httpParameters != null) this.httpParameters.AddRange(httpParameters);
                if (httpHeaders != null) this.httpHeaders.AddRange(httpHeaders);
            }
        }
    }
}