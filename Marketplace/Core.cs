using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace
{
    internal class Core
    {
        public static MarketplaceDBEntities Context = new MarketplaceDBEntities();
        public static Users CurrentUser { get; set; }
        public static bool IsGuest { get; set; }
    }
}
