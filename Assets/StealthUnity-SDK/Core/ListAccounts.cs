using Core;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xst.Rpc;

public class ListAccounts : XstCall
{
    public async Task<string> FetchAllAccounts()
    {
        try
        {
            IReadOnlyDictionary<string, decimal> accounts = await Client.ListAccountsAsync(1);

            if (accounts.Count == 0) return "No accounts found.";

            List<string> lines = new List<string>(accounts.Count);

            foreach (KeyValuePair<string, decimal> account in accounts)
            {
                string name = account.Key.Length == 0 ? "(default)" : account.Key;
                lines.Add(name + ": " + XstAmount.Format(account.Value) + " XST");
            }

            return string.Join("\n", lines);
        }
        catch (Exception ex)
        {
            return RpcHandler.ReportError("listaccounts", ex);
        }
    }
}
