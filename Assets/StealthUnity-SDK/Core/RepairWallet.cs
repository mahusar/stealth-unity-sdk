using Core;
using Newtonsoft.Json.Linq;
using System;
using System.Threading.Tasks;

public class RepairWallet : XstCall
{
    public async Task<string> RunRepairWallet()
    {
        try
        {
            JToken result = await Client.RepairWalletAsync();

            if (result == null || result.Type == JTokenType.Null)
                return "No result from daemon";

            JToken passed = result["wallet check passed"];
            if (passed != null)
                return passed.ToObject<bool>() ? "Wallet check passed" : "Wallet check failed";

            return result.ToString();
        }
        catch (Exception ex)
        {
            return RpcHandler.ReportError("repairwallet", ex);
        }
    }
}
