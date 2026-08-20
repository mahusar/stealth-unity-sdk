using Core;
using System;
using System.Threading.Tasks;

public class SendToStealthAddress : XstCall
{
    public async Task<string> SendStealthTransaction(string stealthAddress, decimal amount)
    {
        try
        {
            return await Client.SendToStealthAddressAsync(stealthAddress, amount);
        }
        catch (Exception ex)
        {
            return RpcHandler.ReportError("sendtostealthaddress", ex);
        }
    }
}
