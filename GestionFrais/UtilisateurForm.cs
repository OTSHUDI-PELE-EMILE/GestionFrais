using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionFrais
{
    public partial class UtilisateurForm : Form
    {

        string connectionString = "Data Source=" + Path.Combine(Application.StartupPath, "Perception_Frais.db") + ";Version=3;";

        public UtilisateurForm()
        {
            InitializeComponent();
            LoadUserData();
            lblRecherche.KeyPress += TextBox_KeyPress;


            LoadRoles();
        }
        public void LoadUserData()
        {
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT Iduser, Nom, PostNom, Prenom, Email, Contact, Adresse, Role FROM utilisateur";
                    SQLiteDataAdapter da = new SQLiteDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Ajouter une colonne Numéro si elle n'existe pas déjà
                    if (!dt.Columns.Contains("Numéro"))
                    {
                        dt.Columns.Add("Numéro", typeof(int));
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            dt.Rows[i]["Numéro"] = i + 1; // Numérotation à partir de 1
                        }
                    }

                    // Masquer la colonne Iduser
                    if (AfficherUser.Columns.Contains("Iduser"))
                    {
                        AfficherUser.Columns["Iduser"].Visible = false;
                    }

                    // Ajouter une colonne de bouton de suppression si elle n'existe pas déjà
                    if (!AfficherUser.Columns.Contains("Supprimer"))
                    {
                        DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn();
                        btnColumn.Name = "Supprimer";
                        btnColumn.HeaderText = "Supprimer";
                        btnColumn.Text = "Supprimer";
                        btnColumn.UseColumnTextForButtonValue = true;
                        AfficherUser.Columns.Add(btnColumn);
                    }

                    // Lier les données au DataGridView
                    AfficherUser.DataSource = dt;

                    // Appliquer les styles
                    AfficherUser.DefaultCellStyle.Font = new Font("Times New Roman", 12, FontStyle.Regular);
                    AfficherUser.DefaultCellStyle.ForeColor = Color.Gray;
                    AfficherUser.DefaultCellStyle.BackColor = Color.White;
                    AfficherUser.DefaultCellStyle.Padding = new Padding(5);
                    AfficherUser.ColumnHeadersDefaultCellStyle.BackColor = Color.Gray;
                    AfficherUser.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    AfficherUser.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 12, FontStyle.Bold);
                    AfficherUser.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 10, 5, 10);
                    AfficherUser.RowTemplate.Height = 40;
                    AfficherUser.DefaultCellStyle.SelectionBackColor = Color.Gray;
                    AfficherUser.DefaultCellStyle.SelectionForeColor = Color.White;
                    AfficherUser.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
                    AfficherUser.ColumnHeadersHeight = 50;

                    // Placer la colonne Numéro en première position
                    AfficherUser.Columns["Numéro"].DisplayIndex = 0;

                    // Placer la colonne Supprimer en dernière position
                    AfficherUser.Columns["Supprimer"].DisplayIndex = AfficherUser.Columns.Count - 1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors du chargement des données : " + ex.Message);
                }
            }
        }
        private void AppliquerFormatEtColonnes(DataTable dt)
        {
            // Ajouter la colonne Numéro si absente
            if (!dt.Columns.Contains("Numéro"))
            {
                dt.Columns.Add("Numéro", typeof(int));
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i]["Numéro"] = i + 1;
                }
            }

            // Affecter à la grille
            AfficherUser.DataSource = dt;

            // Masquer les colonnes
            AfficherUser.Columns["Iduser"].Visible = false;

            // Ajouter la colonne Supprimer si elle n'existe pas
            if (!AfficherUser.Columns.Contains("Supprimer"))
            {
                DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn();
                btnColumn.Name = "Supprimer";
                btnColumn.HeaderText = "Supprimer";
                btnColumn.Text = "Supprimer";
                btnColumn.UseColumnTextForButtonValue = true;
                AfficherUser.Columns.Add(btnColumn);
            }

            // Remettre l'ordre
            AfficherUser.Columns["Numéro"].DisplayIndex = 1;
            AfficherUser.Columns["Supprimer"].DisplayIndex = AfficherUser.Columns.Count - 1;

            // Styles
            // Appliquer les styles
            AfficherUser.DefaultCellStyle.Font = new Font("Times New Roman", 12, FontStyle.Regular);
            AfficherUser.DefaultCellStyle.ForeColor = Color.Gray;
            AfficherUser.DefaultCellStyle.BackColor = Color.White;
            AfficherUser.DefaultCellStyle.Padding = new Padding(5);
            AfficherUser.ColumnHeadersDefaultCellStyle.BackColor = Color.Gray;
            AfficherUser.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            AfficherUser.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 12, FontStyle.Bold);
            AfficherUser.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 10, 5, 10);
            AfficherUser.RowTemplate.Height = 40;
            AfficherUser.DefaultCellStyle.SelectionBackColor = Color.Gray;
            AfficherUser.DefaultCellStyle.SelectionForeColor = Color.White;
            AfficherUser.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            AfficherUser.ColumnHeadersHeight = 50;
        }


        private void DeleteUser(int userId)
        {
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                try
                {
                    // Ouvrir la connexion
                    con.Open();

                    // Vérifier le rôle de l'utilisateur avant de supprimer
                    string roleCheckQuery = "SELECT Role FROM utilisateur WHERE Iduser = @Iduser";
                    using (SQLiteCommand roleCheckCmd = new SQLiteCommand(roleCheckQuery, con))
                    {
                        roleCheckCmd.Parameters.AddWithValue("@Iduser", userId);
                        string role = roleCheckCmd.ExecuteScalar()?.ToString();

                        // Si le rôle est "Administrateur", afficher un message et quitter la méthode
                        if (role == "Administrateur")
                        {
                            MessageBox.Show("Désolé, vous ne pouvez pas supprimer l'administrateur.", "Suppression interdite", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Requête SQL pour supprimer l'utilisateur
                    string deleteQuery = "DELETE FROM utilisateur WHERE Iduser = @Iduser";

                    // Créer une commande SQL
                    using (SQLiteCommand deleteCmd = new SQLiteCommand(deleteQuery, con))
                    {
                        // Ajouter le paramètre de l'ID de l'utilisateur
                        deleteCmd.Parameters.AddWithValue("@Iduser", userId);

                        // Exécuter la commande
                        deleteCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Utilisateur supprimé avec succès !");
                }
                catch (Exception ex)
                {
                    // Afficher un message d'erreur en cas de problème
                    MessageBox.Show("Erreur lors de la suppression : " + ex.Message);
                }
            }
        }
        private void LoadRoles()
        {
            if (textReserch == null) return; // Vérification de sécurité

            // Vider les éléments existants pour éviter les doublons
            textReserch.Items.Clear();

            // Ajouter d'abord un élément par défaut (optionnel)
            textReserch.Items.Add("Tous les rôles"); // Ou string.Empty si vous préférez

            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT DISTINCT Role FROM utilisateur WHERE Role IS NOT NULL AND Role <> ''";

                    using (SQLiteCommand cmd = new SQLiteCommand(query, con))
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string role = reader["Role"].ToString();
                            if (!string.IsNullOrEmpty(role) && !textReserch.Items.Contains(role))
                            {
                                textReserch.Items.Add(role);
                            }
                        }
                    }

                    // Sélectionner l'élément par défaut
                    textReserch.SelectedIndex = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors du chargement des rôles : " + ex.Message);
                }
            }
        }
        private void rechercher()
        {
            // Vérifier si le champ de recherche n'est pas vide
            if (!string.IsNullOrWhiteSpace(lblRecherche.Text))
            {
                // Charger les données en fonction du nom ou du postnom saisi
                LoadUserData(lblRecherche.Text.Trim());
            }
            else
            {
                // Si le champ est vide, charger toutes les données
                LoadUserData();
            }
        }
        private void LoadUserData(string searchQuery = "", string role = "")
        {
            using (SQLiteConnection con = new SQLiteConnection(connectionString))
            {
                try
                {
                    con.Open();
                    string query = "SELECT Iduser, Nom, PostNom, Prenom, Email, Contact, Adresse, Role FROM utilisateur";

                    if (!string.IsNullOrWhiteSpace(searchQuery))
                    {
                        query += " WHERE Nom LIKE @SearchQuery OR PostNom LIKE @SearchQuery";
                    }

                    if (!string.IsNullOrWhiteSpace(role))
                    {
                        query += string.IsNullOrWhiteSpace(searchQuery) ? " WHERE" : " AND";
                        query += " Role = @Role";
                    }

                    SQLiteDataAdapter da = new SQLiteDataAdapter(query, con);

                    if (!string.IsNullOrWhiteSpace(searchQuery))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@SearchQuery", "%" + searchQuery + "%");
                    }

                    if (!string.IsNullOrWhiteSpace(role))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@Role", role);
                    }

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    AfficherUser.DataSource = dt;
                    AppliquerFormatEtColonnes(dt);
                    // (The rest of your existing styling code goes here...)
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors du chargement des données : " + ex.Message);
                }
            }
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

        private void AfficherUser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == AfficherUser.Columns["Supprimer"].Index)
            {
                int userId = Convert.ToInt32(AfficherUser.Rows[e.RowIndex].Cells["Iduser"].Value);

                DialogResult result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer cet utilisateur ?", "Confirmation de suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    DeleteUser(userId);
                    LoadUserData();
                }
            }
        }

        private void textReserch_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (textReserch.SelectedIndex <= 0) // Si "Tous les rôles" ou vide est sélectionné
            {
                LoadUserData(lblRecherche.Text.Trim(), "");
            }
            else
            {
                string selectedRole = textReserch.SelectedItem.ToString();
                LoadUserData(lblRecherche.Text.Trim(), selectedRole);
            }
        }

        private void AfficherUser_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // Vérifier si la ligne est valide (éviter les en-têtes ou une ligne vide)
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    // Récupérer l'ID de l'utilisateur de la ligne sélectionnée
                    int userId = Convert.ToInt32(AfficherUser.Rows[e.RowIndex].Cells["Iduser"].Value);

                    // Récupérer d'autres informations de la ligne sélectionnée si nécessaire
                    string nom = AfficherUser.Rows[e.RowIndex].Cells["Nom"].Value.ToString();
                    string postNom = AfficherUser.Rows[e.RowIndex].Cells["PostNom"].Value.ToString();
                    string prenom = AfficherUser.Rows[e.RowIndex].Cells["Prenom"].Value.ToString();
                    string email = AfficherUser.Rows[e.RowIndex].Cells["Email"].Value.ToString();
                    string contact = AfficherUser.Rows[e.RowIndex].Cells["Contact"].Value.ToString();
                    string adresse = AfficherUser.Rows[e.RowIndex].Cells["Adresse"].Value.ToString();
                    string role = AfficherUser.Rows[e.RowIndex].Cells["Role"].Value.ToString();

                    // Créer une instance du formulaire de modification
                    //ModifierForm modUserForm = new ModifierForm();

                    //// Passer les informations au formulaire de modification
                    //modUserForm.SetUserData(userId, nom, postNom, prenom, email, contact, adresse, role);

                    //// Ouvrir le formulaire de modification en mode modal
                    //modUserForm.ShowDialog();

                    // Recharger les données du DataGridView après la modification
                    LoadUserData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Une erreur est survenue lors de la tentative de modification de l'utilisateur.\n\n" +
                    $"Détail de l'erreur : {ex.Message}\n\n" +
                    $"Code erreur : ERR_MOD_USER_001",
                    "Erreur critique",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void lblRecherche_TextChanged(object sender, EventArgs e)
        {
            rechercher();
        }

        private void UtilisateurForm_Load(object sender, EventArgs e)
        {
            LoadUserData();
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {

            lblRecherche.Clear();
            textReserch.SelectedIndex = -1;
            AjouterUserForm parentForm = new AjouterUserForm(this);
            parentForm.ShowDialog();
        }
    }
}
