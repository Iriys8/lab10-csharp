using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace lab10
{
    internal class Program
    {
        private static List<BonusCard> _cards = new();

        private static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            _cards = CardStorage.Load();

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Бонусная программа магазина ===");
                Console.WriteLine("1. Регистрация новой карты");
                Console.WriteLine("2. Совершение покупки (начисление бонусов)");
                Console.WriteLine("3. Списание бонусов");
                Console.WriteLine("4. Просмотр баланса");
                Console.WriteLine("5. Отчёт по карте");
                Console.WriteLine("6. Список всех карт");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");

                try
                {
                    switch (Console.ReadLine())
                    {
                        case "1": RegisterCard(); break;
                        case "2": MakePurchase(); break;
                        case "3": RedeemBonuses(); break;
                        case "4": ShowBalance(); break;
                        case "5": ShowReport(); break;
                        case "6": ShowAllCards(); break;
                        case "0": SaveAndExit(); return;
                        default: Console.WriteLine("Неверный выбор"); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        private static void RegisterCard()
        {
            Console.Write("ФИО владельца: ");
            var name = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Имя не может быть пустым.");
                return;
            }

            string number;
            do { number = BonusCard.GenerateCardNumber(); }
            while (_cards.Any(c => c.CardNumber == number));

            var card = new BonusCard(number, name);
            _cards.Add(card);
            CardStorage.Save(_cards);

            Console.WriteLine($"Карта зарегистрирована: {card.GetInfo()}");
        }

        private static BonusCard? FindCard()
        {
            Console.Write("Номер карты (например BC123456): ");
            var number = Console.ReadLine()?.Trim() ?? "";

            if (!BonusCard.ValidateCardNumber(number))
            {
                Console.WriteLine("Неверный формат номера карты.");
                return null;
            }

            var card = _cards.FirstOrDefault(c => c.CardNumber == number);
            if (card == null) Console.WriteLine("Карта не найдена.");
            return card;
        }

        private static void MakePurchase()
        {
            var card = FindCard();
            if (card == null) return;

            Console.Write("Сумма покупки: ");
            if (!decimal.TryParse(Console.ReadLine(), out var amount) || amount <= 0)
            {
                Console.WriteLine("Неверная сумма.");
                return;
            }

            BonusCalculator calculator = a => Math.Round(a * BonusCard.BonusPercent / 100m, 2);
            var bonus = calculator(amount);

            card.Accrue(amount, calculator);
            CardStorage.Save(_cards);

            Console.WriteLine($"Начислено: {bonus:F2} бонусов. Баланс: {card.Balance:F2}");
        }

        private static void RedeemBonuses()
        {
            var card = FindCard();
            if (card == null) return;

            Console.WriteLine($"Доступно: {card.Balance:F2} бонусов.");
            Console.Write("Сколько списать: ");
            if (!decimal.TryParse(Console.ReadLine(), out var amount) || amount <= 0)
            {
                Console.WriteLine("Неверная сумма.");
                return;
            }

            if (!card.CanRedeem(amount))
            {
                Console.WriteLine("Недостаточно бонусов.");
                return;
            }

            card.Redeem(amount);
            CardStorage.Save(_cards);
            Console.WriteLine($"Списано {amount:F2}. Баланс: {card.Balance:F2}");
        }

        private static void ShowBalance()
        {
            var card = FindCard();
            if (card == null) return;
            Console.WriteLine($"Баланс карты {card.CardNumber}: {card.Balance:F2} бонусов.");
        }

        private static void ShowReport()
        {
            var card = FindCard();
            if (card == null) return;

            var report = card.GenerateReport();
            Console.WriteLine(report);

            var path = $"report_{card.CardNumber}.txt";
            File.WriteAllText(path, report);
            Console.WriteLine($"Отчёт сохранён в {path}");
        }

        private static void ShowAllCards()
        {
            if (_cards.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return;
            }
            foreach (var c in _cards.OrderBy(c => c.CardNumber))
                Console.WriteLine(c.ToDisplayString());
        }

        private static void SaveAndExit()
        {
            CardStorage.Save(_cards);
            Console.WriteLine("Данные сохранены. До свидания!");
        }
    }
}