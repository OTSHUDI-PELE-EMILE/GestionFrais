using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionFrais
{
    public partial class PrincipalForm : Form
    {
        private Button activeButton;
        private string Nom;
        private string Postnom;
        private string Prenom;

        private void ChangeButtonStyle(Button clickedButton)
        {
            // Remettre l'ancien bouton à son état par défaut
            if (activeButton != null)
            {
                activeButton.BackColor = Color.Gray;
                activeButton.ForeColor = Color.White;
            }

            // Appliquer les nouvelles couleurs au bouton cliqué
            clickedButton.BackColor = Color.White;
            clickedButton.ForeColor = Color.Black;

            // Enregistrer le bouton actif
            activeButton = clickedButton;
        }
        public void loadform(object Form)
        {
            if (this.mainpanel.Controls.Count > 0)
                this.mainpanel.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.mainpanel.Controls.Add(f);
            this.mainpanel.Tag = f;
            f.Show();
        }
    
        public PrincipalForm()
        {
            InitializeComponent();
            this.MinimumSize = new Size(1100, 900); // La taille minimale acceptable

        }
        public PrincipalForm(string nom, string postnom, string prenom)
        {
            InitializeComponent();
            Nom = nom;
            Postnom = postnom;
            Prenom = prenom;
            DisplayUserDetails();
        }
        private void DisplayUserDetails()
        {
            // Update labels with user details
            lblnom.Text = Nom;
            lblpostom.Text = Postnom;
            lblprenom.Text = Prenom;
        }

        private void mainpanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnFichier_Click(object sender, EventArgs e)
        {
           
        }

        private void PrincipalForm_Load(object sender, EventArgs e)
        {
            loadform(new PortailForm());
            ChangeButtonStyle(Acceuil);
        }

        private void Acceuil_Click(object sender, EventArgs e)
        {
            loadform(new PortailForm());
            ChangeButtonStyle(Acceuil);
        }

        private void btndashbaord_Click(object sender, EventArgs e)
        {
            loadform(new ListePaiement());
            ChangeButtonStyle(btndashbaord);
        }

        private void btnEleve_Click(object sender, EventArgs e)
        {
            loadform(new ContenatEleveForm());
            ChangeButtonStyle(btnEleve);
        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
              "Voulez-vous vraiment quitter l'application ?",
              "Confirmation",
              MessageBoxButtons.YesNo,
              MessageBoxIcon.Question // Icône de question
          );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
