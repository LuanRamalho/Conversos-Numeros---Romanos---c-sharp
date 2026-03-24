using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ConversorRomano
{
    public partial class Form1 : Form
    {
        private TextBox entry;
        private Label resultLabel;

        public Form1()
        {
            InitializeComponentsCustom();
        }

        private void InitializeComponentsCustom()
        {
            // Configuração da Janela Principal
            this.Text = "Conversor Romanos - Números";
            this.Size = new Size(550, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(255, 213, 92); // #ffd55c

            // Container Central (Panel)
            Panel container = new Panel();
            container.Size = new Size(500, 320);
            container.Location = new Point((this.ClientSize.Width - container.Width) / 2, (this.ClientSize.Height - container.Height) / 2);
            container.BackColor = Color.White;
            this.Controls.Add(container);

            // Título
            Label titleLabel = new Label();
            titleLabel.Text = "Conversor Universal\nNúmeros <-> Romanos";
            titleLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Size = new Size(480, 70);
            titleLabel.Location = new Point(10, 20);
            container.Controls.Add(titleLabel);

            // Instrução
            Label inputLabel = new Label();
            inputLabel.Text = "Insira um número (1-3999) ou algarismo romano:";
            inputLabel.Font = new Font("Segoe UI", 11);
            inputLabel.Size = new Size(480, 30);
            inputLabel.TextAlign = ContentAlignment.MiddleCenter;
            inputLabel.Location = new Point(10, 100);
            container.Controls.Add(inputLabel);

            // Campo de Entrada
            entry = new TextBox();
            entry.Font = new Font("Segoe UI", 14);
            entry.Size = new Size(300, 40);
            entry.Location = new Point(100, 140);
            entry.TextAlign = HorizontalAlignment.Center;
            container.Controls.Add(entry);

            // Botão Converter
            Button convertButton = new Button();
            convertButton.Text = "Converter";
            convertButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            convertButton.BackColor = Color.FromArgb(0, 123, 255); // #007bff
            convertButton.ForeColor = Color.White;
            convertButton.FlatStyle = FlatStyle.Flat;
            convertButton.Size = new Size(200, 45);
            convertButton.Location = new Point(150, 200);
            convertButton.Click += ConvertInput_Click;
            container.Controls.Add(convertButton);

            // Label de Resultado
            resultLabel = new Label();
            resultLabel.Text = "";
            resultLabel.Font = new Font("Segoe UI", 12, FontStyle.Italic);
            resultLabel.TextAlign = ContentAlignment.MiddleCenter;
            resultLabel.Size = new Size(480, 40);
            resultLabel.Location = new Point(10, 260);
            container.Controls.Add(resultLabel);
        }

        private void ConvertInput_Click(object sender, EventArgs e)
        {
            string inputValue = entry.Text.Trim().ToUpper();

            if (string.IsNullOrEmpty(inputValue))
            {
                MessageBox.Show("Por favor, entre com um valor.", "Entrada Inválida");
                return;
            }

            if (int.TryParse(inputValue, out int num))
            {
                if (num < 1 || num > 3999)
                {
                    MessageBox.Show("Por favor, entre com um número entre 1 e 3999.", "Entrada Inválida");
                }
                else
                {
                    string roman = NumberToRoman(num);
                    resultLabel.Text = $"Número {num} em romanos é: {roman}";
                }
            }
            else if (inputValue.All(c => "MDCLXVI".Contains(c)))
            {
                try
                {
                    int number = RomanToNumber(inputValue);
                    resultLabel.Text = $"Número romano {inputValue} igual a: {number}";
                }
                catch
                {
                    resultLabel.Text = "Número Romano Inválido.";
                }
            }
            else
            {
                MessageBox.Show("Por favor, entre com um número válido ou romano.", "Entrada Inválida");
            }
        }

        private string NumberToRoman(int num)
        {
            var romanNumerals = new (int Value, string Symbol)[]
            {
                (1000, "M"), (900, "CM"), (500, "D"), (400, "CD"),
                (100, "C"), (90, "XC"), (50, "L"), (40, "XL"),
                (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I")
            };

            string result = "";
            foreach (var item in romanNumerals)
            {
                while (num >= item.Value)
                {
                    result += item.Symbol;
                    num -= item.Value;
                }
            }
            return result;
        }

        private int RomanToNumber(string roman)
        {
            var romanToNum = new Dictionary<string, int>
            {
                {"M", 1000}, {"CM", 900}, {"D", 500}, {"CD", 400},
                {"C", 100}, {"XC", 90}, {"L", 50}, {"XL", 40},
                {"X", 10}, {"IX", 9}, {"V", 5}, {"IV", 4}, {"I", 1}
            };

            int i = 0, num = 0;
            while (i < roman.Length)
            {
                if (i + 1 < roman.Length && romanToNum.ContainsKey(roman.Substring(i, 2)))
                {
                    num += romanToNum[roman.Substring(i, 2)];
                    i += 2;
                }
                else
                {
                    num += romanToNum[roman[i].ToString()];
                    i += 1;
                }
            }
            return num;
        }
    }
}