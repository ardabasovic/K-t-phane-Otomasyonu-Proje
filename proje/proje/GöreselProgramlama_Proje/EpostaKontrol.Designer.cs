namespace GöreselProgramlama_Proje
{
    partial class EpostaKontrol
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EpostaKontrol));
            this.txtSifreKod = new System.Windows.Forms.TextBox();
            this.btnGonderYenile = new System.Windows.Forms.Button();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.btnKodAl = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtSifreKod
            // 
            this.txtSifreKod.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtSifreKod.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSifreKod.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSifreKod.ForeColor = System.Drawing.Color.Black;
            this.txtSifreKod.Location = new System.Drawing.Point(105, 150);
            this.txtSifreKod.Margin = new System.Windows.Forms.Padding(2);
            this.txtSifreKod.Multiline = true;
            this.txtSifreKod.Name = "txtSifreKod";
            this.txtSifreKod.ReadOnly = true;
            this.txtSifreKod.Size = new System.Drawing.Size(265, 37);
            this.txtSifreKod.TabIndex = 10;
            this.txtSifreKod.MouseClick += new System.Windows.Forms.MouseEventHandler(this.textBox1_MouseClick);
            this.txtSifreKod.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btnGonderYenile
            // 
            this.btnGonderYenile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnGonderYenile.Enabled = false;
            this.btnGonderYenile.FlatAppearance.BorderSize = 0;
            this.btnGonderYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGonderYenile.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGonderYenile.ForeColor = System.Drawing.Color.DimGray;
            this.btnGonderYenile.Location = new System.Drawing.Point(93, 209);
            this.btnGonderYenile.Margin = new System.Windows.Forms.Padding(2);
            this.btnGonderYenile.Name = "btnGonderYenile";
            this.btnGonderYenile.Size = new System.Drawing.Size(293, 57);
            this.btnGonderYenile.TabIndex = 11;
            this.btnGonderYenile.Text = "Gönder";
            this.btnGonderYenile.UseVisualStyleBackColor = false;
            this.btnGonderYenile.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtEposta
            // 
            this.txtEposta.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.txtEposta.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEposta.Font = new System.Drawing.Font("Microsoft YaHei UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtEposta.ForeColor = System.Drawing.Color.DarkGray;
            this.txtEposta.Location = new System.Drawing.Point(105, 97);
            this.txtEposta.Margin = new System.Windows.Forms.Padding(2);
            this.txtEposta.Multiline = true;
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.Size = new System.Drawing.Size(265, 32);
            this.txtEposta.TabIndex = 1;
            this.txtEposta.Text = "E-Posta";
            this.txtEposta.MouseClick += new System.Windows.Forms.MouseEventHandler(this.textBox2_MouseClick);
            this.txtEposta.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // btnKodAl
            // 
            this.btnKodAl.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnKodAl.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnKodAl.FlatAppearance.BorderSize = 0;
            this.btnKodAl.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightSkyBlue;
            this.btnKodAl.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightSkyBlue;
            this.btnKodAl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKodAl.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKodAl.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.btnKodAl.Location = new System.Drawing.Point(391, 83);
            this.btnKodAl.Margin = new System.Windows.Forms.Padding(2);
            this.btnKodAl.Name = "btnKodAl";
            this.btnKodAl.Size = new System.Drawing.Size(74, 51);
            this.btnKodAl.TabIndex = 25;
            this.btnKodAl.Text = "Kod Al";
            this.btnKodAl.UseVisualStyleBackColor = false;
            this.btnKodAl.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Transparent;
            this.button4.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("button4.BackgroundImage")));
            this.button4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button4.FlatAppearance.BorderSize = 0;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button4.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.button4.Location = new System.Drawing.Point(434, 2);
            this.button4.Margin = new System.Windows.Forms.Padding(2);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(37, 23);
            this.button4.TabIndex = 26;
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.LightSkyBlue;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(443, 117);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(21, 16);
            this.label1.TabIndex = 27;
            this.label1.Text = "60";
            this.label1.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("MS Reference Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(21, 27);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(434, 16);
            this.label5.TabIndex = 28;
            this.label5.Tag = "";
            this.label5.Text = "Kayit yapilan e-posta adresini giriniz \"Kod Al\" butonuna tiklayiniz.";
            // 
            // EpostaKontrol
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(476, 300);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.btnKodAl);
            this.Controls.Add(this.txtEposta);
            this.Controls.Add(this.btnGonderYenile);
            this.Controls.Add(this.txtSifreKod);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "EpostaKontrol";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EpostaKontrol";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.EpostaKontrol_FormClosed);
            this.Load += new System.EventHandler(this.EpostaKontrol_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.EpostaKontrol_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.EpostaKontrol_MouseMove);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.EpostaKontrol_MouseUp);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSifreKod;
        private System.Windows.Forms.Button btnGonderYenile;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.Button btnKodAl;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
    }
}