using Core;
using System;
using System.Threading.Tasks;

public class GetAccountAddress : XstCall
{
    public async Task<string> FetchAccountAddress(string accountName)
    {
        try
        {
            return await Client.GetAccountAddressAsync(accountName);
        }
        catch (Exception ex)
        {
            return RpcHandler.ReportError("getaccountaddress", ex);
        }
    }
}
