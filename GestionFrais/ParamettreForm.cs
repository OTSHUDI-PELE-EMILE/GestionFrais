using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionFrais
{
    public partial class ParamettreForm : Form
    {
        private string initialNomEntreprise;
        private string initialAdresse;
        private string initialTypeSociete;
        private string initialAdresseEmail;
        private string initialNumTel;
        private string initialSiteWeb;
        private string initialNumFax;
        private string initialSlogan;
        private string initialRegistreCommerce;
        private string initialNumFiscal;
        private string initialVille;
        private string initialPays;
        private byte[] initialLogo;
        public ParamettreForm()
        {
            InitializeComponent();

        }
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        // Vérification si la chaîne est numérique
        private bool IsNumeric(string value)
        {
            return value.All(char.IsDigit);
        }
        private void LoadFirstRecord()
        {
            string connectionString = @"Data Source=Perception_Frais.db;Version=3;";
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM Parametre ORDER BY Id ASC LIMIT 1";  // Correction ici

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        SQLiteDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            // Remplir les champs du formulaire
                            txtNomEntreprise.Text = reader["NomEntreprise"].ToString();
                            txtAdresse.Text = reader["Adresse"].ToString();
                            txtTypeSociete.Text = reader["TypeSociete"].ToString();
                            txtAdresseEmail.Text = reader["AdresseEmail"].ToString();
                            txtNumTel.Text = reader["NumTel"].ToString();
                            txtSiteWeb.Text = reader["SiteWeb"].ToString();
                            txtNumFax.Text = reader["NumFax"].ToString();
                            txtSlogan.Text = reader["Slogan"].ToString();
                            txtRegistreCommerce.Text = reader["RegistreCommerce"].ToString();
                            txtNumFiscal.Text = reader["NumFiscal"].ToString();
                            txtVille.Text = reader["Ville"].ToString();
                            txtPays.Text = reader["Pays"].ToString();

                            // Gestion du logo
                            if (reader["Logo"] != DBNull.Value)
                            {
                                byte[] logoBytes = (byte[])reader["Logo"];
                                picturlogo.Image = ByteArrayToImage(logoBytes);
                                initialLogo = logoBytes;
                            }
                            else
                            {
                                picturlogo.Image = null;
                                initialLogo = null;
                            }

                            // Sauvegarder les données initiales
                            initialNomEntreprise = txtNomEntreprise.Text;
                            initialAdresse = txtAdresse.Text;
                            initialTypeSociete = txtTypeSociete.Text;
                            initialAdresseEmail = txtAdresseEmail.Text;
                            initialNumTel = txtNumTel.Text;
                            initialSiteWeb = txtSiteWeb.Text;
                            initialNumFax = txtNumFax.Text;
                            initialSlogan = txtSlogan.Text;
                            initialRegistreCommerce = txtRegistreCommerce.Text;
                            initialNumFiscal = txtNumFiscal.Text;
                            initialVille = txtVille.Text;
                            initialPays = txtPays.Text;
                        }

                        reader.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors du chargement des données : " + ex.Message);
                }
            }
        }
        private Image ByteArrayToImage(byte[] byteArrayIn)
        {
            using (MemoryStream ms = new MemoryStream(byteArrayIn))
            {
                return Image.FromStream(ms);
            }
        }
        private void UpdateRecord()
        {
            string connectionString = @"Data Source=Perception_Frais.db;Version=3;";
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "UPDATE Parametre SET NomEntreprise = @NomEntreprise, Adresse = @Adresse, " +
                                   "TypeSociete = @TypeSociete, AdresseEmail = @AdresseEmail, NumTel = @NumTel, " +
                                   "SiteWeb = @SiteWeb, NumFax = @NumFax, Slogan = @Slogan, " +
                                   "RegistreCommerce = @RegistreCommerce, NumFiscal = @NumFiscal, " +
                                   "Ville = @Ville, Pays = @Pays WHERE Id = 1";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@NomEntreprise", txtNomEntreprise.Text);
                        cmd.Parameters.AddWithValue("@Adresse", txtAdresse.Text);
                        cmd.Parameters.AddWithValue("@TypeSociete", txtTypeSociete.Text);
                        cmd.Parameters.AddWithValue("@AdresseEmail", txtAdresseEmail.Text);
                        cmd.Parameters.AddWithValue("@NumTel", txtNumTel.Text);
                        cmd.Parameters.AddWithValue("@SiteWeb", txtSiteWeb.Text);
                        cmd.Parameters.AddWithValue("@NumFax", txtNumFax.Text);
                        cmd.Parameters.AddWithValue("@Slogan", txtSlogan.Text);
                        cmd.Parameters.AddWithValue("@RegistreCommerce", txtRegistreCommerce.Text);
                        cmd.Parameters.AddWithValue("@NumFiscal", txtNumFiscal.Text);
                        cmd.Parameters.AddWithValue("@Ville", txtVille.Text);
                        cmd.Parameters.AddWithValue("@Pays", txtPays.Text);

                        // Si le logo est présent, ajouter à la commande SQL, sinon, utiliser DBNull.Value


                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Les paramètres ont été mis à jour avec succès.");
                        }
                        else
                        {
                            MessageBox.Show("Aucune modification n'a été effectuée.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de la mise à jour des données : " + ex.Message);
                }
            }
        }
        private bool HasUnsavedChanges()
        {
            return txtNomEntreprise.Text != initialNomEntreprise ||
                   txtAdresse.Text != initialAdresse ||
                   txtTypeSociete.Text != initialTypeSociete ||
                   txtAdresseEmail.Text != initialAdresseEmail ||
                   txtNumTel.Text != initialNumTel ||
                   txtSiteWeb.Text != initialSiteWeb ||
                   txtNumFax.Text != initialNumFax ||
                   txtSlogan.Text != initialSlogan ||
                   txtRegistreCommerce.Text != initialRegistreCommerce ||
                   txtNumFiscal.Text != initialNumFiscal ||
                   txtVille.Text != initialVille ||
                   txtPays.Text != initialPays;

        }

        private void erreur()
        {
            StringBuilder messageErreur = new StringBuilder();
            bool erreurDetectee = false;

            // Vérifier chaque champ
            if (string.IsNullOrWhiteSpace(txtNomEntreprise.Text))
            {
                messageErreur.AppendLine("Le champ 'Nom de l'entreprise' est requis.");
                txtNomEntreprise.BackColor = Color.LightCoral;
                erreurDetectee = true;
            }
            else
            {
                txtNomEntreprise.BackColor = Color.White;
            }

            if (string.IsNullOrWhiteSpace(txtAdresse.Text))
            {
                messageErreur.AppendLine("Le champ 'Adresse' est requis.");
                txtAdresse.BackColor = Color.LightCoral;
                erreurDetectee = true;
            }
            else
            {
                txtAdresse.BackColor = Color.White;
            }

            if (!IsValidEmail(txtAdresseEmail.Text))
            {
                messageErreur.AppendLine("Veuillez entrer une adresse email valide.");
                txtAdresseEmail.BackColor = Color.LightCoral;
                erreurDetectee = true;
            }
            else
            {
                txtAdresseEmail.BackColor = Color.White;
            }

            if (!IsNumeric(txtNumFax.Text) || string.IsNullOrWhiteSpace(txtNumTel.Text))
            {
                messageErreur.AppendLine("Le champ 'Numéro de téléphone et Fax' sont requis et doit être numérique.");
                txtNumTel.BackColor = Color.LightCoral;
                erreurDetectee = true;
            }
            else
            {
                txtNumTel.BackColor = Color.White;
            }

            // Vérifier chaque champ
            if (string.IsNullOrWhiteSpace(txtVille.Text))
            {
                messageErreur.AppendLine("Le champ 'Ville' est requis.");
                txtVille.BackColor = Color.LightCoral;
                erreurDetectee = true;
            }
            else
            {
                txtVille.BackColor = Color.White;
            }
            // Vérifier chaque champ
            if (string.IsNullOrWhiteSpace(txtPays.Text))
            {
                messageErreur.AppendLine("Le champ 'Pays' est requis.");
                txtPays.BackColor = Color.LightCoral;
                erreurDetectee = true;
            }
            else
            {
                txtPays.BackColor = Color.White;
            }

            //if (!IsNumeric(txtNumFiscal.Text))
            //{
            //    messageErreur.AppendLine("Le champ 'Numéro Fiscal' est requis et doit être numérique.");
            //    txtNumFiscal.BackColor = Color.LightCoral;
            //    erreurDetectee = true;
            //}
            //else
            //{
            //    txtNumFiscal.BackColor = Color.White;
            //}
            // Vérifier chaque champ
            if (string.IsNullOrWhiteSpace(txtRegistreCommerce.Text))
            {
                messageErreur.AppendLine("Le champ 'Registre commerce' est requis.");
                txtRegistreCommerce.BackColor = Color.LightCoral;
                erreurDetectee = true;
            }
            else
            {
                txtRegistreCommerce.BackColor = Color.White;
            }


            // Si une erreur est détectée, afficher le message et arrêter l'exécution
            if (erreurDetectee)
            {
                MessageBox.Show(messageErreur.ToString(), "Erreur de validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Si tout est valide, on met à jour les données
            UpdateRecord();
        }


        // Exemple pour convertir une image en tableau d'octets (byte[])
        public byte[] ConvertImageToBytes(string filePath)
        {
            return File.ReadAllBytes(filePath);  // Lire le fichier et le convertir en tableau de bytes
        }
        private void Confirm()
        {
            // Vérifier s'il y a des modifications non enregistrées
            if (HasUnsavedChanges())
            {
                DialogResult result = MessageBox.Show("Vous avez des modifications non enregistrées. Voulez-vous les enregistrer avant de quitter ?", "Modifications détectées", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // Appeler la méthode de mise à jour
                    UpdateRecord();
                    this.Close();
                }
                else if (result == DialogResult.No)
                {
                    // Fermer sans enregistrer
                    this.Close();
                }
                // Si Cancel est sélectionné, ne pas fermer le formulaire
            }
            else
            {
                // Si pas de modifications, fermer normalement
                this.Close();
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "Fichiers image|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.JFIF;*.tif;*.tiff;*.ico",
                    Title = "Sélectionner une image"
                };

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFile = openFileDialog.FileName;

                    try
                    {
                        // Vérifie si le fichier est une image valide
                        using (FileStream fs = new FileStream(selectedFile, FileMode.Open, FileAccess.Read))
                        {
                            Image image = Image.FromStream(fs);
                            picturlogo.Image = (Image)image.Clone();  // Pour éviter que le stream ne bloque l'image
                        }


                    }
                    catch (OutOfMemoryException)
                    {
                        // L'image est invalide ou le fichier est corrompu
                        MessageBox.Show("Le fichier sélectionné n'est pas une image valide ou est endommagé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    catch (Exception ex)
                    {
                        // Autres erreurs d'accès fichier
                        MessageBox.Show("Une erreur est survenue lors du chargement de l'image : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Aucun fichier sélectionné.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Une erreur inattendue est survenue : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnLogo_Click(object sender, EventArgs e)
        {

            try
            {
                if (picturlogo.Image == null)
                {
                    MessageBox.Show("Aucune image n'est chargée dans l'aperçu.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                byte[] newImageBytes;
                using (MemoryStream ms = new MemoryStream())
                {
                    using (Bitmap clone = new Bitmap(picturlogo.Image))
                    {
                        clone.Save(ms, ImageFormat.Png);
                        newImageBytes = ms.ToArray();
                    }
                }

                // Connexion à la base de données
                using (SQLiteConnection con = new SQLiteConnection("Data Source=Perception_Frais.db;Version=3"))
                {
                    con.Open();

                    // Récupérer le logo actuel
                    byte[] currentLogoBytes = null;
                    using (SQLiteCommand cmd = new SQLiteCommand("SELECT Logo FROM Parametre WHERE Id = 1", con))
                    {
                        object result = cmd.ExecuteScalar();
                        if (result != DBNull.Value && result != null)
                        {
                            currentLogoBytes = (byte[])result;
                        }
                    }

                    if (currentLogoBytes != null && currentLogoBytes.SequenceEqual(newImageBytes))
                    {
                        MessageBox.Show("Aucune modification détectée sur l'image du logo.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Mise à jour dans la BDD
                    using (SQLiteCommand updateCmd = new SQLiteCommand("UPDATE Parametre SET Logo = @logo WHERE Id = 1", con))
                    {
                        updateCmd.Parameters.Add("@logo", DbType.Binary).Value = newImageBytes;
                        updateCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Logo enregistré avec succès dans la base de données.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("Erreur SQLite : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ExternalException)
            {
                MessageBox.Show("Impossible de sauvegarder l'image : elle est peut-être utilisée ailleurs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Une erreur inattendue est survenue : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (HasUnsavedChanges())
            {
                erreur();
            }
            else
            {
                MessageBox.Show("Aucune modification détectée.");
            }
        }

        private void ParamettreForm_Load(object sender, EventArgs e)
        {
            LoadFirstRecord();
        }

        private void guna2CirclePictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
