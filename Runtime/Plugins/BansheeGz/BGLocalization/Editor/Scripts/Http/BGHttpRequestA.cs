/*
<copyright file="BGHttpRequestA.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine.Networking;

namespace Origine.BGDatabase.Editor
{
    public partial class BGHttpRequestA
    {
        protected string error;

        public string Error => error;

        public class RequestModel
        {
            public enum RequestModelMethod
            {
                Post,
                Get
            }

            public string Url;
            public string User;
            public string Password;
            private Dictionary<string, string> header2Value;
            private Dictionary<string, string> key2Value;
            public string body;
            public RequestModelMethod method = RequestModelMethod.Post;

            public RequestModel(string url)
            {
                Url = url;
            }

            public string Body
            {
                set => body = value;
            }

            public void AddHeader(string key, string value)
            {
                header2Value = header2Value ?? new Dictionary<string, string>();
                header2Value[key] = value;
            }

            public void AddParameter(string key, string value)
            {
                key2Value = key2Value ?? new Dictionary<string, string>();
                key2Value[key] = value;
            }

            //for backward compatibility
            public UnityWebRequest Send() => Send(out var handler);

            public UnityWebRequest Send(out UnityWebRequestAsyncOperation handler)
            {
                if (!string.IsNullOrEmpty(User) && !string.IsNullOrEmpty(Password)) AddHeader("AUTHORIZATION", "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(User + ":" + Password)));

                UnityWebRequest request;
                if (string.IsNullOrEmpty(body)) request = method == RequestModelMethod.Post ? UnityWebRequest.Post(Url, key2Value) : UnityWebRequest.Get(Url);
                else
                    //request with body (we need this to prevent body from URL encoding)
                    request = new UnityWebRequest(Url)
                    {
                        uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body)),
                        downloadHandler = new DownloadHandlerBuffer(),
                        method = method == RequestModelMethod.Post ? UnityWebRequest.kHttpVerbPOST : UnityWebRequest.kHttpVerbGET
                    };

                if (header2Value?.Count > 0)
                    foreach (var pair in header2Value)
                        request.SetRequestHeader(pair.Key, pair.Value);

                handler = request.SendWebRequest();
                return request;
            }
        }
    }
}