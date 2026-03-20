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
    public partial class PramettreForm : Form
    {
        public PramettreForm()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            TrancheForm monForm = new TrancheForm();
            monForm.ShowDialog();// Ouvre en mode modal
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            AjouterOption monForm = new AjouterOption();
            monForm.ShowDialog();// Ouvre en mode modal
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            AjouterClasse monForm = new AjouterClasse();
            monForm.ShowDialog();// Ouvre en mode modal
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            ParamettreForm monForm = new ParamettreForm();
            monForm.ShowDialog();// Ouvre en mode modal
        }
    }
}
