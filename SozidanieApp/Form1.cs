using SozidanieApp.Models;
using SozidanieApp.Services;
using SozidanieApp.Services.SozidanieApp.Services.SozidanieApp.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SozidanieApp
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
            this.Text = "ВРОО «Созидание» - Приём заявок";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;

            var lblName = new Label { Text = "ФИО:", Location = new Point(20, 20), AutoSize = true };
            var txtName = new TextBox { Name = "txtName", Location = new Point(120, 20), Width = 280 };

            var lblPhone = new Label { Text = "Телефон:", Location = new Point(20, 50), AutoSize = true };
            var txtPhone = new TextBox { Name = "txtPhone", Location = new Point(120, 50), Width = 280 };

            var lblEmail = new Label { Text = "Email (Необяз):", Location = new Point(20, 80), AutoSize = true };
            var txtEmail = new TextBox { Name = "txtEmail", Location = new Point(120, 80), Width = 280 };

            var lblTopic = new Label { Text = "Тема занятия:", Location = new Point(20, 110), AutoSize = true };
            var txtTopic = new TextBox { Name = "txtTopic", Location = new Point(120, 110), Width = 280 };

            var btnSave = new Button
            {
                Text = "Сохранить заявку",
                Location = new Point(120, 150),
                Width = 200,
                Height = 30
            };
            btnSave.Click += (s, e) => SaveApplication(txtName, txtPhone, txtEmail, txtTopic);

            this.Controls.AddRange(new Control[]
            {
                lblName, txtName,
                lblPhone, txtPhone,
                lblEmail, txtEmail,
                lblTopic, txtTopic,
                btnSave
            });
        }

        private void SaveApplication(TextBox txtName, TextBox txtPhone, TextBox txtEmail, TextBox txtTopic)
        {
            if (!ValidationService.IsNameValid(txtName.Text))
            {
                MessageBox.Show("ФИО не может быть пустым и должно содержать минимум 3 символа.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!ValidationService.IsValidPhone(txtPhone.Text))
            {
                MessageBox.Show("Введите корректный телефон (например: +7 (999) 123-45-67).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!ValidationService.IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Email указан некорректно.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        
            var app = new SozidanieApp.Models.Application(); ;
            app.Id = DateTime.Now.Millisecond;
            app.FullName = txtName.Text;
            app.Phone = txtPhone.Text;
            app.Email = txtEmail.Text;
            app.PreferredTopic = txtTopic.Text;
            app.PreferredDate = DateTime.Now;
            app.Status = "Новая";

            try
            {
                var list = new List<SozidanieApp.Models.Application>();
                if (File.Exists("applications.json"))
                {
                    string json = File.ReadAllText("applications.json");
                    
                }
                list.Add(app);

              
                string jsonString = "[";
                foreach (var item in list)
                {
                    jsonString += $"{{\"Id\":{item.Id},\"FullName\":\"{item.FullName}\",\"Phone\":\"{item.Phone}\",\"Email\":\"{item.Email}\",\"PreferredTopic\":\"{item.PreferredTopic}\",\"PreferredDate\":\"{item.PreferredDate:O}\",\"Status\":\"{item.Status}\"}},";
                }
                if (jsonString.EndsWith(","))
                    jsonString = jsonString.Substring(0, jsonString.Length - 1);
                jsonString += "]";

                File.WriteAllText("applications.json", jsonString);
                MessageBox.Show("Заявка успешно сохранена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); // Это тестовый комментарий для Git
            }
        }
    }
}