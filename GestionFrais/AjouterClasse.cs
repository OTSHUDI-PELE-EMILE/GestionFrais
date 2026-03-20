using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionFrais
{
    public partial class AjouterClasse : Form
    {
        private readonly string connectionString = "Data Source=Perception_Frais.db";
        public AjouterClasse()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) || string.IsNullOrWhiteSpace(txtAbreviation.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires.", "Champs requis",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (OptionExists(txtNom.Text.Trim()))
                {
                    MessageBox.Show("Cette option existe déjà dans la base de données.", "Doublon détecté",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                InsertOption();

                MessageBox.Show("Option ajoutée avec succès!", "Succès",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearForm();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show($"Erreur de base de données: {ex.Message}", "Erreur",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur inattendue est survenue: {ex.Message}", "Erreur",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool OptionExists(string nomOption)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM [Classe] WHERE Nom = @Nom COLLATE NOCASE";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Nom", nomOption);
                    long count = (long)command.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        private void InsertOption()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = @"INSERT INTO [Classe] 
                               (Nom, Abreviation, DateEnregistrement) 
                               VALUES 
                               (@Nom, @Abreviation, @DateEnregistrement)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Nom", txtNom.Text.Trim());
                    command.Parameters.AddWithValue("@Abreviation", txtAbreviation.Text.Trim().ToUpper());
                    // Utilisation de la date et heure actuelles du système
                    command.Parameters.AddWithValue("@DateEnregistrement", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                    command.ExecuteNonQuery();
                }
            }
        }
        private void ClearForm()
        {
            txtNom.Clear();
            txtAbreviation.Clear();
            txtNom.Focus();
        }

        private void guna2CirclePictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEffacer_Click(object sender, EventArgs e)
        {
            txtNom.Clear();
            txtAbreviation.Clear();
            txtNom.Focus();
        }
    }
}
