using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace CurrencyFormatterParser
{
    class Money
    {
        public decimal Value { get; private set; }
        public string CurrencyCode { get; private set; }

        public Money(string input)
        {
            Parse(input);
        }

        private void Parse(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("Empty input.");

            string trimmed = input.Trim();

            // Default currency if not specified
            CurrencyCode = "USD";

            // Detect explicit currency codes or symbols
            if (trimmed.StartsWith("$"))
            {
                CurrencyCode = "USD";
                trimmed = trimmed.Substring(1);
            }
            else if (trimmed.StartsWith("PHP", StringComparison.OrdinalIgnoreCase))
            {
                CurrencyCode = "PHP";
                trimmed = trimmed.Substring(3).Trim();
            }
            else if (trimmed.EndsWith("€"))
            {
                CurrencyCode = "EUR";
                trimmed = trimmed.Substring(0, trimmed.Length - 1).Trim();
            }

            // Normalize separators
            // If contains both "," and ".", decide which is decimal
            if (trimmed.Contains(",") && trimmed.Contains("."))
            {
                // Assume , is thousands and . is decimal
                trimmed = trimmed.Replace(",", "");
            }
            else if (trimmed.Contains(",") && !trimmed.Contains("."))
            {
                // Treat , as decimal separator
                trimmed = trimmed.Replace(",", ".");
            }

            // Remove any leftover spaces
            trimmed = trimmed.Replace(" ", "");

            // Try parsing
            if (!decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal parsed))
                throw new FormatException($"Ambiguous or invalid format: '{input}'");

            Value = parsed;
        }

        public override string ToString()
        {
            return $"{CurrencyCode} {Value:F2}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var inputs = new List<string>
            {
                "$1,299.50",
                "1299,50",
                "PHP 1299.5",
                "2000",
                "€ 1000,75"
            };

            List<Money> monies = new List<Money>();

            foreach (var input in inputs)
            {
                try
                {
                    var money = new Money(input);
                    monies.Add(money);
                    Console.WriteLine($"Parsed '{input}' → {money}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error parsing '{input}': {ex.Message}");
                }
            }

            Console.WriteLine("\nSorted by numeric value:");
            foreach (var m in monies.OrderBy(x => x.Value))
            {
                Console.WriteLine(m);
            }
        }
    }
}
