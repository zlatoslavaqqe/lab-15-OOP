using System;
using System.Windows.Forms;

namespace TimeApp
{
    public partial class Form1 : Form
    {
        Time? time;
        Time? copy;

        public Form1()
        {
            InitializeComponent();
        }

        // 🔹 Створення часу
        private void buttonSet_Click(object sender, EventArgs e)
        {
            try
            {
                int h = Convert.ToInt32(textBoxH.Text);
                int m = Convert.ToInt32(textBoxM.Text);
                int s = Convert.ToInt32(textBoxS.Text);

                time = new Time(h, m, s);
                label1.Text = "Час створено!";
            }
            catch
            {
                label1.Text = "Помилка вводу!";
            }
        }

        // 🔹 Вивід
        private void buttonShow_Click(object sender, EventArgs e)
        {
            if (time != null)
                label1.Text = "Час: " + time.GetTime();
            else
                label1.Text = "Немає даних!";
        }

        // 🔹 Копія
        private void buttonCopy_Click(object sender, EventArgs e)
        {
            if (time != null)
            {
                copy = new Time(time);
                label1.Text = "Копія: " + copy.GetTime();
            }
            else
                label1.Text = "Спочатку введи час!";
        }
    }
}