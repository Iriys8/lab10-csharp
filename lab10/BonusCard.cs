using System;
using System.Collections.Generic;
using System.Text;

namespace lab10
{
    public delegate decimal BonusCalculator(decimal purchaseAmount);

    public partial class BonusCard : BaseEntity
    {
        protected string _cardNumber = string.Empty;
        protected string _ownerName = string.Empty;
        protected decimal _balance;
        protected decimal _totalSpent;
        protected List<Transaction> _transactions = new();

        public string CardNumber
        {
            get => _cardNumber;
            internal set => _cardNumber = value;
        }

        public string OwnerName
        {
            get => _ownerName;
            set => _ownerName = value;
        }

        public decimal Balance
        {
            get => _balance;
            protected set => _balance = value;
        }

        public decimal TotalSpent
        {
            get => _totalSpent;
            protected set => _totalSpent = value;
        }

        public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();

        public const decimal DefaultBonusPercent = 5m;
        public const decimal MaxRedeemPercent = 100m;
        public const int CardNumberDigits = 6;

        private static int _totalCardsCreated;
        public static decimal BonusPercent { get; set; } = DefaultBonusPercent;
        public static int TotalCardsCreated => _totalCardsCreated;

        private readonly DateTime _registrationDate;
        public DateTime RegistrationDate => _registrationDate;

        public BonusCard() : base()
        {
            _registrationDate = DateTime.Now;
            _totalCardsCreated++;
        }

        public BonusCard(string cardNumber, string ownerName) : this()
        {
            _cardNumber = cardNumber;
            _ownerName = ownerName;
        }

        internal BonusCard(string number, string owner, DateTime regDate,
                           decimal balance, decimal totalSpent,
                           IEnumerable<Transaction> transactions) : base()
        {
            _cardNumber = number;
            _ownerName = owner;
            _registrationDate = regDate;
            _balance = balance;
            _totalSpent = totalSpent;
            _transactions = transactions.ToList();
        }

        public static string GenerateCardNumber()
            => "BC" + Random.Shared.Next(100_000, 999_999).ToString();

        public static bool ValidateCardNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number)) return false;
            if (number.Length != CardNumberDigits + 2) return false;
            if (!number.StartsWith("BC", StringComparison.Ordinal)) return false;
            return number[2..].All(char.IsDigit);
        }

        public void Accrue(decimal purchaseAmount, BonusCalculator calculator)
        {
            if (purchaseAmount <= 0)
                throw new ArgumentException("Сумма покупки должна быть положительной");

            decimal bonus = calculator(purchaseAmount);
            _balance += bonus;
            _totalSpent += purchaseAmount;

            _transactions.Add(new Transaction
            {
                Date = DateTime.Now,
                Type = "Начисление",
                Amount = bonus,
                BalanceAfter = _balance
            });
        }

        public void Accrue(decimal purchaseAmount)
            => Accrue(purchaseAmount, a => Math.Round(a * BonusPercent / 100m, 2));

        public bool Redeem(decimal amount)
        {
            if (amount <= 0 || amount > _balance) return false;

            _balance -= amount;
            _transactions.Add(new Transaction
            {
                Date = DateTime.Now,
                Type = "Списание",
                Amount = amount,
                BalanceAfter = _balance
            });
            return true;
        }

        public string GenerateReport()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Отчет по карте: {CardNumber}");
            sb.AppendLine($"Владелец: {OwnerName}");
            sb.AppendLine($"Дата регистрации: {RegistrationDate:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Текущий баланс: {Balance:F2} бонусов");
            sb.AppendLine($"Всего потрачено: {TotalSpent:F2}");
            sb.AppendLine(new string('-', 60));
            sb.AppendLine($"{"Дата",-18}{"Тип",-14}{"Сумма",12}{"Баланс",12}");
            sb.AppendLine(new string('-', 60));

            var ordered = _transactions.OrderBy(t => t.Date).ToList();
            if (ordered.Count == 0)
            {
                sb.AppendLine("Нет операций");
            }
            else
            {
                foreach (var t in ordered)
                    sb.AppendLine($"{t.Date:dd.MM.yyyy HH:mm}   {t.Type,-14}{t.Amount,10:F2}  {t.BalanceAfter,10:F2}");
            }
            return sb.ToString();
        }

        public override string GetInfo() => $"Карта {CardNumber} | {OwnerName} | Баланс: {Balance:F2}";

        public override bool IsValid() => base.IsValid() && ValidateCardNumber(CardNumber) && !string.IsNullOrWhiteSpace(OwnerName);
    }
}
