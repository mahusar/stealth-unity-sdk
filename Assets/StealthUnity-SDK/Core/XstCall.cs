using UnityEngine;
using Xst.Rpc;

namespace Core
{
    public abstract class XstCall : MonoBehaviour
    {
        protected static XstClient Client
        {
            get { return RpcHandler.GetInstance().Client; }
        }
    }
}
