using Core;
using System;
using System.Threading.Tasks;
using Xst.Rpc;
using Xst.Rpc.Models;

public class GetTransaction : XstCall
{
    public async Task<string> FetchTransaction(string txid)
    {
        if (string.IsNullOrEmpty(txid))
            return "Invalid TXID.";

        try
        {
            XstTransaction tx = await Client.GetTransactionAsync(txid);

            if (tx == null) return "Transaction not found.";

            string details = $"TXID: {tx.TxId}\n" +
                             $"Amount: {XstAmount.Format(tx.Amount)} XST\n" +
                             $"Confirmations: {tx.Confirmations}\n" +
                             $"Block Hash: {tx.BlockHash}\n" +
                             $"Time: {UnixTimeStampToDateTime(tx.Time)}\n" +
                             $"Details:\n";

            if (tx.Details != null)
            {
                foreach (XstTransactionDetail detail in tx.Details)
                {
                    details += $"- Address: {detail.Address}\n" +
                               $"  Category: {detail.Category}\n" +
                               $"  Amount: {XstAmount.Format(detail.Amount)} XST\n\n";
                }
            }

            return details;
        }
        catch (Exception ex)
        {
            return RpcHandler.ReportError("gettransaction", ex);
        }
    }

    private string UnixTimeStampToDateTime(long unixTimeStamp)
    {
        DateTime dt = DateTimeOffset.FromUnixTimeSeconds(unixTimeStamp).DateTime;
        return dt.ToString("yyyy-MM-dd HH:mm:ss");
    }
}
