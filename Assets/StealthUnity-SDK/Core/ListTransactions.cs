using Core;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xst.Rpc.Models;

public class ListTransactions : XstCall
{
    public async Task<List<Transaction>> FetchTransactions(int count = 30)
    {
        try
        {
            IReadOnlyList<XstTransactionSummary> rows =
                await Client.ListTransactionsAsync("*", count);

            List<Transaction> transactions = new List<Transaction>(rows.Count);

            foreach (XstTransactionSummary row in rows)
            {
                transactions.Add(new Transaction
                {
                    account = row.Account,
                    address = row.Address,
                    category = row.Category,
                    amount = row.Amount,
                    confirmations = row.Confirmations,
                    txid = row.TxId
                });
            }

            return transactions;
        }
        catch (Exception ex)
        {
            RpcHandler.ReportError("listtransactions", ex);
            return new List<Transaction>();
        }
    }
}

[System.Serializable]
public class Transaction
{
    public string account;
    public string address;
    public string category;
    public decimal amount;
    public int confirmations;
    public string txid;
}
