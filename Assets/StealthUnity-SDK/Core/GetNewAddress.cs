using Core;
using System;
using System.Threading.Tasks;

public class GetNewAddress : XstCall
{
    public async Task<string> FetchNewAddress(string account = null)
    {
        try
        {
            return await Client.GetNewAddressAsync(string.IsNullOrEmpty(account) ? null : account);
        }
        catch (Exception ex)
        {
            return RpcHandler.ReportError("getnewaddress", ex);
        }
    }
}
