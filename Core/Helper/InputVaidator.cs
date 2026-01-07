using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace warehousApp.Core.Helper
{
    public static class InputVaidator
    {
        public static bool IsValidName(string input)
        {
            return Regex.IsMatch(input, @"[A-Za-z\s]{2,}$");
        }
        public static bool IsValidPrice(string input)
        {
            return Regex.IsMatch(input, @"^\d+(\.\d{1.2})?$");
        }

        public static bool IsValidQuantity(string input)
        {
            return Regex.IsMatch(input, @"^[1-9]\d*$");
        }

    }
}
