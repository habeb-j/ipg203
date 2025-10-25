using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ipg203
{

    // فئة ساكنة للـ validation
    public static class Validator
    {
        public static bool IsValidName(string name) => !string.IsNullOrWhiteSpace(name) && name.Trim().Length >= 2;
        public static bool IsValidPrice(double price) => price >= 0.0;
        public static bool IsValidStock(int stock) => stock >= 0;
        public static bool IsValidQuantity(int qty) => qty > 0;
    }

}
