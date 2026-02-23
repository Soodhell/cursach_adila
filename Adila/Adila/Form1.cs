using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Adila
{
    public partial class Form1 : Form
    {

        int i = 0;
        int countError = 0;
        int time = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {

            if(i == 0)
            {
                this.timer.Start();
            }

            if (i >= (this.textLabel.Text.Length - 1))
            {
                MessageBox.Show($"Уровень закончился!\n" +
                    $"\n" +
                    $"Кол-во ошибок: {countError}\n" +
                    $"\n" +
                    $"Кол-во секунд: {time}", "Конец", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Information);
                return;
            }

            if (this.textLabel.Text[i].ToString().Equals(e.KeyData.ToString()))
            {
                i++;
                answerLabel.Text += e.KeyData.ToString();
                this.answerPanel.BackColor = Color.PaleGreen;
            }
            else if (this.textLabel.Text[i].ToString().Equals(" ") && e.KeyData.ToString().Equals("Space"))
            {
                i++;
                answerLabel.Text += " ";
                this.answerPanel.BackColor = Color.PaleGreen;
            } else
            {
                this.answerPanel.BackColor = Color.Pink;
                countError++;
            }

            if (i >= (this.textLabel.Text.Length - 1))
            {
                this.timer.Stop();
                MessageBox.Show($"Уровень закончился!\n" +
                    $"\n" +
                    $"Кол-во ошибок: {countError}\n" +
                    $"\n" +
                    $"Кол-во секунд: {time}", "Конец",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

        }

        private void timer_Tick(object sender, EventArgs e)
        {
            time += 1;
            timeLabel.Text = "Время: " + time + " сек";
        }
    }
}
