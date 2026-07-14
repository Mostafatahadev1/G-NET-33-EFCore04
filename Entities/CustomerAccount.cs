using G_NET_33_EFCore04.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using G_NET_33_EFCore04.Enums;

namespace G_NET_33_EFCore04.Entities
{
    public class CustomerAccount
    {
        public int CustomerId { get; set; }

        public Customer Customer { get; set; }

        public string AccountNumber { get; set; }

        public Account Account { get; set; }

        public DateTime OwnershipStartDate { get; set; }

        public OwnershipType OwnershipType { get; set; }

        public AccountStatus AccountStatus { get; set; }
    }
}
