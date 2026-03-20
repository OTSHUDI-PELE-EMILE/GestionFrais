using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionFrais
{
    public partial class AjouterUserForm : Form
    {
        string connectionString = @"Data Source=Perception_Frais.db;Version=3;";
        private UtilisateurForm _parentForm;
        public AjouterUserForm()
        {
            InitializeComponent();
            Texte1.KeyPress += TextBox_KeyPress;
            Texte2.KeyPress += TextBox_KeyPress; // Remplacez par le nom de vos autres TextBox
            Texte3.KeyPress += TextBox_KeyPress;
            Texte7.KeyPress += TextBox_KeyPress;
            Texte5.KeyPress += NumericTextBox_KeyPress;
            Texte10.KeyPress += NumericTextBox_KeyPress;
            Texte6.KeyPress += NumericTextBox_KeyPress;
            //   Texte4.Validating += EmailTextBox_Validating;
        }
        public AjouterUserForm(UtilisateurForm paretForm)
        {
            InitializeComponent();
            _parentForm = paretForm;
        }
        private void TextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Vérifier si le caractère saisi est une lettre ou une touche de contrôle
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                // Empêcher la saisie
                e.Handled = true;

                // Afficher un message d'erreur
                MessageBox.Show("Seules les lettres sont autorisées !", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void NumericTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Vérifier si le caractère saisi est un chiffre ou une touche de contrôle
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                // Empêcher la saisie
                e.Handled = true;

                // Afficher un message d'erreur (facultatif)
                MessageBox.Show("Seules les chiffres sont autorisés !", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private bool IsPhoneNumberValid(string phoneNumber)
        {
            // Vérifier que le numéro commence par les préfixes autorisés et a exactement 10 chiffres
            string pattern = @"^(081|082|083|099|097|085)\d{7}$";
            Regex regex = new Regex(pattern);
            return regex.IsMatch(phoneNumber);
        }
        private void ViderChamps()
        {
            Texte1.Clear();
            Texte2.Clear();
            Texte3.Clear();
            Texte4.Clear();
            Texte5.Clear();
            Texte6.Clear();
            Texte7.Clear();
            Texte8.SelectedIndex = -1; // Réinitialiser le ComboBox (aucun élément sélectionné)
            Texte10.Clear(); // Vider le champ de confirmation
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            // Vérifiez si l'un des champs est vide
            if (string.IsNullOrWhiteSpace(Texte1.Text) || string.IsNullOrWhiteSpace(Texte2.Text) ||
                string.IsNullOrWhiteSpace(Texte3.Text) || string.IsNullOrWhiteSpace(Texte4.Text) ||
                string.IsNullOrWhiteSpace(Texte5.Text) || string.IsNullOrWhiteSpace(Texte6.Text) ||
                string.IsNullOrWhiteSpace(Texte7.Text) || string.IsNullOrWhiteSpace(Texte8.Text) ||
                string.IsNullOrWhiteSpace(Texte10.Text)) // Vérifiez le champ de confirmation
            {
                MessageBox.Show("Tous les champs doivent être remplis.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Sortie de la méthode si un champ est vide
            }

            // Vérifiez si les mots de passe correspondent
            if (Texte6.Text != Texte10.Text)
            {
                MessageBox.Show("Les mots de passe ne correspondent pas.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Sortie de la méthode si les mots de passe ne correspondent pas
            }
            // Vérifiez le numéro de téléphone
            if (!IsPhoneNumberValid(Texte5.Text))
            {
                MessageBox.Show("Le numéro de téléphone doit commencer par 081, 082, 083, 099, 097, ou 085 et contenir exactement 10 chiffres.",
                                "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Sortie de la méthode si le numéro est invalide
            }
            // Vérifiez l'email
            if (!IsValidEmail(Texte4.Text))
            {
                MessageBox.Show("Adresse E-Mail invalide", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Sortie de la méthode si l'email n'est pas valide
            }
            // Chaîne de connexion SQLite
            string connectionString = @"Data Source=Perception_Frais.db;Version=3;";

            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Vérifiez si l'email existe déjà
                    string checkEmailQuery = "SELECT COUNT(*) FROM utilisateur WHERE Email = @Email";
                    using (SQLiteCommand checkEmailCommand = new SQLiteCommand(checkEmailQuery, connection))
                    {
                        checkEmailCommand.Parameters.AddWithValue("@Email", Texte4.Text);
                        int emailExists = Convert.ToInt32(checkEmailCommand.ExecuteScalar());

                        if (emailExists > 0)
                        {
                            MessageBox.Show("Cette adresse email est déjà utilisée.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return; // Sortie de la méthode si l'email est déjà utilisé
                        }
                    }
                    // Vérifiez si l'email existe déjà
                    string checkENomQuery = "SELECT COUNT(*) FROM utilisateur WHERE Prenom = @Prenom";
                    using (SQLiteCommand checkPrenomCommand = new SQLiteCommand(checkENomQuery, connection))
                    {
                        checkPrenomCommand.Parameters.AddWithValue("@Prenom", Texte3.Text);
                        int PrenomExists = Convert.ToInt32(checkPrenomCommand.ExecuteScalar());

                        if (PrenomExists > 0)
                        {
                            MessageBox.Show("Ce Prenom est déjà utilisée.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return; // Sortie de la méthode si l'email est déjà utilisé
                        }
                    }

                    // Insertion des données dans la table utilisateur
                    string query = "INSERT INTO utilisateur ([Nom], [PostNom], [Prenom], [Email], [Contact], [Password], [Adresse], [Role]) " +
                                   "VALUES (@Nom, @PostNom, @Prenom, @Email, @Contact, @Password, @Adresse, @Role)";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Nom", Texte1.Text);
                        command.Parameters.AddWithValue("@PostNom", Texte2.Text);
                        command.Parameters.AddWithValue("@Prenom", Texte3.Text);
                        command.Parameters.AddWithValue("@Email", Texte4.Text);

                        if (IsPhoneNumberValid(Texte5.Text))
                        {
                            command.Parameters.AddWithValue("@Contact", Texte5.Text);
                        }
                        else
                        {
                            MessageBox.Show("Veuillez entrer un numéro de contact valide.");
                            return; // Sortie de la méthode si le contact est invalide
                        }

                        command.Parameters.AddWithValue("@Password", Texte6.Text);
                        command.Parameters.AddWithValue("@Adresse", Texte7.Text);
                        command.Parameters.AddWithValue("@Role", Texte8.Text);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Les données ont été insérées avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            // Vider les champs après un enregistrement réussi
                            ViderChamps();
                            _parentForm.LoadUserData();
                        }
                        else
                        {
                            MessageBox.Show("L'insertion des données a échoué.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur : " + ex.Message + "\n" + ex.StackTrace, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (connection.State == ConnectionState.Open)
                    {
                        connection.Close();
                    }
                }
            }


        }
        private bool IsValidEmail(string email)
        {
            // Vérifier que l'email se termine par "@gmail.com"
            return email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase);
        }

        private void guna2CirclePictureBox2_Click(object sender, EventArgs e)
        {
            _parentForm.LoadUserData(); // Actualiser l'instance ouverte
            this.Close();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            ViderChamps();
        }
    }
    
}
