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
    public partial class ContenatEleveForm : Form
    {
        private Button activeButton;
        public ContenatEleveForm()
        {
            InitializeComponent();
        }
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
            if (this.mainPanel.Controls.Count > 0)
                this.mainPanel.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.mainPanel.Controls.Add(f);
            this.mainPanel.Tag = f;
            f.Show();
        }
        private void ContenatEleveForm_Load(object sender, EventArgs e)
        {
            loadform(new ElèveForm());
            ChangeButtonStyle(btnEleve);
        }

        private void btndashbaord_Click(object sender, EventArgs e)
        {
            loadform(new PramettreForm());
            ChangeButtonStyle(btndashbaord);
        }

        private void btnEleve_Click(object sender, EventArgs e)
        {
            loadform(new ElèveForm());
            ChangeButtonStyle(btnEleve);
        }
    }
}
