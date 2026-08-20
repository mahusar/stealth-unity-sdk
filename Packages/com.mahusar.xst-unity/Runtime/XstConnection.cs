using System;
using UnityEngine;
using Xst.Rpc;

namespace Xst.Unity
{
    public static class XstConnection
    {
        private static XstClientOptions options;
        private static XstClient client;

        public static bool IsConfigured
        {
            get { return options != null; }
        }

        public static void Configure(XstSettings settings, string user, string password)
        {
            if (settings == null)
            {
                throw new ArgumentNullException("settings");
            }

            Configure(settings.CreateOptions(user, password));
        }

        public static void Configure(XstClientOptions newOptions)
        {
            if (newOptions == null)
            {
                throw new ArgumentNullException("newOptions");
            }

            Release();
            options = newOptions;
        }

        public static XstClient Client
        {
            get
            {
                if (options == null)
                {
                    throw new InvalidOperationException(
                        "XstConnection is not configured. Call XstConnection.Configure before using Client.");
                }

                if (client == null)
                {
                    client = new XstClient(options);
                }

                return client;
            }
        }

        public static void Release()
        {
            if (client != null)
            {
                client.Dispose();
                client = null;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetForPlaySession()
        {
            Release();
            options = null;
            Application.quitting -= Release;
            Application.quitting += Release;
        }
    }
}
