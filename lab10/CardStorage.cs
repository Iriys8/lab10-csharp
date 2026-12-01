using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace lab10
{
    public static class CardStorage
    {
        public const string DefaultPath = "bonus_cards.xml";
        public static List<BonusCard> Load(string path = DefaultPath)
        {
            if (!File.Exists(path)) return new List<BonusCard>();

            var doc = XDocument.Load(path);
            if (doc.Root == null) return new List<BonusCard>();

            return doc.Root.Elements("Card").Select(ParseCard).Where(c => c != null).Cast<BonusCard>().ToList();
        }

        private static BonusCard? ParseCard(XElement el)
        {
            var number = (string?)el.Attribute("number");
            var owner = (string?)el.Attribute("owner");
            if (string.IsNullOrEmpty(number) || string.IsNullOrEmpty(owner)) return null;

            var balance = (decimal?)el.Attribute("balance") ?? 0m;
            var totalSpent = (decimal?)el.Attribute("totalSpent") ?? 0m;
            var regDate = (DateTime?)el.Attribute("registrationDate") ?? DateTime.Now;

            var transactions = el.Elements("Transaction")
                .Select(t => new Transaction
                {
                    Date = (DateTime?)t.Attribute("date") ?? DateTime.Now,
                    Type = (string?)t.Attribute("type") ?? "",
                    Amount = (decimal?)t.Attribute("amount") ?? 0m,
                    BalanceAfter = (decimal?)t.Attribute("balanceAfter") ?? 0m
                });

            return new BonusCard(number, owner, regDate, balance, totalSpent, transactions);
        }

        public static void Save(IEnumerable<BonusCard> cards, string path = DefaultPath)
        {
            var doc = new XDocument(
                new XElement("Cards",
                    from c in cards
                    orderby c.CardNumber
                    select new XElement("Card",
                        new XAttribute("number", c.CardNumber),
                        new XAttribute("owner", c.OwnerName),
                        new XAttribute("balance", c.Balance.ToString("F2")),
                        new XAttribute("totalSpent", c.TotalSpent.ToString("F2")),
                        new XAttribute("registrationDate", c.RegistrationDate.ToString("o")),
                        from t in c.Transactions
                        orderby t.Date
                        select new XElement("Transaction",
                            new XAttribute("date", t.Date.ToString("o")),
                            new XAttribute("type", t.Type),
                            new XAttribute("amount", t.Amount.ToString("F2")),
                            new XAttribute("balanceAfter", t.BalanceAfter.ToString("F2"))
                        )
                    )
                )
            );
            doc.Save(path);
        }
    }
}