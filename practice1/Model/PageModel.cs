using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace practice1.Model
{
    class PageModel
    {
        public int CustomerCount { get; set; }

        public string ProductStatus { get; set; }

        public DateTime OrderDate { get; set; }

        public decimal TransactionValue { get; set; }

        public DateTime ShipmentDelivery { get; set; }

        public bool LocationStatus { get; set; }
    }
}
