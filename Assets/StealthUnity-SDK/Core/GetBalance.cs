using Core;
using System;
using System.Threading.Tasks;

public class GetBalance : XstCall
{
    public async Task<decimal> FetchBalance(string account = "*", int minConf = 1)
    {
        try
        {
            return await Client.GetBalanceAsync(account, minConf);
        }
        catch (Exception ex)
        {
            RpcHandler.ReportError("getbalance", ex);
            return 0m;
        }
    }
}
