using Core;
using System;
using System.Threading.Tasks;
using UnityEngine;
using TMPro;
using Xst.Rpc.Models;

public class WalletStatus : XstCall
{
    public TMP_Text walletStatusText;

    private async void Start()
    {
        await UpdateWalletStatus();
    }

    public async Task UpdateWalletStatus()
    {
        try
        {
            XstInfo info = await Client.GetInfoAsync();

            bool unlocked = info.UnlockedUntil.GetValueOrDefault() != 0;

            walletStatusText.text = unlocked ? "Unlocked" : "Locked";
            walletStatusText.color = unlocked ? Color.green : Color.red;
        }
        catch (Exception ex)
        {
            walletStatusText.text = "Error fetching wallet status";
            walletStatusText.color = Color.yellow;
            RpcHandler.ReportError("getinfo", ex);
        }
    }
}
