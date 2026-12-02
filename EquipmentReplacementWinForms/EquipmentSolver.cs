using System;
using System.Collections.Generic;

namespace EquipmentReplacementWinForms
{
    /// <summary>
    /// Входные данные задачи о замене оборудования.
    /// </summary>
    public class EquipmentInput
    {
        public int Years { get; set; }
        public double NewEquipmentCost { get; set; }
        public double[] MaintenanceCosts { get; set; }
    }

    /// <summary>
    /// Решение по эксплуатации или замене на конкретный год.
    /// </summary>
    public class YearDecision
    {
        public int Year { get; set; }
        public string Action { get; set; }
        public int EquipmentAge { get; set; }
        public double YearCost { get; set; }
    }

    /// <summary>
    /// Результат расчёта методом динамического программирования.
    /// </summary>
    public class OptimizationResult
    {
        public double MinTotalCost { get; set; }
        public double[] DpTable { get; set; }
        public List<YearDecision> Plan { get; set; }
    }

    /// <summary>
    /// Расчётный модуль (прямой ход ДП и обратное восстановление оптимального плана).
    /// </summary>
    public class EquipmentSolver
    {
        public OptimizationResult Solve(EquipmentInput input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));
            if (input.Years < 1)
                throw new ArgumentException("Срок планирования должен быть не меньше 1 года.");
            if (input.MaintenanceCosts == null || input.MaintenanceCosts.Length < input.Years)
                throw new ArgumentException("Недостаточно данных о затратах на эксплуатацию.");

            int n = input.Years;
            double p = input.NewEquipmentCost;
            double[] c = input.MaintenanceCosts;

            double[] f = new double[n + 1];
            int[] prev = new int[n + 1];
            f[0] = 0;

            // Прямой ход ДП: заполнение таблицы оптимальных затрат F(t)
            for (int j = 1; j <= n; j++)
            {
                f[j] = double.MaxValue;
                for (int i = 0; i < j; i++)
                {
                    double maintenanceSum = 0;
                    for (int k = 0; k < j - i; k++)
                        maintenanceSum += c[k];

                    double purchaseCost = (i == 0) ? 0 : p;
                    double totalCost = f[i] + purchaseCost + maintenanceSum;

                    if (totalCost < f[j])
                    {
                        f[j] = totalCost;
                        prev[j] = i;
                    }
                }
            }

            // Обратный проход: восстановление годов замены
            var replaceYears = new HashSet<int>();
            int curr = n;
            while (curr > 0)
            {
                int start = prev[curr];
                if (start > 0)
                    replaceYears.Add(start + 1);
                curr = start;
            }

            // Формирование таблицы оптимального плана по годам
            var plan = new List<YearDecision>();
            int age = 0;
            for (int year = 1; year <= n; year++)
            {
                bool isReplaced = replaceYears.Contains(year);
                string action;
                double cost;

                if (year == 1)
                {
                    action = "Эксплуатация (новое)";
                    age = 0;
                    cost = c[age];
                }
                else if (isReplaced)
                {
                    action = "ЗАМЕНИТЬ";
                    age = 0;
                    cost = p + c[age];
                }
                else
                {
                    action = "Сохранить";
                    age++;
                    cost = c[age];
                }

                plan.Add(new YearDecision
                {
                    Year = year,
                    Action = action,
                    EquipmentAge = age,
                    YearCost = cost
                });
            }

            return new OptimizationResult
            {
                MinTotalCost = f[n],
                DpTable = f,
                Plan = plan
            };
        }
    }
}
