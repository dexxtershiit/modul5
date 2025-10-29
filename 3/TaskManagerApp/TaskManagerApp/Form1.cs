using System;
using System.Windows.Forms;

namespace TaskManagerApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Добавление новой задачи
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string taskText = txtTask.Text.Trim();
            if (!string.IsNullOrEmpty(taskText))
            {
                listBoxTasks.Items.Add(taskText);
                txtTask.Clear();
            }
            else
            {
                MessageBox.Show("Введите текст задачи.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Удаление выбранной задачи
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listBoxTasks.SelectedIndex != -1)
            {
                listBoxTasks.Items.RemoveAt(listBoxTasks.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Выберите задачу для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Отметить задачу как выполненную
        private void btnComplete_Click(object sender, EventArgs e)
        {
            int index = listBoxTasks.SelectedIndex;
            if (index != -1)
            {
                string task = listBoxTasks.Items[index].ToString();
                if (!task.StartsWith("[✓] "))
                {
                    listBoxTasks.Items[index] = "[✓] " + task;
                }
            }
            else
            {
                MessageBox.Show("Выберите задачу для отметки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
