using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace FurnitureFactory
{
    public partial class Form2 : Form
    {
        DataBase dataBase = new DataBase();
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private ComboBox comboBox1;
        private DateTimePicker dateTimePicker1;
        private Button button1;
        private Button button2;

        public Form2()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            this.Load += Form2_Load;
        }

        private void InitializeComponent()
        {
            this.Size = new Size(500, 500);
            this.Text = "Мебельная фабрика - Оформление заказа";
            this.BackColor = Color.FromArgb(250, 245, 235);
            this.Font = new Font("Segoe UI", 9);

            Label lblTitle = new Label();
            lblTitle.Text = "Оформление заказа мебели";
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(400, 30);
            lblTitle.ForeColor = Color.FromArgb(139, 90, 43);
            this.Controls.Add(lblTitle);

            Label lblName = new Label();
            lblName.Text = "Введите ФИО:";
            lblName.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblName.Location = new Point(20, 70);
            lblName.Size = new Size(200, 20);
            this.Controls.Add(lblName);

            textBox1 = new TextBox();
            textBox1.Location = new Point(20, 95);
            textBox1.Size = new Size(440, 25);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(textBox1);

            Label lblPhone = new Label();
            lblPhone.Text = "Введите номер телефона:";
            lblPhone.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblPhone.Location = new Point(20, 130);
            lblPhone.Size = new Size(250, 20);
            this.Controls.Add(lblPhone);

            textBox2 = new TextBox();
            textBox2.Location = new Point(20, 155);
            textBox2.Size = new Size(440, 25);
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(textBox2);

            Label lblAddress = new Label();
            lblAddress.Text = "Адрес доставки:";
            lblAddress.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblAddress.Location = new Point(20, 190);
            lblAddress.Size = new Size(250, 20);
            this.Controls.Add(lblAddress);

            textBox3 = new TextBox();
            textBox3.Location = new Point(20, 215);
            textBox3.Size = new Size(440, 25);
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(textBox3);

            Label lblFurniture = new Label();
            lblFurniture.Text = "Выберите мебель:";
            lblFurniture.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblFurniture.Location = new Point(20, 250);
            lblFurniture.Size = new Size(250, 20);
            this.Controls.Add(lblFurniture);

            comboBox1 = new ComboBox();
            comboBox1.Location = new Point(20, 275);
            comboBox1.Size = new Size(440, 25);
            comboBox1.Items.AddRange(new string[] {
                "Диван угловой 'Престиж' - 45 000 руб.",
                "Кровать двуспальная 'Комфорт' - 32 000 руб.",
                "Шкаф-купе 3-створчатый - 55 000 руб.",
                "Обеденный стол 'Дубовый' - 25 000 руб.",
                "Гарнитур кухонный (6 модулей) - 120 000 руб.",
                "Комод 4-ящичный 'Элегант' - 18 000 руб."
            });
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(comboBox1);

            Label lblDate = new Label();
            lblDate.Text = "Желаемая дата доставки:";
            lblDate.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblDate.Location = new Point(20, 310);
            lblDate.Size = new Size(250, 20);
            this.Controls.Add(lblDate);

            dateTimePicker1 = new DateTimePicker();
            dateTimePicker1.Location = new Point(20, 335);
            dateTimePicker1.Size = new Size(200, 25);
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            this.Controls.Add(dateTimePicker1);

            button1 = new Button();
            button1.Text = "Оформить заказ";
            button1.Location = new Point(20, 380);
            button1.Size = new Size(150, 40);
            button1.BackColor = Color.FromArgb(160, 120, 80);
            button1.ForeColor = Color.White;
            button1.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            button1.Click += new EventHandler(this.button1_Click);
            this.Controls.Add(button1);

            button2 = new Button();
            button2.Text = "Назад";
            button2.Location = new Point(180, 380);
            button2.Size = new Size(100, 40);
            button2.BackColor = Color.Gray;
            button2.ForeColor = Color.White;
            button2.Click += new EventHandler(this.button2_Click);
            this.Controls.Add(button2);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            textBox1.MaxLength = 50;
            textBox2.MaxLength = 20;
            textBox3.MaxLength = 200;
            dateTimePicker1.MinDate = DateTime.Today.AddDays(1);
            dateTimePicker1.Value = DateTime.Today.AddDays(7);
            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var userName = textBox1.Text;
            var phone = textBox2.Text;
            var address = textBox3.Text;
            var furniture = comboBox1.SelectedItem?.ToString();
            var deliveryDate = dateTimePicker1.Value.ToShortDateString();

            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(phone) ||
                string.IsNullOrEmpty(address) || comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal totalAmount = GetFurnitureAmount(furniture);

            string queryString = $"INSERT INTO orders (customer_name, phone, address, furniture, delivery_date, amount) VALUES (@customer_name, @phone, @address, @furniture, @delivery_date, @amount)";

            SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());

            command.Parameters.AddWithValue("@customer_name", userName);
            command.Parameters.AddWithValue("@phone", phone);
            command.Parameters.AddWithValue("@address", address);
            command.Parameters.AddWithValue("@furniture", furniture);
            command.Parameters.AddWithValue("@delivery_date", deliveryDate);
            command.Parameters.AddWithValue("@amount", totalAmount);

            dataBase.openConnection();

            try
            {
                if (command.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show($"Заказ оформлен успешно!\nМебель: {furniture}\nСумма: {totalAmount} руб.", "Успех!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Form3 paymentForm = new Form3(totalAmount);
                    this.Hide();
                    paymentForm.Show();
                    paymentForm.FormClosed += (s, args) => this.Show();
                }
                else
                {
                    MessageBox.Show("Ошибка при оформлении заказа!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private decimal GetFurnitureAmount(string furniture)
        {
            if (furniture.Contains("Диван")) return 45000.00m;
            if (furniture.Contains("Кровать")) return 32000.00m;
            if (furniture.Contains("Шкаф-купе")) return 55000.00m;
            if (furniture.Contains("Стол")) return 25000.00m;
            if (furniture.Contains("Гарнитур")) return 120000.00m;
            if (furniture.Contains("Комод")) return 18000.00m;
            return 0.00m;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}