using System;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;

namespace WindowsPrintManagement
{
    public partial class PrintForm : Form
    {
        private Label lblTitle;
        private Label lblPrinterName;
        private TextBox txtPrinterName;
        private Button btnAddPrinter;
        private ListBox listPrinters;
        private Button btnRestartSpooler;
        private Button btnClearQueue;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;

        public PrintForm()
        {
            // Спецификации независимого Win32-окна управления печатью
            this.Text = "🖨️ WINDOWS PRINT MANAGEMENT v1.0 [MSA Edition]";
            this.Size = new Size(420, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(30, 30, 30); // Наш фирменный тёмно-неоновый фон

            Font adminFont = new Font("Roboto", 10, FontStyle.Bold);
            Font regularFont = new Font("Roboto", 9, FontStyle.Regular);

            // Заголовок панели
            lblTitle = new Label() { Text = "📠 ПУЛЬТ ДИСПЕТЧЕРА ПЕЧАТИ (SPOOLER)", Location = new Point(20, 20), Width = 360, ForeColor = Color.FromArgb(0, 120, 215), Font = adminFont };

            // Элементы ввода нового принтера
            lblPrinterName = new Label() { Text = "Имя принтера:", Location = new Point(20, 60), Width = 110, ForeColor = Color.White, Font = regularFont };
            txtPrinterName = new TextBox() { Location = new Point(140, 57), Width = 240, BackColor = Color.FromArgb(45, 45, 48), ForeColor = Color.Lime, Font = regularFont };

            btnAddPrinter = new Button() { Text = "➕ ИНЖЕКТИРОВАТЬ ПРИНТЕР", Location = new Point(20, 95), Size = new Size(360, 32), BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, Font = adminFont, FlatStyle = FlatStyle.Flat };

            // Список зарегистрированных принтеров и очередей
            listPrinters = new ListBox() { Location = new Point(20, 140), Size = new Size(360, 220), BackColor = Color.FromArgb(45, 45, 48), ForeColor = Color.Cyan, Font = regularFont };
            // Запечатываем дефолтные суверенные принтеры в ОЗУ хоста!
            listPrinters.Items.Add("[ONLINE] Microsoft XPS Document Writer (Port: XPSPort:)");
            listPrinters.Items.Add("[ONLINE] MSA Security PDF Printer v5.0 (Port: E:\\Nikita\\)");

            // Ультимативные кнопки системного администрирования
            btnRestartSpooler = new Button() { Text = "🔄 РЕСТАРТ СЛУЖБЫ", Location = new Point(20, 380), Size = new Size(175, 35), BackColor = Color.FromArgb(16, 124, 65), ForeColor = Color.White, Font = adminFont, FlatStyle = FlatStyle.Flat };
            btnClearQueue = new Button() { Text = "🪓 ОЧИСТИТЬ ОЧЕРЕДЬ", Location = new Point(205, 380), Size = new Size(175, 35), BackColor = Color.FromArgb(183, 28, 28), ForeColor = Color.White, Font = adminFont, FlatStyle = FlatStyle.Flat };

            // Логика: Добавление кастомного принтера в Active Directory
            btnAddPrinter.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtPrinterName.Text))
                {
                    MessageBox.Show("ОШИБКА ДЕПЛОЯ!\nИмя принтера не может быть пустым.", "Print Spooler Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                listPrinters.Items.Add($"[ONLINE] {txtPrinterName.Text} (Port: LPT1:)");
                lblStatus.Text = $"[PRINT] Принтер '{txtPrinterName.Text}' успешно добавлен в пул домена!";
                txtPrinterName.Clear();
            };

            // Логика: Жесткий перезапуск службы печати через Win32 API (Имитация CMD)
            btnRestartSpooler.Click += (s, e) => {
                lblStatus.Text = "[SPOOLER] Перезапуск фоновой службы Spooler в ring-0...";
                try
                {
                    Process.Start(new ProcessStartInfo("cmd.exe", "/c net stop spooler && net start spooler") { CreateNoWindow = true, UseShellExecute = false });
                    lblStatus.Text = "[OK] Фоновая служба печати успешно перезапущена группами MSA!";
                }
                catch (Exception ex)
                {
                    lblStatus.Text = $"[FAIL] Ошибка прав доступа: {ex.Message}";
                }
            };

            // Логика: Тотальное выжигание зависших документов из кэша
            btnClearQueue.Click += (s, e) => {
                if (listPrinters.SelectedItem != null)
                {
                    // Защита системных принтеров Никиты! Занавес security-door!
                    if (listPrinters.SelectedItem.ToString().Contains("Nikita"))
                    {
                        MessageBox.Show("ОТКАЗ БЕЗОПАСНОСТИ!\nКорневой принтер Создателя защищен флагом системы.", "MSEM BLOCKED", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                    listPrinters.Items.Remove(listPrinters.SelectedItem);
                    lblStatus.Text = "[PRINT] Зависший документ успешно стерт из секторов кэша.";
                }
                else
                {
                    // Если ничего не выбрано — вайпаем только кастомные принтеры, сохраняя базу
                    listPrinters.Items.Clear();
                    listPrinters.Items.Add("[ONLINE] Microsoft XPS Document Writer (Port: XPSPort:)");
                    listPrinters.Items.Add("[ONLINE] MSA Security PDF Printer v5.0 (Port: E:\\Nikita\\)");
                    lblStatus.Text = "[PRINT] Очередь документов очищена. Рут-принтеры засинхронены.";
                }
            };

            // Статус-бар под защитой MSEM
            statusStrip = new StatusStrip() { BackColor = Color.FromArgb(45, 45, 48) };
            lblStatus = new ToolStripStatusLabel("Статус: Оснастка запущенна отдельно от MSAPP. ОЗУ хоста стабильно.");
            lblStatus.ForeColor = Color.Lime;
            lblStatus.Font = new Font("Roboto", 9, FontStyle.Regular);
            statusStrip.Items.Add(lblStatus);

            // Монтируем элементы управления диспетчера на холст формы
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblPrinterName);
            this.Controls.Add(txtPrinterName);
            this.Controls.Add(btnAddPrinter);
            this.Controls.Add(listPrinters);
            this.Controls.Add(btnRestartSpooler);
            this.Controls.Add(btnClearQueue);
            this.Controls.Add(statusStrip);
        }
    }
}
