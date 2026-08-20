using System;
using UnityEngine;
using Xst.Rpc;
using Xst.Unity;

namespace Core
{
    public class RpcHandler : MonoBehaviour
    {
        public const string DefaultUrl = "http://127.0.0.1:46502/";

        private static RpcHandler instance;

        public string rpcUser;
        public string rpcPassword;
        public string rpcUrl;

        public static RpcHandler GetInstance()
        {
            if (instance == null)
            {
                GameObject obj = new GameObject("RpcHandler");
                instance = obj.AddComponent<RpcHandler>();
                DontDestroyOnLoad(obj);
            }
            return instance;
        }

        public XstClient Client
        {
            get
            {
                if (!XstConnection.IsConfigured)
                {
                    Apply();
                }
                return XstConnection.Client;
            }
        }

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
                LoadRpcSettings();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                XstConnection.Release();
                instance = null;
            }
        }

        public void LoadRpcSettings()
        {
            rpcUser = PlayerPrefs.GetString("RPC_User", "defaultuser");
            rpcPassword = PlayerPrefs.GetString("RPC_Password", "defaultpassword");
            rpcUrl = PlayerPrefs.GetString("RPC_Url", DefaultUrl);

            Apply();
        }

        public void SaveRpcSettings(string user, string password, string url)
        {
            rpcUser = user;
            rpcPassword = password;
            rpcUrl = url;

            PlayerPrefs.SetString("RPC_User", rpcUser);
            PlayerPrefs.SetString("RPC_Password", rpcPassword);
            PlayerPrefs.SetString("RPC_Url", rpcUrl);
            PlayerPrefs.Save();

            Apply();
        }

        public static string DescribeError(Exception ex)
        {
            return XstErrors.Describe(ex);
        }

        public static string ReportError(string method, Exception ex)
        {
            return XstErrors.Report(method, ex);
        }

        private void Apply()
        {
            XstConnection.Configure(BuildOptions());
            WarnIfPortLooksWrong();
        }

        private XstClientOptions BuildOptions()
        {
            var options = new XstClientOptions
            {
                Username = rpcUser,
                Password = rpcPassword,
                Timeout = TimeSpan.FromSeconds(30),
                UserAgent = "StealthUnity-SDK"
            };

            Uri uri;
            if (Uri.TryCreate(rpcUrl, UriKind.Absolute, out uri))
            {
                options.Host = uri.Host;
                options.Port = uri.IsDefaultPort ? XstClientOptions.DefaultPort : uri.Port;
                options.Path = string.IsNullOrEmpty(uri.AbsolutePath) ? "/" : uri.AbsolutePath;
                options.UseSsl = uri.Scheme == Uri.UriSchemeHttps;
            }
            else
            {
                Debug.LogError("RPC_Url is not a valid URL: '" + rpcUrl +
                               "'. Using " + DefaultUrl + " instead.");
            }

            return options;
        }

        private void WarnIfPortLooksWrong()
        {
            Uri uri;
            if (!Uri.TryCreate(rpcUrl, UriKind.Absolute, out uri)) return;

            int port = uri.IsDefaultPort ? XstClientOptions.DefaultPort : uri.Port;

            if (port != XstClientOptions.DefaultPort && port != XstClientOptions.DefaultTestnetPort)
            {
                Debug.LogWarning("RPC port is " + port + ". The Stealth daemon listens on " +
                                 XstClientOptions.DefaultPort + " on mainnet and " +
                                 XstClientOptions.DefaultTestnetPort + " on testnet.");
            }
        }
    }
}
