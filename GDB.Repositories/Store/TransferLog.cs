using GDB.Business.Entities.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GDB.Repositories.Store
{
    public class TransferLog
    {
        static Dictionary<string, Dictionary<DateOnly, List<TransferDTO>>> transferLogs;

        static TransferLog()
        {
            transferLogs = new Dictionary<string, Dictionary<DateOnly, List<TransferDTO>>>();
        }

        public static void AddTransaction(string customerId, TransferDTO transaction)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            // Ensure customer dictionary exists
            if (!transferLogs.TryGetValue(customerId, out var customerTransfers))
            {
                customerTransfers = new Dictionary<DateOnly, List<TransferDTO>>();
                transferLogs[customerId] = customerTransfers;
            }

            // Ensure today's list exists
            if (!customerTransfers.TryGetValue(today, out var transactionsForToday))
            {
                transactionsForToday = new List<TransferDTO>();
                customerTransfers[today] = transactionsForToday;
            }

            // Add transaction
            transactionsForToday.Add(transaction);
            
        }

        public static List<TransferDTO> GetTranfers(string customerNumber,DateOnly date)
        {
            if (transferLogs.TryGetValue(customerNumber, out var customerTransfers) &&
        customerTransfers.TryGetValue(date, out var transfersForDay))
            {
                return transfersForDay;
            }

            return new List<TransferDTO>(); 
        }
    }
}
