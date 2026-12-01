using System;
using System.Collections.Generic;
using System.Text;

namespace lab10
{
    public class Transaction
    {
        public DateTime Date { get; set; }
        public string Type { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
    }
}
