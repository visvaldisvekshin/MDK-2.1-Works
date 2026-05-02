using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Reg_Form
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            // Настройка формы
            this.Text = "Регистрация";
            this.Size = new Size(450, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            // Заголовок
            Label titleLabel = new Label();
            titleLabel.Text = "Регистрация";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.Location = new Point(50, 20);
            titleLabel.Size = new Size(350, 30);
            this.Controls.Add(titleLabel);

            // Поле Email
            Label emailLabel = new Label();
            emailLabel.Text = "Email:*";
            emailLabel.Location = new Point(50, 70);
            emailLabel.Size = new Size(150, 20);
            this.Controls.Add(emailLabel);

            TextBox emailTextBox = new TextBox();
            emailTextBox.Name = "txtEmail";
            emailTextBox.Location = new Point(50, 95);
            emailTextBox.Size = new Size(350, 25);
            emailTextBox.Font = new Font("Arial", 10);
            this.Controls.Add(emailTextBox);

            // Поле Пароль
            Label passwordLabel = new Label();
            passwordLabel.Text = "Пароль:*";
            passwordLabel.Location = new Point(50, 140);
            passwordLabel.Size = new Size(150, 20);
            this.Controls.Add(passwordLabel);

            TextBox passwordTextBox = new TextBox();
            passwordTextBox.Name = "txtPassword";
            passwordTextBox.Location = new Point(50, 165);
            passwordTextBox.Size = new Size(350, 25);
            passwordTextBox.Font = new Font("Arial", 10);
            passwordTextBox.PasswordChar = '*';
            this.Controls.Add(passwordTextBox);

            // Поле Подтверждение пароля
            Label confirmLabel = new Label();
            confirmLabel.Text = "Подтверждение пароля:*";
            confirmLabel.Location = new Point(50, 210);
            confirmLabel.Size = new Size(200, 20);
            this.Controls.Add(confirmLabel);

            TextBox confirmTextBox = new TextBox();
            confirmTextBox.Name = "txtConfirmPassword";
            confirmTextBox.Location = new Point(50, 235);
            confirmTextBox.Size = new Size(350, 25);
            confirmTextBox.Font = new Font("Arial", 10);
            confirmTextBox.PasswordChar = '*';
            this.Controls.Add(confirmTextBox);

            // Поле Имя (необязательное)
            Label firstNameLabel = new Label();
            firstNameLabel.Text = "Имя:";
            firstNameLabel.Location = new Point(50, 280);
            firstNameLabel.Size = new Size(150, 20);
            this.Controls.Add(firstNameLabel);

            TextBox firstNameTextBox = new TextBox();
            firstNameTextBox.Name = "txtFirstName";
            firstNameTextBox.Location = new Point(50, 305);
            firstNameTextBox.Size = new Size(170, 25);
            firstNameTextBox.Font = new Font("Arial", 10);
            this.Controls.Add(firstNameTextBox);

            // Поле Фамилия (необязательное)
            Label lastNameLabel = new Label();
            lastNameLabel.Text = "Фамилия:";
            lastNameLabel.Location = new Point(230, 280);
            lastNameLabel.Size = new Size(150, 20);
            this.Controls.Add(lastNameLabel);

            TextBox lastNameTextBox = new TextBox();
            lastNameTextBox.Name = "txtLastName";
            lastNameTextBox.Location = new Point(230, 305);
            lastNameTextBox.Size = new Size(170, 25);
            lastNameTextBox.Font = new Font("Arial", 10);
            this.Controls.Add(lastNameTextBox);

            // Чекбокс согласия
            CheckBox agreeCheckBox = new CheckBox();
            agreeCheckBox.Name = "chkAgree";
            agreeCheckBox.Text = "Я принимаю условия использования";
            agreeCheckBox.Location = new Point(50, 350);
            agreeCheckBox.Size = new Size(350, 25);
            agreeCheckBox.Font = new Font("Arial", 10);
            this.Controls.Add(agreeCheckBox);

            // Кнопка регистрации
            Button registerButton = new Button();
            registerButton.Name = "btnRegister";
            registerButton.Text = "Зарегистрироваться";
            registerButton.Location = new Point(50, 390);
            registerButton.Size = new Size(350, 40);
            registerButton.Font = new Font("Arial", 11, FontStyle.Bold);
            registerButton.BackColor = Color.DodgerBlue;
            registerButton.ForeColor = Color.White;
            registerButton.FlatStyle = FlatStyle.Flat;
            registerButton.Click += RegisterButton_Click;
            this.Controls.Add(registerButton);

            // Ссылка на вход
            Label loginLabel = new Label();
            loginLabel.Text = "Уже есть аккаунт? Войти";
            loginLabel.Location = new Point(50, 450);
            loginLabel.Size = new Size(350, 20);
            loginLabel.Font = new Font("Arial", 10, FontStyle.Underline);
            loginLabel.ForeColor = Color.Blue;
            loginLabel.Cursor = Cursors.Hand;
            loginLabel.Click += LoginLabel_Click;
            this.Controls.Add(loginLabel);
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            // Находим элементы управления
            TextBox emailTextBox = (TextBox)this.Controls.Find("txtEmail", true)[0];
            TextBox passwordTextBox = (TextBox)this.Controls.Find("txtPassword", true)[0];
            TextBox confirmTextBox = (TextBox)this.Controls.Find("txtConfirmPassword", true)[0];
            CheckBox agreeCheckBox = (CheckBox)this.Controls.Find("chkAgree", true)[0];

            // Очистка предыдущих сообщений об ошибках
            ClearErrorMessages();

            bool isValid = true;

            // Валидация Email
            if (string.IsNullOrWhiteSpace(emailTextBox.Text))
            {
                ShowErrorMessage("Введите email", emailTextBox);
                isValid = false;
            }
            else if (!IsValidEmail(emailTextBox.Text))
            {
                ShowErrorMessage("Неверный формат email", emailTextBox);
                isValid = false;
            }

            // Валидация пароля
            if (string.IsNullOrWhiteSpace(passwordTextBox.Text))
            {
                ShowErrorMessage("Введите пароль", passwordTextBox);
                isValid = false;
            }
            else if (passwordTextBox.Text.Length < 8)
            {
                ShowErrorMessage("Пароль слишком короткий (мин. 8 символов)", passwordTextBox);
                isValid = false;
            }
            else if (!HasLettersAndDigits(passwordTextBox.Text))
            {
                ShowErrorMessage("Пароль должен содержать буквы и цифры", passwordTextBox);
                isValid = false;
            }

            // Валидация подтверждения пароля
            if (string.IsNullOrWhiteSpace(confirmTextBox.Text))
            {
                ShowErrorMessage("Подтвердите пароль", confirmTextBox);
                isValid = false;
            }
            else if (passwordTextBox.Text != confirmTextBox.Text)
            {
                ShowErrorMessage("Пароли не совпадают", confirmTextBox);
                isValid = false;
            }

            // Валидация чекбокса
            if (!agreeCheckBox.Checked)
            {
                ShowErrorMessage("Необходимо принять условия", agreeCheckBox);
                isValid = false;
            }

            // Если все валидации пройдены
            if (isValid)
            {
                // Получаем остальные данные
                TextBox firstNameTextBox = (TextBox)this.Controls.Find("txtFirstName", true)[0];
                TextBox lastNameTextBox = (TextBox)this.Controls.Find("txtLastName", true)[0];

                // Здесь обычно сохраняем в базу данных
                // Для примера просто покажем сообщение

                MessageBox.Show(
                    "Регистрация успешна!\n\n" +
                    $"Email: {emailTextBox.Text}\n" +
                    $"Имя: {firstNameTextBox.Text}\n" +
                    $"Фамилия: {lastNameTextBox.Text}",
                    "Успех",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Очистка формы после успешной регистрации
                emailTextBox.Text = "";
                passwordTextBox.Text = "";
                confirmTextBox.Text = "";
                firstNameTextBox.Text = "";
                lastNameTextBox.Text = "";
                agreeCheckBox.Checked = false;
            }
        }

        private void LoginLabel_Click(object sender, EventArgs e)
        {
            // Открываем форму входа (в данном примере просто сообщение)
            MessageBox.Show("Переход к форме входа\n(здесь должна открываться форма LoginForm)",
                "Вход в систему",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private bool IsValidEmail(string email)
        {
            // Простая проверка email
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool HasLettersAndDigits(string text)
        {
            // Проверка, что есть и буквы, и цифры
            bool hasLetter = false;
            bool hasDigit = false;

            foreach (char c in text)
            {
                if (char.IsLetter(c)) hasLetter = true;
                if (char.IsDigit(c)) hasDigit = true;

                if (hasLetter && hasDigit) return true;
            }

            return false;
        }

        private void ShowErrorMessage(string message, Control control)
        {
            Label errorLabel = new Label();
            errorLabel.Name = "error_" + control.Name;
            errorLabel.Text = message;
            errorLabel.ForeColor = Color.Red;
            errorLabel.Font = new Font("Arial", 8);
            errorLabel.Location = new Point(control.Location.X, control.Location.Y + control.Height + 2);
            errorLabel.Size = new Size(350, 20);
            this.Controls.Add(errorLabel);
        }

        private void ClearErrorMessages()
        {
            // Удаляем все сообщения об ошибках
            List<Control> controlsToRemove = new List<Control>();

            foreach (Control control in this.Controls)
            {
                if (control.Name != null && control.Name.StartsWith("error_"))
                {
                    controlsToRemove.Add(control);
                }
            }

            foreach (Control control in controlsToRemove)
            {
                this.Controls.Remove(control);
            }
        }
    }
}