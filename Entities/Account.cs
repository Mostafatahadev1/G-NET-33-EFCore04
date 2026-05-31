using G_NET_33_EFCore04.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using G_NET_33_EFCore04.Enums;

namespace G_NET_33_EFCore04.Entities
{
    public class Account
    {
        public string AccountNumber { get; set; }

        public AccountType AccountType { get; set; }

        public DateTime OpeningDate { get; set; }

        public decimal Balance { get; set; }

        public string BranchCode { get; set; }

        public Branch Branch { get; set; }

        public ICollection<CustomerAccount> CustomerAccounts { get; set; }
            = new List<CustomerAccount>();

        public ICollection<Transaction> Transactions { get; set; }
            = new List<Transaction>();
    }
}
