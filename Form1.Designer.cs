namespace TimeApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox textBoxH;
        private System.Windows.Forms.TextBox textBoxM;
        private System.Windows.Forms.TextBox textBoxS;
        private System.Windows.Forms.Button buttonSet;
        private System.Windows.Forms.Button buttonShow;
        private System.Windows.Forms.Button buttonCopy;
        private System.Windows.Forms.Label label1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBoxH = new System.Windows.Forms.TextBox();
            this.textBoxM = new System.Windows.Forms.TextBox();
            this.textBoxS = new System.Windows.Forms.TextBox();
            this.buttonSet = new System.Windows.Forms.Button();
            this.buttonShow = new System.Windows.Forms.Button();
            this.buttonCopy = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();

            this.SuspendLayout();

            // textBoxH
            this.textBoxH.Location = new System.Drawing.Point(20, 20);
            this.textBoxH.Size = new System.Drawing.Size(50, 20);

            // textBoxM
            this.textBoxM.Location = new System.Drawing.Point(80, 20);
            this.textBoxM.Size = new System.Drawing.Size(50, 20);

            // textBoxS
            this.textBoxS.Location = new System.Drawing.Point(140, 20);
            this.textBoxS.Size = new System.Drawing.Size(50, 20);

            // buttonSet
            this.buttonSet.Location = new System.Drawing.Point(20, 60);
            this.buttonSet.Size = new System.Drawing.Size(80, 30);
            this.buttonSet.Text = "Задати";
            this.buttonSet.Click += new System.EventHandler(this.buttonSet_Click);

            // buttonShow
            this.buttonShow.Location = new System.Drawing.Point(110, 60);
            this.buttonShow.Size = new System.Drawing.Size(80, 30);
            this.buttonShow.Text = "Показати";
            this.buttonShow.Click += new System.EventHandler(this.buttonShow_Click);

            // buttonCopy
            this.buttonCopy.Location = new System.Drawing.Point(200, 60);
            this.buttonCopy.Size = new System.Drawing.Size(80, 30);
            this.buttonCopy.Text = "Копія";
            this.buttonCopy.Click += new System.EventHandler(this.buttonCopy_Click);

            // label1
            this.label1.Location = new System.Drawing.Point(20, 110);
            this.label1.Size = new System.Drawing.Size(250, 30);

            // Form1
            this.ClientSize = new System.Drawing.Size(300, 160);
            this.Controls.Add(this.textBoxH);
            this.Controls.Add(this.textBoxM);
            this.Controls.Add(this.textBoxS);
            this.Controls.Add(this.buttonSet);
            this.Controls.Add(this.buttonShow);
            this.Controls.Add(this.buttonCopy);
            this.Controls.Add(this.label1);
            this.Text = "Час";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}