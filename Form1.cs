using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace cosrt_icon
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        BaseIcon bs = new BaseIcon();
        int current_id_item = -1;
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "остатки.txt");
        bool isFirstIcon = true;
        int previousNumber = 0;

        bool items_image = false;
        bool icon2_image = false;
        bool items_icon_id_image = false;
        bool result_v2_ready_image = false;

        private void button_items_Click(object sender, EventArgs e) // Папка Items
        {
            if (items_image == false)
            {
                MessageBox.Show("В данной папке нет изображения для перемещения.");
            }
            else
            {
                ChangeNameItems();
                MoveFile("items", true);
            }
        }

        private void button1_Click(object sender, EventArgs e) // Папка Items Icon id
        {
            if (items_icon_id_image == false)
            {
                MessageBox.Show("В данной папке нет изображения для перемещения.");
            }
            else
            {
                ChangeNameItems();
                MoveFile("Items Icon id", false);
            }
        }

        private void button2_Click(object sender, EventArgs e) // Папка иконки v2
        {
            if (icon2_image == false)
            {
                MessageBox.Show("В данной папке нет изображения для перемещения.");
            }
            else
            {
                ChangeNameItems();
                MoveFile("Иконки2", false);
            }
        }

        private void button4_Click(object sender, EventArgs e) // Папка исходники V2 готовые
        {
            if (result_v2_ready_image == false)
            {
                MessageBox.Show("В данной папке нет изображения для перемещения.");
            }
            else
            {
                ChangeNameItems();
                MoveFile("исходники v2 Готовые", false);
            }
        }

        private async void button3_Click(object sender, EventArgs e) // Невалид
        {
            if (textBox2.Text == null)
            {
                MessageBox.Show("Пожалуйста укажите комментарий.");
            }
            else
            {
                using (StreamWriter writer = new StreamWriter(path, true))
                {
                    await writer.WriteLineAsync(bs.nubmer_items[current_id_item] + ", " + bs.name_items[current_id_item] + ", " + bs.dff_name_items[current_id_item] + $" // {textBox2.Text}");
                    label15.Text = "Последний отсортированный предмет (text): " + bs.nubmer_items[current_id_item];               
                }

                ChangeNameItems();
            }      
        }

        void ChangeNameItems()
        {
            current_id_item++;

            label3.Text = "Название предмета в инвентаре: " + bs.name_items[current_id_item].ToString();
            label6.Text = "Номер предмета: " + bs.nubmer_items[current_id_item].ToString();
            label4.Text = "DFF предмета: " + bs.dff_name_items[current_id_item].ToString();

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            string PathIn(string folder, string filename) => Path.Combine( baseDir, "База иконок", folder, filename);

            string GetFileName(int index) => $"{bs.nubmer_items[index]}.png";

            // pictureBox_items_icon_id
            try
            {
                using (var stream = new FileStream(PathIn("Items Icon id", GetFileName(current_id_item)), FileMode.Open, FileAccess.Read))
                    pictureBox_items_icon_id.Image = new Bitmap(stream);
                items_icon_id_image = true;
            }
            catch
            {
                using (var stream = new FileStream(PathIn("Items Icon id", "default.png"), FileMode.Open, FileAccess.Read))
                    pictureBox_items_icon_id.Image = new Bitmap(stream);
                items_icon_id_image = false;
            }

            // pictureBox_icon2
            try
            {
                using (var stream = new FileStream(PathIn("Иконки2", GetFileName(current_id_item)), FileMode.Open, FileAccess.Read))
                    pictureBox_icon2.Image = new Bitmap(stream);
                icon2_image = true;
            }
            catch
            {
                using (var stream = new FileStream(PathIn("Иконки2", "default.png"), FileMode.Open, FileAccess.Read))
                    pictureBox_icon2.Image = new Bitmap(stream);
                icon2_image = false;
            }

            // pictureBox3
            try
            {
                using (var stream = new FileStream(PathIn("Items Icon id", GetFileName(current_id_item - 1)), FileMode.Open, FileAccess.Read))
                    pictureBox3.Image = new Bitmap(stream);
            }
            catch
            {
                using (var stream = new FileStream(PathIn("Items Icon id", "default.png"), FileMode.Open, FileAccess.Read))
                    pictureBox3.Image = new Bitmap(stream);
            }

            // pictureBox4
            try
            {
                using (var stream = new FileStream(PathIn("Items Icon id", GetFileName(current_id_item + 1)), FileMode.Open, FileAccess.Read))
                    pictureBox4.Image = new Bitmap(stream);
            }
            catch
            {
                using (var stream = new FileStream(PathIn("Items Icon id", "default.png"), FileMode.Open, FileAccess.Read))
                    pictureBox4.Image = new Bitmap(stream);
            }

            // pictureBox5
            try
            {
                using (var stream = new FileStream(PathIn("Иконки2", GetFileName(current_id_item - 1)), FileMode.Open, FileAccess.Read))
                    pictureBox5.Image = new Bitmap(stream);
            }
            catch
            {
                using (var stream = new FileStream(PathIn("Иконки2", "default.png"), FileMode.Open, FileAccess.Read))
                    pictureBox5.Image = new Bitmap(stream);
            }

            // pictureBox6
            try
            {
                using (var stream = new FileStream(PathIn("Иконки2", GetFileName(current_id_item + 1)), FileMode.Open, FileAccess.Read))
                    pictureBox6.Image = new Bitmap(stream);
            }
            catch
            {
                using (var stream = new FileStream(PathIn("Иконки2", "default.png"), FileMode.Open, FileAccess.Read))
                    pictureBox6.Image = new Bitmap(stream);
            }

            // pictureBox7
            try
            {
                using (var stream = new FileStream(PathIn("исходники v2 Готовые", GetFileName(current_id_item - 1)), FileMode.Open, FileAccess.Read))
                    pictureBox7.Image = new Bitmap(stream);
            }
            catch
            {
                using (var stream = new FileStream(PathIn("исходники v2 Готовые", "default.png"), FileMode.Open, FileAccess.Read))
                    pictureBox7.Image = new Bitmap(stream);
            }

            // pictureBox8
            try
            {
                using (var stream = new FileStream(PathIn("исходники v2 Готовые", GetFileName(current_id_item + 1)), FileMode.Open, FileAccess.Read))
                    pictureBox8.Image = new Bitmap(stream);
            }
            catch
            {
                using (var stream = new FileStream(PathIn("исходники v2 Готовые", "default.png"), FileMode.Open, FileAccess.Read))
                    pictureBox8.Image = new Bitmap(stream);
            }

            // pictureBox_items
            try
            {
                using (var stream = new FileStream(PathIn("items", GetFileName(current_id_item)), FileMode.Open, FileAccess.Read))
                    pictureBox_items.Image = new Bitmap(stream);
                items_image = true;
            }
            catch
            {
                using (var stream = new FileStream(PathIn("items", "default.png"), FileMode.Open, FileAccess.Read))
                    pictureBox_items.Image = new Bitmap(stream);
                items_image = false;
            }

            // pictureBox1
            try
            {
                using (var stream = new FileStream(PathIn("items", GetFileName(current_id_item - 1)), FileMode.Open, FileAccess.Read))
                    pictureBox1.Image = new Bitmap(stream);
            }
            catch
            {
                using (var stream = new FileStream(PathIn("items", "default.png"), FileMode.Open, FileAccess.Read))
                    pictureBox1.Image = new Bitmap(stream);
            }

            // pictureBox2
            try
            {
                using (var stream = new FileStream(PathIn("items", GetFileName(current_id_item + 1)), FileMode.Open, FileAccess.Read))
                    pictureBox2.Image = new Bitmap(stream);
            }
            catch
            {
                using (var stream = new FileStream(PathIn("items", "default.png"), FileMode.Open, FileAccess.Read))
                    pictureBox2.Image = new Bitmap(stream);
            }

            // pictureBox_result_v2_ready
            try
            {
                using (var stream = new FileStream(PathIn("исходники v2 Готовые", GetFileName(current_id_item)), FileMode.Open, FileAccess.Read))
                    pictureBox_result_v2_ready.Image = new Bitmap(stream);
                result_v2_ready_image = true;
            }
            catch
            {
                using (var stream = new FileStream(PathIn("исходники v2 Готовые", "default.png"), FileMode.Open, FileAccess.Read))
                    pictureBox_result_v2_ready.Image = new Bitmap(stream);
                result_v2_ready_image = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e) // Событие при загрузке
        {
            ChangeNameItems();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(textBox1.Text) > 0 && Convert.ToInt32(textBox1.Text) <= 10000)
            {
                current_id_item = Convert.ToInt32(textBox1.Text) - 2;
                ChangeNameItems();
            }
            else
            {
                MessageBox.Show("Введено некорректное число для поиска");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (items_image == false)
            {
                MessageBox.Show("В данной папке нет изображения для перемещения.");
            }
            else
            {
                ChangeNameItems();
                MoveFile("items", false);
            }              
        }

        public void MoveFile(string nameFolder, bool type)
        {
            string sourceFilePath = Path.Combine("База иконок", nameFolder, $"{bs.nubmer_items[current_id_item - 1]}.png");

            string destinationFolder = "";

            if (type == false)
            {
                destinationFolder = Path.Combine("База иконок", "ИТОГОВЫЕ ИКОНКИ");
            }
            else
            {
                destinationFolder = Path.Combine("База иконок", "ИТОГОВЫЕ 128px");
            }


            string fileName = Path.GetFileName(sourceFilePath);

            string destinationFilePath = Path.Combine(destinationFolder, fileName);

            try
            {
                File.Move(sourceFilePath, destinationFilePath);
                label15.Text = "Последний отсортированный предмет (id): " + fileName;

                // Получаем текущий номер
                string currentName = Path.GetFileNameWithoutExtension(fileName);
                int currentNumber = 0;
                int.TryParse(currentName, out currentNumber);

                // Устанавливаем цвет строки
                richTextBox1.SelectionStart = richTextBox1.TextLength;
                richTextBox1.SelectionLength = 0;

                if (isFirstIcon)
                {
                    richTextBox1.SelectionColor = richTextBox1.ForeColor; // обычный цвет
                    isFirstIcon = false; // следующий уже не первый
                }
                else
                {
                    richTextBox1.SelectionColor = (currentNumber != previousNumber + 1) ? Color.Red : richTextBox1.ForeColor;
                }

                // Добавляем строку
                richTextBox1.AppendText($"{fileName}\n");

                // Сброс цвета
                richTextBox1.SelectionColor = richTextBox1.ForeColor;

                // Сохраняем текущий номер как предыдущий
                previousNumber = currentNumber;
            }
            catch (IOException ex)
            {
                MessageBox.Show("Ошибка при перемещении файла: " + ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (current_id_item == 0)
            {
                MessageBox.Show("Нельзя");
            }
            else
            {
                current_id_item--;

                label3.Text = "Название предмета в инвентаре: " + bs.name_items[current_id_item].ToString();
                label6.Text = "Номер предмета: " + bs.nubmer_items[current_id_item].ToString();
                label4.Text = "DFF предмета: " + bs.dff_name_items[current_id_item].ToString();

                string basePath = AppDomain.CurrentDomain.BaseDirectory;

                void LoadImage(PictureBox pictureBox, string folder, string filename)
                {
                    string path = Path.Combine(basePath, "База иконок", folder, filename);
                    try
                    {
                        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read))
                        {
                            pictureBox.Image = new Bitmap(stream);
                        }
                    }
                    catch
                    {
                        string defaultPath = Path.Combine(basePath, "База иконок", folder, "default.png");
                        using (var stream = new FileStream(defaultPath, FileMode.Open, FileAccess.Read))
                        {
                            pictureBox.Image = new Bitmap(stream);
                        }
                    }
                }

                string current = $"{bs.nubmer_items[current_id_item]}.png";
                string prev = $"{bs.nubmer_items[current_id_item - 1]}.png";
                string next = $"{bs.nubmer_items[current_id_item + 1]}.png";

                LoadImage(pictureBox_items_icon_id, "Items Icon id", current);
                LoadImage(pictureBox_icon2, "Иконки2", current);
                LoadImage(pictureBox3, "Items Icon id", prev);
                LoadImage(pictureBox4, "Items Icon id", next);
                LoadImage(pictureBox5, "Иконки2", prev);
                LoadImage(pictureBox6, "Иконки2", next);
                LoadImage(pictureBox7, "исходники v2 Готовые", prev);
                LoadImage(pictureBox8, "исходники v2 Готовые", next);
                LoadImage(pictureBox_items, "items", current);
                LoadImage(pictureBox1, "items", prev);
                LoadImage(pictureBox2, "items", next);
                LoadImage(pictureBox_result_v2_ready, "исходники v2 Готовые", current);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            ChangeNameItems();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            // Получаем путь к папке "База иконок" в корне программы
            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "База иконок");

            // Проверка на существование папки
            if (Directory.Exists(folderPath))
            {
                // Открытие папки в Проводнике
                System.Diagnostics.Process.Start("explorer.exe", folderPath);
            }
            else
            {
                MessageBox.Show("Папка 'База иконок' не найдена.");
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            // Формируем путь: [текущая директория]\База иконок\ИТОГОВЫЕ ИКОНКИ
            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "База иконок", "ИТОГОВЫЕ ИКОНКИ");

            // Проверка существования папки
            if (Directory.Exists(folderPath))
            {
                // Открыть папку в проводнике
                System.Diagnostics.Process.Start("explorer.exe", folderPath);
            }
            else
            {
                MessageBox.Show("Папка 'База иконок\\ИТОГОВЫЕ ИКОНКИ' не найдена.");
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            // Формируем путь: [текущая директория]\База иконок\ИТОГОВЫЕ ИКОНКИ
            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "База иконок", "ИТОГОВЫЕ 128px");

            // Проверка существования папки
            if (Directory.Exists(folderPath))
            {
                // Открыть папку в проводнике
                System.Diagnostics.Process.Start("explorer.exe", folderPath);
            }
            else
            {
                MessageBox.Show("Папка 'База иконок\\ИТОГОВЫЕ ИКОНКИ' не найдена.");
            }
        }
    }
}
