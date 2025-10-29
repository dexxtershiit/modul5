using System;
using System.Drawing;
using System.Windows.Forms;

namespace SimplePainter
{
    // Основной класс формы
    public partial class Form1 : Form
    {
        // Начальная точка рисования
        private Point startPoint;
        // Конечная точка рисования
        private Point endPoint;
        // Флаг, указывающий, что пользователь сейчас рисует
        private bool isDrawing = false;
        // Текущая выбранная фигура для рисования (по умолчанию — линия)
        private string currentShape = "Line";

        // Конструктор формы
        public Form1()
        {
            InitializeComponent(); // Инициализация элементов управления
        }

        // Обработчик события нажатия кнопки мыши на холсте
        private void canvas_MouseDown(object sender, MouseEventArgs e)
        {
            isDrawing = true;           // Включаем режим рисования
            startPoint = e.Location;    // Запоминаем начальную точку
        }

        // Обработчик события отпускания кнопки мыши на холсте
        private void canvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;     // Если не рисуем — выходим
            isDrawing = false;          // Выключаем режим рисования
            endPoint = e.Location;      // Запоминаем конечную точку

            // Создаём объект Graphics для рисования на холсте
            using (Graphics g = canvas.CreateGraphics())
            {
                Pen pen = new Pen(Color.Black, 2); // Чёрная ручка толщиной 2 пикселя

                // В зависимости от выбранной фигуры рисуем нужное
                switch (currentShape)
                {
                    case "Line":
                        g.DrawLine(pen, startPoint, endPoint); // Рисуем линию
                        break;
                    case "Rectangle":
                        g.DrawRectangle(pen, GetRectangle(startPoint, endPoint)); // Рисуем прямоугольник
                        break;
                    case "Circle":
                        g.DrawEllipse(pen, GetRectangle(startPoint, endPoint)); // Рисуем окружность
                        break;
                }
            }
        }

        // Вспомогательный метод для получения прямоугольника между двумя точками
        private Rectangle GetRectangle(Point p1, Point p2)
        {
            return new Rectangle(
                Math.Min(p1.X, p2.X),               // Левая координата
                Math.Min(p1.Y, p2.Y),               // Верхняя координата
                Math.Abs(p2.X - p1.X),              // Ширина
                Math.Abs(p2.Y - p1.Y));             // Высота
        }

        // Обработчик кнопки "Линия" — выбираем режим рисования линии
        private void btnLine_Click(object sender, EventArgs e) => currentShape = "Line";

        // Обработчик кнопки "Квадрат" — выбираем режим рисования прямоугольника
        private void btnRect_Click(object sender, EventArgs e) => currentShape = "Rectangle";

        // Обработчик кнопки "Круг" — выбираем режим рисования окружности
        private void btnCircle_Click(object sender, EventArgs e) => currentShape = "Circle";
    }
}
