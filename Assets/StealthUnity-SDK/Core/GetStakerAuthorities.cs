using Core;
using System;
using System.Threading.Tasks;
using Xst.Rpc.Models;

public class GetStakerAuthorities : XstCall
{
    public async Task<string> FetchStakerAuthorities(string stakerName)
    {
        try
        {
            XstStakerAuthorities authorities = await Client.GetStakerAuthoritiesAsync(stakerName);

            if (authorities == null) return "No data found!";

            return string.Join("\n\n", new[]
            {
                Describe("Owner", authorities.Owner),
                Describe("Manager", authorities.Manager),
                Describe("Delegate", authorities.Delegate),
                Describe("Controller", authorities.Controller)
            });
        }
        catch (Exception ex)
        {
            return RpcHandler.ReportError("getstakerauthorities", ex);
        }
    }

    private static string Describe(string role, XstStakerAuthority authority)
    {
        string address = authority != null && !string.IsNullOrEmpty(authority.Address)
            ? authority.Address : "N/A";

        string pubkey = authority != null && !string.IsNullOrEmpty(authority.PubKey)
            ? authority.PubKey : "N/A";

        return role + " Address: " + address + "\n" +
               role + " PubKey: " + pubkey;
    }
}
