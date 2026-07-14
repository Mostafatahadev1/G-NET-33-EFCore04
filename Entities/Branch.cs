using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using G_NET_33_EFCore04.Enums;


namespace G_NET_33_EFCore04.Entities
{
    public class Branch
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public string PhoneNumber { get; set; }

        // Navigation Property (1:1)
        public Manager Manager { get; set; }

        // Navigation Property (1:M)
        public ICollection<Account> Accounts { get; set; }
    }
}
