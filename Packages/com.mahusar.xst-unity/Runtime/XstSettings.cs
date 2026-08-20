using System;
using UnityEngine;
using Xst.Rpc;

namespace Xst.Unity
{
    [CreateAssetMenu(fileName = "XstSettings", menuName = "Stealth XST/Settings")]
    public class XstSettings : ScriptableObject
    {
        [SerializeField] private string host = "127.0.0.1";
        [SerializeField] private int port = XstClientOptions.DefaultPort;
        [SerializeField] private bool useSsl;
        [SerializeField] private string path = "/";
        [SerializeField] private int timeoutSeconds = 30;

        public string Host
        {
            get { return host; }
            set { host = value; }
        }

        public int Port
        {
            get { return port; }
            set { port = value; }
        }

        public bool UseSsl
        {
            get { return useSsl; }
            set { useSsl = value; }
        }

        public string Path
        {
            get { return path; }
            set { path = value; }
        }

        public int TimeoutSeconds
        {
            get { return timeoutSeconds; }
            set { timeoutSeconds = value; }
        }

        public XstClientOptions CreateOptions(string user, string password)
        {
            var options = new XstClientOptions();
            options.Host = string.IsNullOrEmpty(host) ? "127.0.0.1" : host;
            options.Port = port <= 0 ? XstClientOptions.DefaultPort : port;
            options.UseSsl = useSsl;
            options.Path = string.IsNullOrEmpty(path) ? "/" : path;
            options.Username = user;
            options.Password = password;
            options.Timeout = TimeSpan.FromSeconds(timeoutSeconds <= 0 ? 30 : timeoutSeconds);
            options.UserAgent = "Xst.Unity";
            return options;
        }
    }
}
