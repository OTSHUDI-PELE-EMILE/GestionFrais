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
    public partial class TrancheForm : Form
    {
        private SQLiteConnection connection;
        private SQLiteDataReader reader;
        private int currentId = 0;
        private bool isEditing = false;
        private List<int> recordIds = new List<int>();
        private int currentIndex = -1;
        public TrancheForm()
        {
            InitializeComponent();
            InitializeDatabaseConnection();
            LoadFirstRecord();
            SetControlsState(false);
          
        }
        private void InitializeDatabaseConnection()
        {
            string dbFilePath = "Perception_Frais.db";
            string connectionString = $"Data Source={dbFilePath};Version=3;";
            connection = new SQLiteConnection(connectionString);

            try
            {
                connection.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur de connexion à la base de données: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }
        private void DisplayCurrentRecord()
        {
            if (reader != null && reader.HasRows)
            {
                currentId = Convert.ToInt32(reader["IdPerception"]);
                txtMontant.Text = reader["Montant"].ToString();
                txtTranche.Text = reader["Tranche"].ToString();
            }
        }
        private void LoadFirstRecord()
        {
            try
            {
                // Charger tous les IDs d'abord
                string sqlIds = "SELECT IdPerception FROM Somme ORDER BY IdPerception";
                using (SQLiteCommand cmd = new SQLiteCommand(sqlIds, connection))
                {
                    recordIds.Clear();
                    using (SQLiteDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            recordIds.Add(rdr.GetInt32(0));
                        }
                    }
                }

                if (recordIds.Count > 0)
                {
                    currentIndex = 0;
                    LoadCurrentRecord();
                }
                else
                {
                    MessageBox.Show("Aucun enregistrement trouvé dans la table Somme.",
                                  "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SetControlsState(true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des données: {ex.Message}",
                              "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadCurrentRecord()
        {
            if (currentIndex < 0 || currentIndex >= recordIds.Count) return;

            string sql = "SELECT * FROM Somme WHERE IdPerception = @Id";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Id", recordIds[currentIndex]);
                using (SQLiteDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        currentId = rdr.GetInt32(0);
                        txtMontant.Text = rdr["Montant"].ToString();
                        txtTranche.Text = rdr["Tranche"].ToString();
                    }
                }
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            isEditing = !isEditing;
            SetControlsState(isEditing);

            if (isEditing)
            {
                btnSave.Text = "Enregistrer";
            }
            else
            {
                // Valider les entrées avant enregistrement
                if (!decimal.TryParse(txtMontant.Text, out decimal montant))
                {
                    MessageBox.Show("Veuillez entrer un montant valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMontant.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTranche.Text))
                {
                    MessageBox.Show("Veuillez entrer une tranche valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtTranche.Focus();
                    return;
                }

                // Mettre à jour la base de données
                string sql = "UPDATE Somme SET Montant = @Montant, Tranche = @Tranche WHERE IdPerception = @Id";
                SQLiteCommand command = new SQLiteCommand(sql, connection);
                command.Parameters.AddWithValue("@Montant", montant);
                command.Parameters.AddWithValue("@Tranche", txtTranche.Text);
                command.Parameters.AddWithValue("@Id", currentId);

                try
                {
                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Enregistrement mis à jour avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnSave.Text = "Modifier";
                    }
                    else
                    {
                        MessageBox.Show("Aucun enregistrement n'a été mis à jour.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de la mise à jour: {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        

        private void btnRetour_Click(object sender, EventArgs e)
        {
            if (recordIds.Count == 0) return;

            currentIndex = (currentIndex - 1 + recordIds.Count) % recordIds.Count; // Boucle à l'infini
            LoadCurrentRecord();
        }
        private void SetControlsState(bool enabled)
        {
            txtMontant.Enabled = enabled;
            txtTranche.Enabled = enabled;
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (recordIds.Count == 0) return;

            currentIndex = (currentIndex + 1) % recordIds.Count; // Boucle à l'infini
            LoadCurrentRecord();
        }

        private void txtMontant_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Autoriser uniquement les chiffres, la virgule et la touche de retour
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != ','))
            {
                e.Handled = true;
            }

            // Autoriser seulement une virgule
            if ((e.KeyChar == ',') && ((sender as TextBox).Text.IndexOf(',') > -1))
            {
                e.Handled = true;
            }
        }
        public void InsererTranchesDeBase()
        {
            string connectionString = "Data Source=Perception_Frais.db;Version=3;";

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Vérifier d'abord si les tranches existent déjà
                    string checkSql = "SELECT COUNT(*) FROM Somme WHERE Tranche IN ('1ère Tranche', '2ème Tranche')";
                    using (SQLiteCommand checkCmd = new SQLiteCommand(checkSql, conn))
                    {
                        int existingCount = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (existingCount >= 2)
                        {
                            MessageBox.Show("Les tranches existent déjà dans la base de données.");
                            return;
                        }
                    }

                    // Utiliser une transaction pour garantir que les deux insertions réussissent
                    using (SQLiteTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string insertSql = "INSERT INTO Somme (Montant, Tranche) VALUES (@Montant, @Tranche)";

                            // 1ère tranche
                            using (SQLiteCommand cmd = new SQLiteCommand(insertSql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Montant", 50.00); // Montant exemple
                                cmd.Parameters.AddWithValue("@Tranche", "1ère Tranche");
                                cmd.ExecuteNonQuery();
                            }

                            // 2ème tranche
                            using (SQLiteCommand cmd = new SQLiteCommand(insertSql, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@Montant", 50.00); // Montant exemple
                                cmd.Parameters.AddWithValue("@Tranche", "2ème Tranche");
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            MessageBox.Show("Les deux tranches ont été insérées avec succès !");
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show($"Erreur lors de l'insertion : {ex.Message}");
                        }
                    }
                }
                catch (SQLiteException ex)
                {
                    MessageBox.Show($"Erreur de connexion : {ex.Message}");
                }
                finally
                {
                    if (conn.State == ConnectionState.Open)
                        conn.Close();
                }
            }
        }
        private void TrancheForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (reader != null) reader.Close();
            if (connection != null && connection.State == ConnectionState.Open) connection.Close();
        }

        private void guna2CirclePictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEffacer_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    
    
}
