namespace SimpleCalculator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtDisplay = new System.Windows.Forms.TextBox();
            this.SuspendLayout();

            // txtDisplay
            this.txtDisplay.Location = new System.Drawing.Point(12, 12);
            this.txtDisplay.Size = new System.Drawing.Size(210, 20);
            this.txtDisplay.Text = "0";
            this.txtDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDisplay.ReadOnly = true;

            // Создание кнопок
            string[] buttons = { "7", "8", "9", "/", "4", "5", "6", "*", "1", "2", "3", "-", "0", "C", "=", "+" };
            int x = 12, y = 40;
            for (int i = 0; i < buttons.Length; i++)
            {
                Button btn = new Button();
                btn.Text = buttons[i];
                btn.Size = new System.Drawing.Size(45, 30);
                btn.Location = new System.Drawing.Point(x, y);

                if (char.IsDigit(buttons[i], 0))
                    btn.Click += new System.EventHandler(this.Number_Click);
                else if (buttons[i] == "=")
                    btn.Click += new System.EventHandler(this.btnEqual_Click);
                else if (buttons[i] == "C")
                    btn.Click += new System.EventHandler(this.btnClear_Click);
                else
                    btn.Click += new System.EventHandler(this.Operation_Click);

                this.Controls.Add(btn);

                x += 50;
                if ((i + 1) % 4 == 0)
                {
                    x = 12;
                    y += 35;
                }
            }

            // Form1
            this.ClientSize = new System.Drawing.Size(235, 200);
            this.Controls.Add(this.txtDisplay);
            this.Text = "Калькулятор";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtDisplay;
    }
}
