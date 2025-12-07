using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace FurnitureFactory
{
    public partial class Form3 : Form
    {
        DataBase dataBase = new DataBase();
        private decimal orderAmount;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBoxAmount;
        private Button button1;
        private Button button2;
        private CheckBox checkBox1;

        public Form3(decimal amount)
        {
            orderAmount = amount;
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            this.Load += Form3_Load;
        }

        private void InitializeComponent()
        {
            this.Size = new Size(450, 500);
            this.Text = "Мебельная фабрика - Оплата заказа";
            this.BackColor = Color.FromArgb(250, 245, 235);
            this.Font = new Font("Segoe UI", 9);

            Label lblTitle = new Label();
            lblTitle.Text = "Подтверждение оплаты";
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(350, 30);
            lblTitle.ForeColor = Color.FromArgb(139, 90, 43);
            this.Controls.Add(lblTitle);

            Label lblCard = new Label();
            lblCard.Text = "Номер карты:";
            lblCard.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblCard.Location = new Point(20, 70);
            lblCard.Size = new Size(150, 20);
            this.Controls.Add(lblCard);

            textBox1 = new TextBox();
            textBox1.Location = new Point(20, 95);
            textBox1.Size = new Size(390, 25);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(textBox1);

            Label lblExpiry = new Label();
            lblExpiry.Text = "Срок действия:";
            lblExpiry.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblExpiry.Location = new Point(20, 130);
            lblExpiry.Size = new Size(150, 20);
            this.Controls.Add(lblExpiry);

            textBox2 = new TextBox();
            textBox2.Location = new Point(20, 155);
            textBox2.Size = new Size(150, 25);
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(textBox2);

            Label lblCVC = new Label();
            lblCVC.Text = "CVC:";
            lblCVC.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblCVC.Location = new Point(200, 130);
            lblCVC.Size = new Size(100, 20);
            this.Controls.Add(lblCVC);

            textBox3 = new TextBox();
            textBox3.Location = new Point(200, 155);
            textBox3.Size = new Size(100, 25);
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(textBox3);

            Label lblAmount = new Label();
            lblAmount.Text = "Сумма оплаты:";
            lblAmount.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblAmount.Location = new Point(20, 190);
            lblAmount.Size = new Size(150, 20);
            this.Controls.Add(lblAmount);

            textBoxAmount = new TextBox();
            textBoxAmount.Location = new Point(20, 215);
            textBoxAmount.Size = new Size(150, 25);
            textBoxAmount.BorderStyle = BorderStyle.FixedSingle;
            textBoxAmount.Text = orderAmount.ToString("0.00") + " руб.";
            textBoxAmount.ReadOnly = true;
            this.Controls.Add(textBoxAmount);

            button1 = new Button();
            button1.Text = "Оплатить";
            button1.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            button1.Location = new Point(20, 250);
            button1.Size = new Size(390, 40);
            button1.BackColor = Color.FromArgb(160, 120, 80);
            button1.ForeColor = Color.White;
            button1.Click += new EventHandler(this.button1_Click);
            this.Controls.Add(button1);

            Label lblSeparator = new Label();
            lblSeparator.Text = "-------------------------------";
            lblSeparator.Location = new Point(20, 300);
            lblSeparator.Size = new Size(390, 20);
            lblSeparator.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblSeparator);

            Label lblCode = new Label();
            lblCode.Text = "Код подтверждения:";
            lblCode.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblCode.Location = new Point(20, 330);
            lblCode.Size = new Size(200, 20);
            this.Controls.Add(lblCode);

            textBox4 = new TextBox();
            textBox4.Location = new Point(20, 355);
            textBox4.Size = new Size(390, 25);
            textBox4.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(textBox4);

            checkBox1 = new CheckBox();
            checkBox1.Text = "Запомнить карту";
            checkBox1.Location = new Point(20, 390);
            checkBox1.Size = new Size(180, 20);
            this.Controls.Add(checkBox1);

            button2 = new Button();
            button2.Text = "Назад";
            button2.Location = new Point(20, 420);
            button2.Size = new Size(100, 35);
            button2.BackColor = Color.Gray;
            button2.ForeColor = Color.White;
            button2.Click += new EventHandler(this.button2_Click);
            this.Controls.Add(button2);
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            textBox1.MaxLength = 19;
            textBox2.MaxLength = 5;
            textBox3.MaxLength = 3;
            textBox4.MaxLength = 6;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var cardNumber = textBox1.Text;
            var expiryDate = textBox2.Text;
            var cvc = textBox3.Text;
            var confirmCode = textBox4.Text;

            if (string.IsNullOrEmpty(cardNumber) || string.IsNullOrEmpty(expiryDate) ||
                string.IsNullOrEmpty(cvc) || string.IsNullOrEmpty(confirmCode))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string queryString = "INSERT INTO payments (amount, card_number, expiry_date, cvc) VALUES (@amount, @card_number, @expiry_date, @cvc)";

            SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());

            command.Parameters.AddWithValue("@amount", orderAmount);
            command.Parameters.AddWithValue("@card_number", cardNumber);
            command.Parameters.AddWithValue("@expiry_date", expiryDate);
            command.Parameters.AddWithValue("@cvc", cvc);

            dataBase.openConnection();

            try
            {
                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show($"Оплата на сумму {orderAmount} руб. прошла успешно! Спасибо за заказ в нашей мебельной фабрике!", "Успех!",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при оплате!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}", "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dataBase.closeConnection();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}