using System;
using System.Windows.Forms;

namespace lab17
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        // Додавання грошкй
        private void btnMoneyAdd_Click(object sender, EventArgs e)
        {
            // Перевірка пустих полів
            if (string.IsNullOrWhiteSpace(txtH1.Text) ||
                string.IsNullOrWhiteSpace(txtK1.Text) ||
                string.IsNullOrWhiteSpace(txtH2.Text) ||
                string.IsNullOrWhiteSpace(txtK2.Text))
            {
                MessageBox.Show("Заповніть усі поля для грошових значень!");
                return;
            }

            long h1, h2;
            byte k1, k2;

            // Перевірка гривень
            if (!long.TryParse(txtH1.Text, out h1) ||
                !long.TryParse(txtH2.Text, out h2))
            {
                MessageBox.Show("Гривні повинні бути числом!");
                return;
            }

            // Перевірка копійок
            if (!byte.TryParse(txtK1.Text, out k1) ||
                !byte.TryParse(txtK2.Text, out k2))
            {
                MessageBox.Show("Копійки повинні бути числом!");
                return;
            }

            // Перевірка діапазону копійок
            if (k1 > 99 || k2 > 99)
            {
                MessageBox.Show("Копійки повинні бути в межах 0–99!");
                return;
            }

            Money m1 = new Money(h1, k1);
            Money m2 = new Money(h2, k2);

            Pair result = m1.Add(m2);

            txtResult.Text = result.Display();
        }

        // Додавання дробів
        private void btnFractionAdd_Click(object sender, EventArgs e)
        {
            // Перевірка пустих полів
            if (string.IsNullOrWhiteSpace(txtW1.Text) ||
                string.IsNullOrWhiteSpace(txtN1.Text) ||
                string.IsNullOrWhiteSpace(txtD1.Text) ||
                string.IsNullOrWhiteSpace(txtW2.Text) ||
                string.IsNullOrWhiteSpace(txtN2.Text) ||
                string.IsNullOrWhiteSpace(txtD2.Text))
            {
                MessageBox.Show("Заповніть усі поля для дробів!");
                return;
            }

            int w1, n1, d1;
            int w2, n2, d2;

            // Перевірка числових значень
            if (!int.TryParse(txtW1.Text, out w1) ||
                !int.TryParse(txtN1.Text, out n1) ||
                !int.TryParse(txtD1.Text, out d1) ||
                !int.TryParse(txtW2.Text, out w2) ||
                !int.TryParse(txtN2.Text, out n2) ||
                !int.TryParse(txtD2.Text, out d2))
            {
                MessageBox.Show("Усі значення дробів повинні бути числами!");
                return;
            }

            // Перевірка знаменника
            if (d1 == 0 || d2 == 0)
            {
                MessageBox.Show("Знаменник не може дорівнювати 0!");
                return;
            }

            Fraction f1 = new Fraction(w1, n1, d1);
            Fraction f2 = new Fraction(w2, n2, d2);

            Pair result = f1.Add(f2);

            txtResult.Text = result.Display();
        }
    }
}