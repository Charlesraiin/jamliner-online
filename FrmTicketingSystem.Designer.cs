namespace Novadeci
{
    partial class FrmLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnCC = new System.Windows.Forms.Button();
            this.btnLG = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.PW = new System.Windows.Forms.Label();
            this.UN = new System.Windows.Forms.Label();
            this.frmloginhead = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.btnCC);
            this.panel1.Controls.Add(this.btnLG);
            this.panel1.Controls.Add(this.textBox2);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(this.PW);
            this.panel1.Controls.Add(this.UN);
            this.panel1.Controls.Add(this.frmloginhead);
            this.panel1.Location = new System.Drawing.Point(156, 95);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(483, 270);
            this.panel1.TabIndex = 1;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnCC
            // 
            this.btnCC.Location = new System.Drawing.Point(213, 217);
            this.btnCC.Name = "btnCC";
            this.btnCC.Size = new System.Drawing.Size(75, 23);
            this.btnCC.TabIndex = 6;
            this.btnCC.Text = "Cancel";
            this.btnCC.UseVisualStyleBackColor = true;
            // 
            // btnLG
            // 
            this.btnLG.Location = new System.Drawing.Point(127, 217);
            this.btnLG.Name = "btnLG";
            this.btnLG.Size = new System.Drawing.Size(75, 23);
            this.btnLG.TabIndex = 5;
            this.btnLG.Text = "Login";
            this.btnLG.UseVisualStyleBackColor = true;
            this.btnLG.Click += new System.EventHandler(this.btnLG_Click);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(188, 157);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 4;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(188, 120);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 3;
            // 
            // PW
            // 
            this.PW.AutoSize = true;
            this.PW.BackColor = System.Drawing.Color.Transparent;
            this.PW.Location = new System.Drawing.Point(124, 157);
            this.PW.Name = "PW";
            this.PW.Size = new System.Drawing.Size(59, 13);
            this.PW.TabIndex = 2;
            this.PW.Text = "Password: ";
            // 
            // UN
            // 
            this.UN.AutoSize = true;
            this.UN.BackColor = System.Drawing.Color.Transparent;
            this.UN.Location = new System.Drawing.Point(124, 120);
            this.UN.Name = "UN";
            this.UN.Size = new System.Drawing.Size(58, 13);
            this.UN.TabIndex = 1;
            this.UN.Text = "Username:";
            // 
            // frmloginhead
            // 
            this.frmloginhead.AutoSize = true;
            this.frmloginhead.BackColor = System.Drawing.Color.Transparent;
            this.frmloginhead.Font = new System.Drawing.Font("Myanmar Text", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.frmloginhead.Location = new System.Drawing.Point(30, 21);
            this.frmloginhead.Name = "frmloginhead";
            this.frmloginhead.Size = new System.Drawing.Size(87, 48);
            this.frmloginhead.TabIndex = 0;
            this.frmloginhead.Text = "Login";
            this.frmloginhead.Click += new System.EventHandler(this.frmloginhead_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(123, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(320, 88);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // FrmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Name = "FrmLogin";
            this.Text = "FrmLogin";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label PW;
        private System.Windows.Forms.Label UN;
        private System.Windows.Forms.Label frmloginhead;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnLG;
        private System.Windows.Forms.Button btnCC;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}