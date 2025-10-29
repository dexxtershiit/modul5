namespace TaskManagerApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Очистка ресурсов
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // Инициализация компонентов формы
        private void InitializeComponent()
        {
            this.txtTask = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.listBoxTasks = new System.Windows.Forms.ListBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnComplete = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // txtTask
            this.txtTask.Location = new System.Drawing.Point(12, 12);
            this.txtTask.Size = new System.Drawing.Size(300, 20);
            this.txtTask.TabIndex = 0;

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(320, 10);
            this.btnAdd.Size = new System.Drawing.Size(100, 23);
            this.btnAdd.Text = "Добавить";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // listBoxTasks
            this.listBoxTasks.FormattingEnabled = true;
            this.listBoxTasks.Location = new System.Drawing.Point(12, 45);
            this.listBoxTasks.Size = new System.Drawing.Size(300, 200);
            this.listBoxTasks.TabIndex = 1;

            // btnDelete
            this.btnDelete.Location = new System.Drawing.Point(320, 45);
            this.btnDelete.Size = new System.Drawing.Size(100, 23);
            this.btnDelete.Text = "Удалить";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // btnComplete
            this.btnComplete.Location = new System.Drawing.Point(320, 75);
            this.btnComplete.Size = new System.Drawing.Size(100, 23);
            this.btnComplete.Text = "Выполнено";
            this.btnComplete.Click += new System.EventHandler(this.btnComplete_Click);

            // Form1
            this.ClientSize = new System.Drawing.Size(434, 261);
            this.Controls.Add(this.btnComplete);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.listBoxTasks);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtTask);
            this.Text = "Учёт задач";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtTask;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.ListBox listBoxTasks;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnComplete;
    }
}
