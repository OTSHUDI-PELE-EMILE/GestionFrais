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
    public partial class LoginForm : Form
    {
        Timer timer;
        bool showErrorMessage = false;
        string errorMessage = "";
        bool openNewForm = false;
        string role = "";
        string nom = "", postnom = "", prenom = "", emaill = "";
        string connectionString = "";

        private void Text2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)  // Si la touche Enter est pressée
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                // Passer au bouton de connexion
                btnConnexion.PerformClick();  // Simule un clic sur le bouton de connexion
            }
        }
        

        private void Text1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)  // Si la touche Enter est pressée
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                // Passer au champ mot de passe
                Text2.Focus();
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            Text2.UseSystemPasswordChar = true;
       
            // Enregistrer les événements KeyDown
            Text1.KeyDown += new KeyEventHandler(Text1_KeyDown);
            Text2.KeyDown += new KeyEventHandler(Text2_KeyDown);
        }

        private void btnEffacer_Click(object sender, EventArgs e)
        {
            Text2.Text = "";
            Text1.Text = "";
            // Tester la connexion à la base de données
        }

        private void masque_MouseDown(object sender, MouseEventArgs e)
        {
            Text2.UseSystemPasswordChar = false;
        }

        private void masque_MouseUp(object sender, MouseEventArgs e)
        {
            Text2.UseSystemPasswordChar = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Stop the timer
            timer.Stop();
            PictureBox.Visible = false;

            // Show the error message if needed
            if (showErrorMessage)
            {
                MessageBox.Show(errorMessage, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                showErrorMessage = false; // Reset flag
            }

            // Open the new form if needed
            if (openNewForm)
            {
                if (role == "Administrateur")
                {
                    var adminForm = new AdministrateurForm(nom, postnom, prenom);
                    adminForm.Show();
                }
                else if (role == "Utilisateur")
                {
                    var pharmacistForm = new PrincipalForm(nom, postnom, prenom);
                    pharmacistForm.Show();
                }

                this.Hide(); // Hide the current form
                openNewForm = false; // Reset flag
            }
        }

        public LoginForm()
        {

            InitializeComponent();
          
            Text1.Focus();
            PictureBox.Visible = false;

            timer = new Timer();
            timer.Interval = 100;
            timer.Tick += timer1_Tick;

            
   
            connectionString = @"Data Source=" + Path.Combine(Application.StartupPath, "Perception_Frais.db") + ";Version=3;"; // Chaine de connexion SQLite
        }
        private void btnConnexion_Click(object sender, EventArgs e)
        {
            string email = Text1.Text.Trim();
            string password = Text2.Text.Trim();

            // Check if fields are empty
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                errorMessage = "Veuillez remplir tous les champs";
                showErrorMessage = true;
                PictureBox.Visible = true;
                Text1.KeyDown += new KeyEventHandler(Text1_KeyDown);
                timer.Start(); // Start timer to display PictureBox
                return;

            }

            // Check user credentials
            if (VerifyUser(email, password))
            {
                // Open form based on role after PictureBox is shown for the defined duration
                PictureBox.Visible = true;
                openNewForm = true;
                timer.Start(); // Start timer to display PictureBox before opening new form
            }
            else
            {
                errorMessage = "Email ou mot de passe incorrect";
                showErrorMessage = true;
                PictureBox.Visible = true;
                timer.Start(); // Start timer to display PictureBox
            }
        }
        private bool VerifyUser(string email, string password)
        {
            bool isAuthenticated = false;

            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT Role, Nom, Postnom, Prenom FROM utilisateur WHERE Prenom = @Prenom AND Password = @Password";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Prenom", email);
                        command.Parameters.AddWithValue("@Password", password);

                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                role = reader["Role"].ToString();
                                nom = reader["Nom"].ToString();
                                postnom = reader["Postnom"].ToString();
                                prenom = reader["Prenom"].ToString();
                                isAuthenticated = true;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    errorMessage = "Erreur lors de la connexion : " + ex.Message;
                    showErrorMessage = true;
                }
                finally
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }

            return isAuthenticated;
        }
    }
}
