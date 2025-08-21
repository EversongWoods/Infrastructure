/*
<copyright file="BGOath2WindowRedirect.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    [Obfuscation(Exclude = true, ApplyToMembers = true)]
    //some code is copied from https://github.com/googlesamples/oauth-apps-for-windows/blob/master/OAuthDesktopApp/OAuthDesktopApp/MainWindow.xaml.cs
    internal class BGOath2WindowRedirect : EditorWindow
    {
        public const string TokenReceived = "Token received";

        //auto
        private string token;
        private string error;

        //manual
        private string manualToken;
        private bool enterManually;

        private Action<string, int> tokenAction;

        //http server
        private HttpListener http;
        private int httpPort = -1;
        private Thread httpThread;
        private int lastHttpPort;

        //sync
        private readonly object httpLock = new object();

        public BGOath2WindowRedirect() => titleContent.text = "Oath token Request";

        public static void ShowUp(BGGoogleSheetRefreshTokenServiceIV2 service, Action<string, int> tokenAction)
        {
            if (service == null) throw new Exception("Google service is null");
            var instance = GetWindow<BGOath2WindowRedirect>();
            instance.tokenAction = tokenAction;

            try
            {
                instance.StartHttpListener(service);
            }
            catch (Exception e)
            {
                instance.error = e.Message ?? "Unknown error";
            }

            instance.ShowPopup();
        }

        private void OnGUI()
        {
            BGEditorUtility.WindowLayout("Google token receiver", () =>
            {
                if (tokenAction == null)
                {
                    BGEditorUtility.HelpBox("Please re-open this window because the context was lost", MessageType.Error);
                    return;
                }
                
                var status = Status;
                if (status == TokenReceived)
                {
                    tokenAction(token, lastHttpPort);
                    Close();
                    return;
                }

                BGEditorUtility.HelpBox("Do not close this window until code is received!", MessageType.Info);
                GUILayout.Label("Status: " + status, BGStyle.Editor_label);
                if (enterManually)
                {
                    manualToken = EditorGUILayout.TextField("Code: ", manualToken, BGStyle.Editor_textField);
                    if (GUILayout.Button("Go!", BGStyle.Button))
                    {
                        BGEditorUtility.ExitIf(string.IsNullOrEmpty(manualToken), "Please copy the value from the browser and paste here");
                        tokenAction(manualToken, lastHttpPort);
                        Close();
                    }
                }
                else
                {
                    BGEditorUtility.Horizontal(() =>
                    {
                        if (GUILayout.Button("I want to enter token manually >>", BGStyle.Button)) enterManually = true;
                        GUILayout.FlexibleSpace();
                    });
                }
            });
            Repaint();
        }

        private void OnDestroy() => StopHttpListener(null, null);

        private string Status
        {
            get
            {
                lock (httpLock)
                {
                    if (error != null) return error;
                    if (http == null)
                    {
                        if (token != null) return TokenReceived;
                        return "ERROR: http listener is not initialized";
                    }

                    return $"Listening for the token on port {httpPort}...";
                }
            }
        }

        private void StartHttpListener(BGGoogleSheetRefreshTokenServiceIV2 service)
        {
            lock (httpLock)
            {
                token = null;
                enterManually = false;
                error = null;
                if (http != null) Application.OpenURL(service.GetUrl(httpPort));
                else
                {
                    httpPort = lastHttpPort = GetRandomUnusedPort();
                    Application.OpenURL(service.GetUrl(httpPort));

                    http = new HttpListener();
                    http.Prefixes.Add($"http://{IPAddress.Loopback}:{httpPort}/");
                    http.Start();
                    httpThread = new Thread(() =>
                    {
                        HttpListenerContext context;
                        try
                        {
                            context = http.GetContext();
                        }
                        catch (HttpListenerException e)
                        {
                            return;
                        }
                        var request = context.Request;
                        var response = context.Response;
                        var buffer = Encoding.UTF8.GetBytes("<html><body style='color:green;font-size:xx-large;'>Please close this page and return to Unity Editor.</body></html>");
                        response.ContentLength64 = buffer.Length;
                        var responseOutput = response.OutputStream;
                        responseOutput.Write(buffer, 0, buffer.Length);
                        responseOutput.Close();

                        var finalError = request.QueryString.Get("error");
                        string code = null;
                        if (finalError == null) code = request.QueryString.Get("code");

                        StopHttpListener(finalError, finalError == null ? code : null);
                    });
                    httpThread.Start();
                }
            }
        }

        private void StopHttpListener(string error, string token)
        {
            lock (httpLock)
            {
                this.error = error;
                this.token = token;
                if (http == null) return;
                http.Stop();
                lastHttpPort = httpPort;
                httpPort = -1;
                http = null;
            }
        }

        private static int GetRandomUnusedPort()
        {
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            var port = ((IPEndPoint)listener.LocalEndpoint).Port;
            listener.Stop();
            return port;
        }

    }
}