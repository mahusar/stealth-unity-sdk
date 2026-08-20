using Core;
using System;
using System.Threading.Tasks;
using Xst.Rpc;
using Xst.Rpc.Models;

public class GetInfo : XstCall
{
    public async Task<string> FetchWalletInfo()
    {
        try
        {
            XstInfo info = await Client.GetInfoAsync();

            return $"Version: {info.Version}\n" +
                   $"Protocol Version: {info.ProtocolVersion}\n" +
                   $"Wallet Version: {info.WalletVersion}\n" +
                   $"Balance: {XstAmount.Format(info.Balance)} XST\n" +
                   $"New Mint: {XstAmount.Format(info.NewMint)} XST\n" +
                   $"Stake: {XstAmount.Format(info.Stake)} XST\n" +
                   $"Blocks: {info.Blocks}\n" +
                   $"Block Hash: {info.BlockHash}\n" +
                   $"Money Supply: {XstAmount.Format(info.MoneySupply)} XST\n" +
                   $"Connections: {info.Connections}\n" +
                   $"Proxy: {info.Proxy}\n" +
                   $"IP: {info.Ip}\n" +
                   $"Difficulty: {info.Difficulty}\n" +
                   $"Testnet: {info.Testnet}\n" +
                   $"Key Pool Oldest: {info.KeyPoolOldest}\n" +
                   $"Key Pool Size: {info.KeyPoolSize}\n" +
                   $"Pay Transaction Fee: {XstAmount.Format(info.PayTxFee)} XST\n" +
                   $"Unlocked Until: {(info.UnlockedUntil.HasValue ? info.UnlockedUntil.Value.ToString() : "locked")}\n" +
                   $"Errors: {info.Errors}";
        }
        catch (Exception ex)
        {
            return RpcHandler.ReportError("getinfo", ex);
        }
    }
}
