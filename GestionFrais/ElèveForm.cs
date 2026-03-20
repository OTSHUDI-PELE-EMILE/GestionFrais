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
    public partial class ElèveForm : Form
    {
        private SQLiteConnection connection;
        private string connectionString = "Data Source=Perception_Frais.db;Version=3;";
        public ElèveForm()
        {
            InitializeComponent();
            ConfigurerStyleDataGridView();
            ChargerOptions();
           
        }
        private void ConfigurerStyleDataGridView()
        {
            // Configuration de base
            AfficherElève.AutoGenerateColumns = false;
            AfficherElève.AllowUserToAddRows = false;
            AfficherElève.AllowUserToDeleteRows = false;
            AfficherElève.ReadOnly = true;
            AfficherElève.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            AfficherElève.MultiSelect = false;
            AfficherElève.RowHeadersVisible = false;
            AfficherElève.BackgroundColor = Color.White;
            AfficherElève.BorderStyle = BorderStyle.Fixed3D;
            AfficherElève.EnableHeadersVisualStyles = false;

            // Style général
            AfficherElève.DefaultCellStyle.Font = new Font("Segoe UI", 12);
            AfficherElève.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            // Couleurs alternées pour les lignes
            AfficherElève.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
            AfficherElève.RowsDefaultCellStyle.BackColor = Color.White;

            // Style des cellules
            AfficherElève.DefaultCellStyle.SelectionBackColor = Color.Gray;
            AfficherElève.DefaultCellStyle.SelectionForeColor = Color.Black;
            AfficherElève.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

            // Style des en-têtes de colonnes
            AfficherElève.ColumnHeadersDefaultCellStyle.BackColor = Color.Gray;
            AfficherElève.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            AfficherElève.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            AfficherElève.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            AfficherElève.ColumnHeadersHeight = 35;

            // Bordures visibles
            AfficherElève.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            AfficherElève.GridColor = Color.LightGray;

            // Configuration des colonnes
            CreateColumns();
        }

        private void CreateColumns()
        {
           AfficherElève.Columns.Clear();

            // Colonne ID (cachée mais nécessaire pour les opérations)
            // Colonne ID (cachée mais nécessaire pour les opérations)
            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.Name = "Id";
            colId.DataPropertyName = "Id";
            colId.Visible = false; // Colonne invisible mais présente dans le DataGridView
            AfficherElève.Columns.Add(colId);
            // Colonne N°
            DataGridViewTextBoxColumn colNum = new DataGridViewTextBoxColumn();
            colNum.Name = "Numero";
            colNum.HeaderText = "N°";
            colNum.Width = 50;
            colNum.ReadOnly = true;
            AfficherElève.Columns.Add(colNum);

            // Colonne Code Elève
            DataGridViewTextBoxColumn colCode = new DataGridViewTextBoxColumn();
            colCode.Name = "Code";
            colCode.HeaderText = "Code Elève";
            colCode.Width = 100;
            colCode.DataPropertyName = "CodeEleve";
            AfficherElève.Columns.Add(colCode);

            // Colonne Nom
            DataGridViewTextBoxColumn colNom = new DataGridViewTextBoxColumn();
            colNom.Name = "Nom";
            colNom.HeaderText = "Nom";
            colNom.Width = 200;
            colNom.DataPropertyName = "Nom";
            AfficherElève.Columns.Add(colNom);

            // Colonne Classe
            DataGridViewTextBoxColumn colClasse = new DataGridViewTextBoxColumn();
            colClasse.Name = "Classe";
            colClasse.HeaderText = "Classe";
            colClasse.Width = 100;
            colClasse.DataPropertyName = "Classe";
            AfficherElève.Columns.Add(colClasse);

            // Colonne Option
            DataGridViewTextBoxColumn colOption = new DataGridViewTextBoxColumn();
            colOption.Name = "Option";
            colOption.HeaderText = "Option";
            colOption.Width = 150;
            colOption.DataPropertyName = "Option";
            AfficherElève.Columns.Add(colOption);

            // Colonne Bouton Supprimer
            DataGridViewButtonColumn colSupprimer = new DataGridViewButtonColumn();
            colSupprimer.Name = "Supprimer";
            colSupprimer.HeaderText = "Action";
            colSupprimer.Text = "Supprimer";
            colSupprimer.UseColumnTextForButtonValue = true;
            colSupprimer.Width = 100;
            AfficherElève.Columns.Add(colSupprimer);
        }

        private void ChargerOptions()
        {
            try
            {
                using (connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT Abreviation FROM Option ORDER BY Abreviation";
                    SQLiteCommand cmd = new SQLiteCommand(query, connection);
                    SQLiteDataReader reader = cmd.ExecuteReader();

                    textReserch.Items.Clear();
                    textReserch.Items.Add("Toutes les options");

                    while (reader.Read())
                    {
                        textReserch.Items.Add(reader["Abreviation"].ToString());
                    }

                    textReserch.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des options: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void ChargerElèves(string filtreNom = "", string filtreOption = "")
        {
            try
            {
                using (connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                SELECT 
                    e.Id,
                    e.CodeEleve,
                    e.Nom,
                    c.Abreviation AS Classe,
                    o.Abreviation AS Option
                FROM 
                    Eleve e
                    JOIN Classe c ON e.ClasseId = c.IdClasse
                    JOIN Option o ON e.OptionId = o.IdOption
                WHERE 
                    e.Nom LIKE @filtreNom AND
                    (o.Abreviation = @filtreOption OR @filtreOption = '')
                ORDER BY e.Nom";

                    SQLiteCommand cmd = new SQLiteCommand(query, connection);
                    cmd.Parameters.AddWithValue("@filtreNom", "%" + filtreNom + "%");
                    cmd.Parameters.AddWithValue("@filtreOption", filtreOption == "Toutes les options" ? "" : filtreOption);

                    SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    AfficherElève.DataSource = dt;

                    // Ajouter les numéros de ligne
                    for (int i = 0; i < AfficherElève.Rows.Count; i++)
                    {
                        AfficherElève.Rows[i].Cells["Numero"].Value = (i + 1).ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des élèves: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            string filtreNom = txtRecherche.Text.Trim();
            string filtreOption = textReserch.SelectedItem?.ToString() ?? "Toutes les options";
            ChargerElèves(filtreNom, filtreOption);
        }

        private void textReserch_SelectedIndexChanged(object sender, EventArgs e)
        {
            string filtreNom = txtRecherche.Text.Trim();
            string filtreOption = textReserch.SelectedItem?.ToString() ?? "Toutes les options";
            ChargerElèves(filtreNom, filtreOption);
        }

        private void AfficherElève_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void AfficherElève_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == AfficherElève.Columns["Supprimer"].Index)
            {
                // On récupère maintenant l'Id depuis la colonne cachée
                int idEleve = Convert.ToInt32(AfficherElève.Rows[e.RowIndex].Cells["Id"].Value);
                string nomEleve = AfficherElève.Rows[e.RowIndex].Cells["Nom"].Value.ToString();

                DialogResult result = MessageBox.Show($"Voulez-vous vraiment supprimer l'élève {nomEleve} ?",
                                                   "Confirmation",
                                                   MessageBoxButtons.YesNo,
                                                   MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    SupprimerEleve(idEleve, nomEleve);
                }
            }
        }
        private void SupprimerEleve(int idEleve, string nomEleve)
        {
            try
            {
                using (connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    // Vérifier si l'élève a des paiements
                    string checkQuery = "SELECT COUNT(*) FROM Perception WHERE EleveId = @idEleve";
                    SQLiteCommand checkCmd = new SQLiteCommand(checkQuery, connection);
                    checkCmd.Parameters.AddWithValue("@idEleve", idEleve);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show($"Impossible de supprimer l'élève {nomEleve} car il a déjà des paiements enregistrés.", "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Supprimer l'élève
                    string deleteQuery = "DELETE FROM Eleve WHERE Id = @idEleve";
                    SQLiteCommand deleteCmd = new SQLiteCommand(deleteQuery, connection);
                    deleteCmd.Parameters.AddWithValue("@idEleve", idEleve);
                    int rowsAffected = deleteCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show($"L'élève {nomEleve} a été supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ChargerElèves(txtRecherche.Text.Trim(), textReserch.SelectedItem?.ToString() ?? "Toutes les options");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la suppression de l'élève: " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            txtRecherche.Clear();
            textReserch.SelectedIndex = -1;
            AjouterEleve parentForm = new AjouterEleve(this);
            parentForm.ShowDialog();
        }

        private void ElèveForm_Load(object sender, EventArgs e)
        {
            ConfigurerStyleDataGridView();
            ChargerElèves();
        }

        private void guna2Panel1_DoubleClick(object sender, EventArgs e)
        {

        }

        private void AfficherElève_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex != AfficherElève.Columns["Supprimer"].Index)
            {
                // Récupérer l'ID de l'élève
                int idEleve = Convert.ToInt32(AfficherElève.Rows[e.RowIndex].Cells["Id"].Value);

                // Récupérer les autres données
                string nomEleve = AfficherElève.Rows[e.RowIndex].Cells["Nom"].Value.ToString();
                string codeEleve = AfficherElève.Rows[e.RowIndex].Cells["Code"].Value.ToString();

                // Charger les noms COMPLETS depuis la base de données
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    // Récupérer le nom complet de la classe
                    string classeAbrev = AfficherElève.Rows[e.RowIndex].Cells["Classe"].Value.ToString();
                    string classeNom = GetNomCompletFromAbreviation(conn, "Classe", classeAbrev);

                    // Récupérer le nom complet de l'option
                    string optionAbrev = AfficherElève.Rows[e.RowIndex].Cells["Option"].Value.ToString();
                    string optionNom = GetNomCompletFromAbreviation(conn, "Option", optionAbrev);

                    // Ouvrir le formulaire de modification
                    ModifierEleve formModification = new ModifierEleve(this, idEleve, nomEleve, codeEleve, classeNom, optionNom);
                    formModification.ShowDialog();
                }
            }
        }
        private string GetNomCompletFromAbreviation(SQLiteConnection conn, string table, string abreviation)
        {
            string query = $"SELECT Nom FROM {table} WHERE Abreviation = @abrev";
            using (var cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@abrev", abreviation);
                return cmd.ExecuteScalar()?.ToString() ?? abreviation;
            }
        }
    }
    
}
