namespace GestionFrais
{
    partial class ContenatEleveForm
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
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.btnEleve = new System.Windows.Forms.Button();
            this.btndashbaord = new System.Windows.Forms.Button();
            this.mainPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.Gray;
            this.guna2Panel1.Controls.Add(this.btndashbaord);
            this.guna2Panel1.Controls.Add(this.btnEleve);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(800, 47);
            this.guna2Panel1.TabIndex = 0;
            // 
            // btnEleve
            // 
            this.btnEleve.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnEleve.BackColor = System.Drawing.Color.Gray;
            this.btnEleve.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnEleve.FlatAppearance.BorderSize = 0;
            this.btnEleve.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEleve.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEleve.ForeColor = System.Drawing.Color.White;
            this.btnEleve.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEleve.Location = new System.Drawing.Point(2, 5);
            this.btnEleve.Name = "btnEleve";
            this.btnEleve.Size = new System.Drawing.Size(395, 42);
            this.btnEleve.TabIndex = 11;
            this.btnEleve.Text = "Elèves";
            this.btnEleve.UseVisualStyleBackColor = false;
            this.btnEleve.Click += new System.EventHandler(this.btnEleve_Click);
            // 
            // btndashbaord
            // 
            this.btndashbaord.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btndashbaord.BackColor = System.Drawing.Color.Gray;
            this.btndashbaord.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btndashbaord.FlatAppearance.BorderSize = 0;
            this.btndashbaord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btndashbaord.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndashbaord.ForeColor = System.Drawing.Color.White;
            this.btndashbaord.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btndashbaord.Location = new System.Drawing.Point(405, 5);
            this.btndashbaord.Name = "btndashbaord";
            this.btndashbaord.Size = new System.Drawing.Size(395, 42);
            this.btndashbaord.TabIndex = 10;
            this.btndashbaord.Text = "Reglage";
            this.btndashbaord.UseVisualStyleBackColor = false;
            this.btndashbaord.Click += new System.EventHandler(this.btndashbaord_Click);
            // 
            // mainPanel
            // 
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 47);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(800, 416);
            this.mainPanel.TabIndex = 1;
            // 
            // ContenatEleveForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 463);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.guna2Panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "ContenatEleveForm";
            this.Text = "ContenatEleveForm";
            this.Load += new System.EventHandler(this.ContenatEleveForm_Load);
            this.guna2Panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Button btnEleve;
        private System.Windows.Forms.Button btndashbaord;
        private Guna.UI2.WinForms.Guna2Panel mainPanel;
    }
}