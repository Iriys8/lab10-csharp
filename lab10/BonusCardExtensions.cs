using System.Collections.Generic;
using System.Linq;

namespace lab10
{
    public static class BonusCardExtensions
    {
        public static bool CanRedeem(this BonusCard card, decimal amount) => amount > 0 && card.Balance >= amount;

        public static decimal GetAverageTransaction(this BonusCard card) => card.Transactions.Count == 0 ? 0 : card.Transactions.Average(t => t.Amount);

        public static IEnumerable<Transaction> GetRecentOperations(this BonusCard card, int count) => card.Transactions.OrderByDescending(t => t.Date).Take(count);

        public static string ToDisplayString(this BonusCard card) => $"{card.CardNumber} - {card.OwnerName} ({card.Balance:F2} бонусов)";
    }
}
