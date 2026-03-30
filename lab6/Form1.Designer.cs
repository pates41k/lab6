namespace Lab6
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox tbAReal;
        private System.Windows.Forms.TextBox tbAImag;
        private System.Windows.Forms.TextBox tbBReal;
        private System.Windows.Forms.TextBox tbBImag;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.Label labelResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tbAReal = new TextBox();
            tbAImag = new TextBox();
            tbBReal = new TextBox();
            tbBImag = new TextBox();
            btnCalc = new Button();
            labelResult = new Label();
            SuspendLayout();

            // tbAReal
            tbAReal.Location = new Point(50, 30);
            tbAReal.Size = new Size(100, 23);
            tbAReal.Name = "tbAReal";

            // tbAImag
            tbAImag.Location = new Point(170, 30);
            tbAImag.Size = new Size(100, 23);
            tbAImag.Name = "tbAImag";

            // tbBReal
            tbBReal.Location = new Point(50, 80);
            tbBReal.Size = new Size(100, 23);
            tbBReal.Name = "tbBReal";

            // tbBImag
            tbBImag.Location = new Point(170, 80);
            tbBImag.Size = new Size(100, 23);
            tbBImag.Name = "tbBImag";

            // btnCalc
            btnCalc.Location = new Point(100, 130);
            btnCalc.Size = new Size(120, 30);
            btnCalc.Name = "btnCalc";
            btnCalc.Text = "Обчислити";
            btnCalc.UseVisualStyleBackColor = true;

            // labelResult
            labelResult.Location = new Point(50, 180);
            labelResult.Size = new Size(250, 30);
            labelResult.Name = "labelResult";
            labelResult.Text = "Результат:";

            // Form1
            ClientSize = new Size(320, 250);
            Controls.Add(tbAReal);
            Controls.Add(tbAImag);
            Controls.Add(tbBReal);
            Controls.Add(tbBImag);
            Controls.Add(btnCalc);
            Controls.Add(labelResult);
            Name = "Form1";
            Text = "Ділення комплексних чисел";

            ResumeLayout(false);
            PerformLayout();
        }
    }
}