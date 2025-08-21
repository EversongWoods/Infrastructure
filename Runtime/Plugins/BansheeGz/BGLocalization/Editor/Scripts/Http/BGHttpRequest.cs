/*
<copyright file="BGHttpRequest.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using UnityEditor;
using UnityEngine.Networking;

namespace Origine.BGDatabase.Editor
{
    public partial class BGHttpRequest : BGHttpRequestA
    {
        private UnityWebRequest request;
        private UnityWebRequestAsyncOperation handler;
        private Action<string, bool> onCompleted;

        protected void Send(RequestModel req, Action<string, bool> onCompleted)
        {
            if (request != null) return;

            this.onCompleted = onCompleted;
            request = req.Send(out handler);
            EditorApplication.update += WaitForEnd;
        }

        private void WaitForEnd()
        {
            if (!request.isDone) return;
            EditorApplication.update -= WaitForEnd;

            try
            {
                error = request.responseCode == 200 ? null : "Error " + request.responseCode + ": " + request.error + ", " + request.downloadHandler.text;
                onCompleted(request.downloadHandler.text, error != null);
            }
            catch
            {
                // ignored
            }

            request.Dispose();
            request = null;
            BGRepoWindow.RepaintInstance();
            // if (BGRepoWindow.Active) BGRepoWindow.Instance.Repaint();
//                if (BGPopup.Instance != null) BGPopup.Instance.Repaint();
        }
    }
}