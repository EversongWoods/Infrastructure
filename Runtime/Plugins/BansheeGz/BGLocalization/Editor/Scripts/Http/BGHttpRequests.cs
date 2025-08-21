/*
<copyright file="BGHttpRequests.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine.Networking;

namespace Origine.BGDatabase.Editor
{
    public partial class BGHttpRequests : BGHttpRequestA
    {
        private const int NumberOfRequests = 8;

        private readonly Dictionary<BGId, UnityWebRequest> id2Request = new Dictionary<BGId, UnityWebRequest>(NumberOfRequests);
        private readonly Dictionary<BGId, RequestParamsA> id2Parameter = new Dictionary<BGId, RequestParamsA>();
        private readonly Dictionary<BGId, RequestParamsA> id2ParameterInProgress = new Dictionary<BGId, RequestParamsA>();

        private string url;
        private string user;
        private string password;
        private Action onComplete;
        public Action<RequestModel> RequestModelPostProcess;

        private bool inProgress = false;

        public bool InProgress => inProgress;


        public void Send(string url, string user, string password, List<RequestParamsA> parameters, Action onComplete)
        {
            if (parameters == null || parameters.Count == 0) return;
            if (inProgress) return;

            inProgress = true;
            this.url = url;
            this.user = user;
            this.password = password;
            this.onComplete = onComplete;
            id2Parameter.Clear();
            id2Request.Clear();
            id2ParameterInProgress.Clear();
            foreach (var parameter in parameters) id2Parameter[parameter.Id] = parameter;

            EditorApplication.update += WaitForEnd;
            WaitForEnd();
        }

        public void Send(string url, List<RequestParamsA> parameters, Action onComplete)
        {
            Send(url, null, null, parameters, onComplete);
        }

        private void WaitForEnd()
        {
            if (id2Request.Count > 0)
            {
                List<BGId> toRemove = null;

                foreach (var pair in id2Request)
                {
                    if (!pair.Value.isDone) continue;

                    toRemove = toRemove ?? new List<BGId>();
                    toRemove.Add(pair.Key);

                    var parameter = id2ParameterInProgress[pair.Key];
                    parameter.ResponseCode = pair.Value.responseCode;
                    parameter.Response = pair.Value.downloadHandler.text;
                    id2ParameterInProgress.Remove(pair.Key);
                }

                if (toRemove != null)
                    foreach (var id in toRemove)
                    {
                        if (id2Request.TryGetValue(id, out var req))
                        {
                            req.Dispose();
                            id2Request.Remove(id);
                        }
                    }
                        
            }

            if (id2Parameter.Count > 0 && id2Request.Count < NumberOfRequests)
            {
                var toRemove = new List<BGId>();
                foreach (var pair in id2Parameter)
                {
                    var requestParams = pair.Value;
                    id2ParameterInProgress[pair.Key] = requestParams;
                    toRemove.Add(pair.Key);

                    var req = new RequestModel(url)
                    {
                        User = user,
                        Password = password
                    };
                    switch (requestParams)
                    {
                        case RequestParamsForm form:
                        {
                            if (form.Name2Parameter != null && form.Name2Parameter.Count > 0)
                                foreach (var name2Param in form.Name2Parameter)
                                    req.AddParameter(name2Param.Key, name2Param.Value);
                            break;
                        }
                        case RequestParamsBody body:
                            req.Body = body.Body;
                            break;
                    }

                    RequestModelPostProcess?.Invoke(req);
                    id2Request[pair.Key] = req.Send();
                    if (id2Request.Count >= NumberOfRequests) break;
                }

                foreach (var id in toRemove) id2Parameter.Remove(id);
            }

            if (id2Request.Count > 0 || id2ParameterInProgress.Count > 0) return;
            EditorApplication.update -= WaitForEnd;
            inProgress = false;
            onComplete();
        }

        public abstract class RequestParamsA
        {
            public BGId Id;
            public long ResponseCode;
            public string Response;
        }

        public class RequestParamsForm : RequestParamsA
        {
            public Dictionary<string, string> Name2Parameter;
        }

        public class RequestParamsBody : RequestParamsA
        {
            public string Body;
        }
    }
}