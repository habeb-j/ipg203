using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ipg203
{
    public delegate void LowStockHandler(FurnitureItem item);
    public delegate void SaleCompletedHandler(FurnitureItem item, int quantity, double totalPrice);
}
