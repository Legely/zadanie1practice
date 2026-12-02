using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace EquipmentReplacementWinForms
{
    public class Form1 : Form
    {
        private NumericUpDown numYears;
        private TextBox txtNewCost;
        private DataGridView dgvCosts;
        private DataGridView dgvResult;
        private DataGridView dgvDpTable;
        private Label lblTotalCost;
        private Button btnCalculate;
        private Button btnFillSample;

        private readonly EquipmentSolver _solver = new EquipmentSolver();

        public Form1()
        {
            InitUI();
            UpdateCostsGrid((int)numYears.Value);
        }

        private void InitUI()
        {
            Text = "Задача о замене оборудования (ДП)";
            Size = new Size(920, 600);
            MinimumSize = new Size(920, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5f);

            // --- Левая панель: Ввод данных ---
            var grpInput = new GroupBox
            {
                Text = "Исходные данные",
                Location = new Point(12, 12),
                Size = new Size(310, 535)
            };

            var lblN = new Label
            {
                Text = "Срок планирования N (лет):",
                Location = new Point(15, 30),
                AutoSize = true
            };

            numYears = new NumericUpDown
            {
                Location = new Point(210, 27),
                Width = 80,
                Minimum = 1,
                Maximum = 100,
                Value = 4
            };
            numYears.ValueChanged += (s, e) => UpdateCostsGrid((int)numYears.Value);

            var lblP = new Label
            {
                Text = "Стоимость нового (P):",
                Location = new Point(15, 65),
                AutoSize = true
            };

            txtNewCost = new TextBox
            {
                Location = new Point(210, 62),
                Width = 80,
                Text = "100"
            };

            var lblGrid = new Label
            {
                Text = "Затраты на эксплуатацию по возрасту:",
                Location = new Point(15, 100),
                AutoSize = true
            };

            dgvCosts = new DataGridView
            {
                Location = new Point(15, 125),
                Size = new Size(275, 305),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvCosts.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Возраст (лет)",
                ReadOnly = true
            });
            dgvCosts.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Затраты c[k]"
            });

            btnFillSample = new Button
            {
                Text = "Тестовый пример",
                Location = new Point(15, 442),
                Size = new Size(275, 35)
            };
            btnFillSample.Click += BtnFillSample_Click;

            btnCalculate = new Button
            {
                Text = "Рассчитать оптимальный план",
                Location = new Point(15, 485),
                Size = new Size(275, 38),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCalculate.Click += BtnCalculate_Click;

            grpInput.Controls.AddRange(new Control[]
            {
                lblN, numYears, lblP, txtNewCost, lblGrid, dgvCosts, btnFillSample, btnCalculate
            });

            // --- Правая панель: Результаты ---
            var grpOutput = new GroupBox
            {
                Text = "Результаты расчёта",
                Location = new Point(335, 12),
                Size = new Size(555, 535)
            };

            var lblPlan = new Label
            {
                Text = "Оптимальный план замен:",
                Location = new Point(15, 25),
                AutoSize = true
            };

            dgvResult = new DataGridView
            {
                Location = new Point(15, 50),
                Size = new Size(525, 260),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvResult.Columns.Add("Year", "Год");
            dgvResult.Columns.Add("Action", "Решение");
            dgvResult.Columns.Add("Age", "Возраст");
            dgvResult.Columns.Add("Cost", "Затраты за год");

            var lblDp = new Label
            {
                Text = "Таблица ДП F(t) — минимальные затраты за t лет:",
                Location = new Point(15, 322),
                AutoSize = true
            };

            dgvDpTable = new DataGridView
            {
                Location = new Point(15, 347),
                Size = new Size(525, 130),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvDpTable.Columns.Add("YearT", "Период t (лет)");
            dgvDpTable.Columns.Add("FuncF", "F(t)");

            lblTotalCost = new Label
            {
                Text = "Минимальные суммарные затраты: —",
                Location = new Point(15, 492),
                AutoSize = true,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };

            grpOutput.Controls.AddRange(new Control[]
            {
                lblPlan, dgvResult, lblDp, dgvDpTable, lblTotalCost
            });

            Controls.Add(grpInput);
            Controls.Add(grpOutput);
        }

        private void UpdateCostsGrid(int n)
        {
            int currentRows = dgvCosts.Rows.Count;
            if (n > currentRows)
            {
                for (int i = currentRows; i < n; i++)
                    dgvCosts.Rows.Add(i, "0");
            }
            else if (n < currentRows)
            {
                while (dgvCosts.Rows.Count > n)
                    dgvCosts.Rows.RemoveAt(dgvCosts.Rows.Count - 1);
            }
        }

        private void BtnFillSample_Click(object sender, EventArgs e)
        {
            numYears.Value = 4;
            txtNewCost.Text = "100";
            double[] sample = { 10, 40, 90, 200 };
            for (int i = 0; i < sample.Length; i++)
                dgvCosts.Rows[i].Cells[1].Value = sample[i].ToString(CultureInfo.InvariantCulture);
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            if (!TryParseNonNegative(txtNewCost.Text, out double p))
            {
                MessageBox.Show(
                    "Введите корректную стоимость нового оборудования P (>= 0).",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int n = (int)numYears.Value;
            double[] c = new double[n];

            for (int i = 0; i < n; i++)
            {
                string raw = dgvCosts.Rows[i].Cells[1].Value?.ToString();
                if (!TryParseNonNegative(raw, out double cost))
                {
                    MessageBox.Show(
                        $"Некорректное значение затрат для возраста {i}. Введите число >= 0.",
                        "Ошибка ввода",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
                c[i] = cost;
            }

            var input = new EquipmentInput
            {
                Years = n,
                NewEquipmentCost = p,
                MaintenanceCosts = c
            };

            var result = _solver.Solve(input);

            dgvResult.Rows.Clear();
            foreach (var step in result.Plan)
            {
                int rowIdx = dgvResult.Rows.Add(
                    step.Year,
                    step.Action,
                    step.EquipmentAge,
                    $"{step.YearCost:F2}");

                if (step.Action == "ЗАМЕНИТЬ")
                    dgvResult.Rows[rowIdx].DefaultCellStyle.BackColor = Color.MistyRose;
            }

            dgvDpTable.Rows.Clear();
            for (int t = 1; t <= n; t++)
                dgvDpTable.Rows.Add(t, $"{result.DpTable[t]:F2}");

            lblTotalCost.Text = $"Минимальные суммарные затраты за {n} лет: {result.MinTotalCost:F2}";
        }

        private bool TryParseNonNegative(string text, out double value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text))
                return false;

            text = text.Trim().Replace(',', '.');
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && value >= 0;
        }
    }
}
