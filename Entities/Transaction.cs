using G_NET_33_EFCore04.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using G_NET_33_EFCore04.Enums;

namespace G_NET_33_EFCore04.Entities
{
    public class Transaction
    {
        public int TransactionNumber { get; set; }

        public DateTime TransactionDate { get; set; }

        public decimal Amount { get; set; }

        public TransactionType TransactionType { get; set; }

        public string Description { get; set; }

        public string AccountNumber { get; set; }

        public Account Account { get; set; }
    }
}
