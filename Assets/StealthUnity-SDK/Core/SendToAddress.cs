using Core;
using System;
using System.Threading.Tasks;

public class SendToAddress : XstCall
{
    public async Task<string> SendTransaction(string address, decimal amount)
    {
        try
        {
            return await Client.SendToAddressAsync(address, amount,
                comment: string.Empty, commentTo: string.Empty, feeless: true);
        }
        catch (Exception ex)
        {
            return RpcHandler.ReportError("sendtoaddress", ex);
        }
    }
}
