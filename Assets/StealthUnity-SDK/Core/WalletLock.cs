using Core;
using System;
using System.Threading.Tasks;

public class WalletLock : XstCall
{
    public async Task<bool> FetchWalletLock()
    {
        try
        {
            await Client.WalletLockAsync();
            return true;
        }
        catch (Exception ex)
        {
            RpcHandler.ReportError("walletlock", ex);
            return false;
        }
    }
}
