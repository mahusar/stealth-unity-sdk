using Core;
using System;
using System.Threading.Tasks;
using UnityEngine;

public class WalletPassPhrase : XstCall
{
    private static readonly TimeSpan UnlockFor = TimeSpan.FromSeconds(99999999);

    public async Task<bool> FetchWalletPassPhrase(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            Debug.LogError("Password cannot be empty.");
            return false;
        }

        try
        {
            await Client.WalletPassphraseAsync(password, UnlockFor, false);
            return true;
        }
        catch (Exception ex)
        {
            RpcHandler.ReportError("walletpassphrase", ex);
            return false;
        }
    }
}
