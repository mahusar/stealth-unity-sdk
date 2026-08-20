using Core;
using System;
using System.Threading.Tasks;
using Xst.Rpc.Models;

public class ValidateAddress : XstCall
{
    public async Task<string> FetchValidation(string address)
    {
        try
        {
            XstAddressValidation result = await Client.ValidateAddressAsync(address);

            if (result == null) return "Error validating address.";

            return $"Address: {result.Address}\n" +
                   $"Status: {(result.IsValid ? "Valid" : "Invalid")}\n" +
                   $"Owned by Wallet: {(result.IsMine ? "Yes" : "No")}\n" +
                   $"Watch-Only: {(result.WatchOnly ? "Yes" : "No")}\n" +
                   $"Script Address: {(result.IsScript ? "Yes" : "No")}\n" +
                   $"Public Key: {(string.IsNullOrEmpty(result.PubKey) ? "N/A" : result.PubKey)}\n" +
                   $"Compressed: {(result.IsCompressed.GetValueOrDefault() ? "Yes" : "No")}\n" +
                   $"Account: {(string.IsNullOrEmpty(result.Account) ? "N/A" : result.Account)}";
        }
        catch (Exception ex)
        {
            return RpcHandler.ReportError("validateaddress", ex);
        }
    }
}
