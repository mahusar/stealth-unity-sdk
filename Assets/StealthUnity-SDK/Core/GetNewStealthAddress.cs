using Core;
using System;
using System.Threading.Tasks;

public class GetNewStealthAddress : XstCall
{
    public async Task<string> FetchNewStealthAddress(string label)
    {
        try
        {
            return await Client.GetNewStealthAddressAsync(label);
        }
        catch (Exception ex)
        {
            return RpcHandler.ReportError("getnewstealthaddress", ex);
        }
    }
}
