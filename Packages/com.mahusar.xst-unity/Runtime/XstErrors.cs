using System;
using UnityEngine;
using Xst.Rpc;

namespace Xst.Unity
{
    public static class XstErrors
    {
        public static string Describe(Exception ex)
        {
            if (ex == null)
            {
                return string.Empty;
            }

            if (ex is XstAuthenticationException)
            {
                return "Error: daemon rejected rpcuser / rpcpassword. Check the RPC settings.";
            }

            XstRpcException rpc = ex as XstRpcException;
            if (rpc != null)
            {
                return rpc.Code.HasValue
                    ? "Error " + rpc.Code.Value + ": " + rpc.Message
                    : "Error: " + rpc.Message;
            }

            return "Error: " + ex.Message;
        }

        public static string Report(string method, Exception ex)
        {
            string text = Describe(ex);
            Debug.LogError("RPC " + method + " failed. " + text);
            return text;
        }
    }
}
