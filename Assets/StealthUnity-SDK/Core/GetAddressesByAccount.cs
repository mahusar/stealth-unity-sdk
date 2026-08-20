using Core;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class GetAddressesByAccount : XstCall
{
    public async Task<string> FetchAddresses(string account)
    {
        try
        {
            IReadOnlyList<string> addresses = await Client.GetAddressesByAccountAsync(account);

            return addresses.Count > 0
                ? string.Join("\n", addresses)
                : "No addresses found for this account.";
        }
        catch (Exception ex)
        {
            return RpcHandler.ReportError("getaddressesbyaccount", ex);
        }
    }
}
