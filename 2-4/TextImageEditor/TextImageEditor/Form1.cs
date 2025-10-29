using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TextImageEditor
{
    public partial class Form1 : Form
    {
        private Image originalImage; // Исходное изображение

        public Form1()
        {
            InitializeComponent();
        }

        // Открытие текстового файла
        private void открытьТекстToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openText = new OpenFileDialog();
            openText.Filter = "Text Files (*.txt)|*.txt";
            if (openText.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = File.ReadAllText(openText.FileName);
            }
        }

        // Сохранение текста в файл
        private void сохранитьТекстToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveText = new SaveFileDialog();
            saveText.Filter = "Text Files (*.txt)|*.txt";
            if (saveText.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveText.FileName, textBox1.Text);
            }
        }

        // Открытие изображения
        private void открытьИзображениеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openImage = new OpenFileDialog();
            openImage.Filter = "Image Files (*.jpg;*.png;*.bmp)|*.jpg;*.png;*.bmp";
            if (openImage.ShowDialog() == DialogResult.OK)
            {
                originalImage = Image.FromFile(openImage.FileName);
                pictureBox1.Image = originalImage;
                trackBar1.Value = 100; // Сброс масштаба
            }
        }

        // Масштабирование изображения
        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            if (originalImage != null)
            {
                float scale = trackBar1.Value / 100f;
                int newWidth = (int)(originalImage.Width * scale);
                int newHeight = (int)(originalImage.Height * scale);
                Bitmap resized = new Bitmap(originalImage, new Size(newWidth, newHeight));
                pictureBox1.Image = resized;
            }
        }

        // Выход из приложения
        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
