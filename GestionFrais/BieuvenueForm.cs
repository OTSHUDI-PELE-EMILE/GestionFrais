using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionFrais
{
    public partial class BieuvenueForm : Form
    {
        private int progressValue = 0;
        public BieuvenueForm()
        {
            InitializeComponent();
            guna2ProgressIndicator1.Visible = false; // Renommé pour correspondre au contrôle réel
            label1.Visible = false;
            PanelTitre.Visible = true;
            CenterLabelInPanel();
        }

        private void BieuvenueForm_Load(object sender, EventArgs e)
        {
            guna2ProgressIndicator1.Visible = false;
            LoadCompanyDetails();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressValue < 100)
            {
                progressValue += 1; // Incrémenter la valeur de progression
                label1.Text = progressValue.ToString() + "%"; // Afficher le pourcentage

                // Si vous utilisez Guna2CircleProgressBar (qui a une propriété Value)
                // guna2CircleProgressBar1.Value = progressValue;

                // Si vous utilisez Guna2ProgressIndicator (animation sans valeur)
                // Pas besoin de définir une valeur, c'est une animation continue
            }
            else
            {
                timer1.Stop();
                LoginForm connexionForm = new LoginForm();
                connexionForm.Show();
                this.Hide();
            }
        }


        private void LoadCompanyDetails()
        {
            // Chaîne de connexion SQLite (assurez-vous que le chemin vers le fichier SQLite est correct)
            string connectionString = @"Data Source=Perception_Frais.db;Version=3;";

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Commande SQL pour récupérer le logo et le nom de l'entreprise depuis la table 'Parametre'
                    string query = "SELECT NomEntreprise, Logo FROM Parametre LIMIT 1";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        SQLiteDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            // Afficher le nom de l'entreprise dans le label
                            LblSysteme.Text = reader["NomEntreprise"].ToString();

                            // Vérifier si un logo existe dans la base de données
                            if (reader["Logo"] != DBNull.Value)
                            {
                                byte[] logoBytes = (byte[])reader["Logo"];
                                using (MemoryStream ms = new MemoryStream(logoBytes))
                                {
                                    PictureLogo.Image = Image.FromStream(ms);
                                }
                            }
                        }

                        reader.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors du chargement des détails de l'entreprise : " + ex.Message);
                }
            }
        }
        private void CenterLabelInPanel()
        {
            // Désactiver l'auto-size pour pouvoir ajuster manuellement la taille du label
            LblSysteme.AutoSize = false;
            LblSysteme.MaximumSize = new Size(PanelTitre.Width, 0);
            //LblSysteme.w = true;
            // Ajuster la largeur du label pour qu'il prenne toute la largeur du panel
            LblSysteme.Width = PanelTitre.Width;
            using (Graphics g = LblSysteme.CreateGraphics())
            {
                SizeF textSize = g.MeasureString(LblSysteme.Text, LblSysteme.Font, LblSysteme.Width);
                LblSysteme.Height = (int)Math.Ceiling(textSize.Height);
            }
            // Centrer verticalement le label
            int y = (PanelTitre.Height - LblSysteme.Height) / 2;
            int x = (PanelTitre.Width - LblSysteme.Width) / 2;
            LblSysteme.Location = new Point(x, y); // La position X est 0 pour qu'il occupe tout l'espace horizontal



            // Centrer le texte à l'intérieur du label
            LblSysteme.TextAlignment = ContentAlignment.MiddleCenter;
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                guna2ProgressIndicator1.Visible = true;
                label1.Visible = true;
                progressValue = 0; // Réinitialiser la progression
                guna2ProgressIndicator1.Start(); // Démarrer l'animation
                timer1.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
    }
}