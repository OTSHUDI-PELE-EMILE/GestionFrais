namespace GestionFrais
{
    partial class AdministrateurForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdministrateurForm));
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.mainpanel = new Guna.UI2.WinForms.Guna2Panel();
            this.menuNavig = new Guna.UI2.WinForms.Guna2Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblprenom = new System.Windows.Forms.Label();
            this.lblpostom = new System.Windows.Forms.Label();
            this.lblnom = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.Acceuil = new System.Windows.Forms.Button();
            this.guna2CirclePictureBox1 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel1.SuspendLayout();
            this.menuNavig.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.Gray;
            this.guna2Panel1.Controls.Add(this.menuNavig);
            this.guna2Panel1.Controls.Add(this.guna2Panel2);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(200, 502);
            this.guna2Panel1.TabIndex = 0;
            // 
            // mainpanel
            // 
            this.mainpanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainpanel.Location = new System.Drawing.Point(200, 0);
            this.mainpanel.Name = "mainpanel";
            this.mainpanel.Size = new System.Drawing.Size(600, 502);
            this.mainpanel.TabIndex = 1;
            // 
            // menuNavig
            // 
            this.menuNavig.BackColor = System.Drawing.Color.Gray;
            this.menuNavig.Controls.Add(this.panel2);
            this.menuNavig.Controls.Add(this.button1);
            this.menuNavig.Controls.Add(this.Acceuil);
            this.menuNavig.Controls.Add(this.guna2CirclePictureBox1);
            this.menuNavig.Dock = System.Windows.Forms.DockStyle.Left;
            this.menuNavig.Location = new System.Drawing.Point(0, 0);
            this.menuNavig.Name = "menuNavig";
            this.menuNavig.Size = new System.Drawing.Size(200, 502);
            this.menuNavig.TabIndex = 3;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblprenom);
            this.panel2.Controls.Add(this.lblpostom);
            this.panel2.Controls.Add(this.lblnom);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 430);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 30);
            this.panel2.TabIndex = 11;
            // 
            // lblprenom
            // 
            this.lblprenom.AutoSize = true;
            this.lblprenom.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblprenom.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblprenom.ForeColor = System.Drawing.Color.White;
            this.lblprenom.Location = new System.Drawing.Point(78, 0);
            this.lblprenom.Name = "lblprenom";
            this.lblprenom.Size = new System.Drawing.Size(39, 16);
            this.lblprenom.TabIndex = 2;
            this.lblprenom.Text = "label2";
            // 
            // lblpostom
            // 
            this.lblpostom.AutoSize = true;
            this.lblpostom.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblpostom.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpostom.ForeColor = System.Drawing.Color.White;
            this.lblpostom.Location = new System.Drawing.Point(39, 0);
            this.lblpostom.Name = "lblpostom";
            this.lblpostom.Size = new System.Drawing.Size(39, 16);
            this.lblpostom.TabIndex = 1;
            this.lblpostom.Text = "label1";
            // 
            // lblnom
            // 
            this.lblnom.AutoSize = true;
            this.lblnom.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblnom.Font = new System.Drawing.Font("Comic Sans MS", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnom.ForeColor = System.Drawing.Color.White;
            this.lblnom.Location = new System.Drawing.Point(0, 0);
            this.lblnom.Name = "lblnom";
            this.lblnom.Size = new System.Drawing.Size(39, 16);
            this.lblnom.TabIndex = 0;
            this.lblnom.Text = "label1";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.IndianRed;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(0, 460);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(200, 42);
            this.button1.TabIndex = 10;
            this.button1.Text = "Quitter";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Acceuil
            // 
            this.Acceuil.BackColor = System.Drawing.Color.Gray;
            this.Acceuil.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.Acceuil.FlatAppearance.BorderSize = 0;
            this.Acceuil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Acceuil.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Acceuil.ForeColor = System.Drawing.Color.White;
            this.Acceuil.Image = ((System.Drawing.Image)(resources.GetObject("Acceuil.Image")));
            this.Acceuil.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Acceuil.Location = new System.Drawing.Point(0, 120);
            this.Acceuil.Name = "Acceuil";
            this.Acceuil.Size = new System.Drawing.Size(200, 49);
            this.Acceuil.TabIndex = 7;
            this.Acceuil.Text = "Utilisateur";
            this.Acceuil.UseVisualStyleBackColor = false;
            this.Acceuil.Click += new System.EventHandler(this.Acceuil_Click);
            // 
            // guna2CirclePictureBox1
            // 
            this.guna2CirclePictureBox1.ErrorImage = ((System.Drawing.Image)(resources.GetObject("guna2CirclePictureBox1.ErrorImage")));
            this.guna2CirclePictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2CirclePictureBox1.Image")));
            this.guna2CirclePictureBox1.ImageRotate = 0F;
            this.guna2CirclePictureBox1.Location = new System.Drawing.Point(35, 3);
            this.guna2CirclePictureBox1.Name = "guna2CirclePictureBox1";
            this.guna2CirclePictureBox1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CirclePictureBox1.Size = new System.Drawing.Size(123, 111);
            this.guna2CirclePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2CirclePictureBox1.TabIndex = 2;
            this.guna2CirclePictureBox1.TabStop = false;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2Panel2.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(200, 502);
            this.guna2Panel2.TabIndex = 5;
            // 
            // AdministrateurForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 502);
            this.Controls.Add(this.mainpanel);
            this.Controls.Add(this.guna2Panel1);
            this.Name = "AdministrateurForm";
            this.Text = "AdministrateurForm";
            this.Load += new System.EventHandler(this.AdministrateurForm_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.menuNavig.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Panel mainpanel;
        private Guna.UI2.WinForms.Guna2Panel menuNavig;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblprenom;
        private System.Windows.Forms.Label lblpostom;
        private System.Windows.Forms.Label lblnom;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button Acceuil;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
    }
}