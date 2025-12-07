using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace FurnitureFactory
{
    public partial class Form1 : Form
    {
        DataBase dataBase = new DataBase();
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button1;
        private Button btnRegister;
        private LinkLabel linkForgotPassword;

        public Form1()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            this.Load += Form1_Load;
        }

        private void InitializeComponent()
        {
            this.Size = new Size(400, 350);
            this.Text = "Мебельная фабрика - Вход";
            this.BackColor = Color.FromArgb(250, 245, 235);
            this.Font = new Font("Segoe UI", 9);

            Label lblTitle = new Label();
            lblTitle.Text = "Вход в систему";
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(350, 30);
            lblTitle.ForeColor = Color.FromArgb(139, 90, 43);
            this.Controls.Add(lblTitle);

            Label lblLogin = new Label();
            lblLogin.Text = "Введите логин:";
            lblLogin.Location = new Point(20, 70);
            lblLogin.Size = new Size(150, 20);
            this.Controls.Add(lblLogin);

            textBox1 = new TextBox();
            textBox1.Location = new Point(20, 95);
            textBox1.Size = new Size(340, 25);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(textBox1);

            Label lblPassword = new Label();
            lblPassword.Text = "Введите пароль:";
            lblPassword.Location = new Point(20, 140);
            lblPassword.Size = new Size(150, 20);
            this.Controls.Add(lblPassword);

            textBox2 = new TextBox();
            textBox2.Location = new Point(20, 165);
            textBox2.Size = new Size(340, 25);
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.UseSystemPasswordChar = true;
            this.Controls.Add(textBox2);

            linkForgotPassword = new LinkLabel();
            linkForgotPassword.Text = "Забыли пароль?";
            linkForgotPassword.Location = new Point(20, 200);
            linkForgotPassword.Size = new Size(150, 20);
            linkForgotPassword.LinkClicked += linkForgotPassword_LinkClicked;
            this.Controls.Add(linkForgotPassword);

            button1 = new Button();
            button1.Text = "Войти";
            button1.Location = new Point(20, 240);
            button1.Size = new Size(100, 35);
            button1.BackColor = Color.FromArgb(160, 120, 80);
            button1.ForeColor = Color.White;
            button1.Click += button1_Click;
            this.Controls.Add(button1);

            btnRegister = new Button();
            btnRegister.Text = "Создать аккаунт";
            btnRegister.Location = new Point(140, 240);
            btnRegister.Size = new Size(120, 35);
            btnRegister.BackColor = Color.Gray;
            btnRegister.ForeColor = Color.White;
            btnRegister.Click += btnRegister_Click;
            this.Controls.Add(btnRegister);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.MaxLength = 50;
            textBox2.MaxLength = 50;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var login = textBox1.Text;
            var password = textBox2.Text;

            string queryString = $"SELECT COUNT(*) FROM users WHERE login='{login}' AND password='{password}'";

            SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());

            dataBase.openConnection();

            int count = (int)command.ExecuteScalar();

            if (count == 1)
            {
                MessageBox.Show("Успешный вход!", "Успех!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form2 orderForm = new Form2();
                this.Hide();
                orderForm.Show();
                orderForm.FormClosed += (s, args) => this.Show();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            dataBase.closeConnection();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var login = textBox1.Text;
            var password = textBox2.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string queryString = $"INSERT INTO users (login, password) VALUES ('{login}', '{password}')";

            SqlCommand command = new SqlCommand(queryString, dataBase.getConnection());

            dataBase.openConnection();

            if (command.ExecuteNonQuery() == 1)
            {
                MessageBox.Show("Аккаунт создан успешно!", "Успех!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Ошибка при создании аккаунта!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            dataBase.closeConnection();
        }

        private void linkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Обратитесь в поддержку: support@мебельная-фабрика.рф", "Восстановление пароля",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}