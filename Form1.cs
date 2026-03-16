namespace TimeConverter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // Настройка формы
            this.Text = "AM/PM Конвертер";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Label 1: Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "Конвертер времени AM/PM";
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(70, 20);
            this.Controls.Add(lblTitle);

            // Label 2: Введите время
            Label lblInput = new Label();
            lblInput.Text = "Введите время (ЧЧ:ММ):";
            lblInput.Font = new Font("Segoe UI", 10);
            lblInput.AutoSize = true;
            lblInput.Location = new Point(30, 70);
            this.Controls.Add(lblInput);

            // TextBox для ввода времени
            TextBox txtTime = new TextBox();
            txtTime.Name = "txtTime";
            txtTime.Font = new Font("Segoe UI", 12);
            txtTime.Size = new Size(150, 30);
            txtTime.Location = new Point(30, 100);
            txtTime.PlaceholderText = "Например: 14:30";
            this.Controls.Add(txtTime);

            // Label 3: Выберите формат
            Label lblFormat = new Label();
            lblFormat.Text = "Текущий формат:";
            lblFormat.Font = new Font("Segoe UI", 10);
            lblFormat.AutoSize = true;
            lblFormat.Location = new Point(30, 145);
            this.Controls.Add(lblFormat);

            // ComboBox для выбора формата
            ComboBox cmbFormat = new ComboBox();
            cmbFormat.Name = "cmbFormat";
            cmbFormat.Font = new Font("Segoe UI", 10);
            cmbFormat.Size = new Size(150, 28);
            cmbFormat.Location = new Point(30, 175);
            cmbFormat.Items.AddRange(new object[] { "AM", "PM" });
            cmbFormat.SelectedIndex = 0;
            this.Controls.Add(cmbFormat);

            // Button: Конвертировать
            Button btnConvert = new Button();
            btnConvert.Name = "btnConvert";
            btnConvert.Text = "Конвертировать";
            btnConvert.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnConvert.Size = new Size(150, 40);
            btnConvert.Location = new Point(30, 220);
            btnConvert.BackColor = Color.FromArgb(0, 120, 215);
            btnConvert.ForeColor = Color.White;
            btnConvert.FlatStyle = FlatStyle.Flat;
            btnConvert.Click += BtnConvert_Click;
            this.Controls.Add(btnConvert);

            // Label 4: Результат
            Label lblResult = new Label();
            lblResult.Name = "lblResult";
            lblResult.Text = "Результат: ";
            lblResult.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblResult.AutoSize = true;
            lblResult.Location = new Point(30, 275);
            this.Controls.Add(lblResult);
        }

        private void BtnConvert_Click(object? sender, EventArgs e)
        {
            TextBox? txtTime = this.Controls.Find("txtTime", true).FirstOrDefault() as TextBox;
            ComboBox? cmbFormat = this.Controls.Find("cmbFormat", true).FirstOrDefault() as ComboBox;
            Label? lblResult = this.Controls.Find("lblResult", true).FirstOrDefault() as Label;

            if (txtTime == null || cmbFormat == null || lblResult == null)
                return;

            string inputTime = txtTime.Text.Trim();

            // Проверка формата времени
            if (!IsValidTimeFormat(inputTime))
            {
                MessageBox.Show("Пожалуйста, введите время в формате ЧЧ:ММ\nНапример: 14:30 или 2:45", 
                    "Ошибка ввода", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string[] parts = inputTime.Split(':');
                int hours = int.Parse(parts[0]);
                int minutes = int.Parse(parts[1]);

                if (hours < 0 || hours > 23 || minutes < 0 || minutes > 59)
                {
                    MessageBox.Show("Некорректное время!\nЧасы: 0-23, Минуты: 0-59", 
                        "Ошибка", 
                        MessageBoxButtons.OK, 
                        MessageBoxIcon.Error);
                    return;
                }

                string currentFormat = cmbFormat.SelectedItem?.ToString() ?? "AM";
                string convertedFormat = currentFormat == "AM" ? "PM" : "AM";
                
                // Конвертация
                int convertedHours = hours;
                if (currentFormat == "AM")
                {
                    // AM в PM
                    if (hours < 12)
                        convertedHours = hours + 12;
                    if (hours == 0)
                        convertedHours = 12;
                }
                else
                {
                    // PM в AM
                    if (hours >= 12)
                        convertedHours = hours - 12;
                    if (hours == 12)
                        convertedHours = 0;
                }

                string resultTime = $"{convertedHours:D2}:{minutes:D2} {convertedFormat}";
                lblResult.Text = $"Результат: {resultTime}";
                lblResult.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", 
                    "Ошибка", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
            }
        }

        private bool IsValidTimeFormat(string time)
        {
            if (string.IsNullOrWhiteSpace(time))
                return false;

            if (!time.Contains(':'))
                return false;

            string[] parts = time.Split(':');
            if (parts.Length != 2)
                return false;

            if (!int.TryParse(parts[0], out int hours) || !int.TryParse(parts[1], out int minutes))
                return false;

            return true;
        }
    }
}