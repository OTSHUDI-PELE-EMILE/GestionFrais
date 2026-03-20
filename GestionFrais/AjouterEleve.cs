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
    public partial class AjouterEleve : Form
    {
        private readonly string connectionString = "Data Source=Perception_Frais.db";
        private ElèveForm _parentForm;
        public AjouterEleve()
        {
            InitializeComponent();
            txtCode.Visible = true; // Masquer le champ code
            btnSave.Enabled = false; // Désactiver le bouton au départ
        }
        public AjouterEleve(ElèveForm paretForm)
        {
            InitializeComponent();
            _parentForm = paretForm;
        }
        private void AjouterEleve_Load(object sender, EventArgs e)
        {
            ChargerCombobox();
            VerifierConditions();
        }
        private void ChargerCombobox()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    // Charger les classes
                    string queryClasses = "SELECT IdClasse, Nom FROM Classe ORDER BY Nom";
                    using (var command = new SQLiteCommand(queryClasses, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        txtClasse.Items.Clear();
                        while (reader.Read())
                        {
                            txtClasse.Items.Add(new ComboboxItem
                            {
                                Text = reader["Nom"].ToString(),
                                Value = reader["IdClasse"]
                            });
                        }
                    }

                    // Charger les options
                    string queryOptions = "SELECT IdOption, Nom FROM [Option] ORDER BY Nom";
                    using (var command = new SQLiteCommand(queryOptions, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        txtOption.Items.Clear();
                        while (reader.Read())
                        {
                            txtOption.Items.Add(new ComboboxItem
                            {
                                Text = reader["Nom"].ToString(),
                                Value = reader["IdOption"]
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des données: {ex.Message}", "Erreur",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void VerifierConditions()
        {
            bool conditionsRemplies = !string.IsNullOrWhiteSpace(txtNom.Text) &&
                                    txtClasse.SelectedItem != null &&
                                    txtOption.SelectedItem != null;

            btnSave.Enabled = conditionsRemplies;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (EleveExisteDeja())
            {
                MessageBox.Show("Un élève avec ce nom, cette classe et cette option existe déjà.", "Doublon détecté",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string codeEleve = GenererCodeEleve();

                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Eleve 
                                  (Nom, CodeEleve, ClasseId, OptionId) 
                                  VALUES 
                                  (@Nom, @CodeEleve, @ClasseId, @OptionId)";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Nom", txtNom.Text.Trim());
                        command.Parameters.AddWithValue("@CodeEleve", codeEleve);
                        command.Parameters.AddWithValue("@ClasseId", ((ComboboxItem)txtClasse.SelectedItem).Value);
                        command.Parameters.AddWithValue("@OptionId", ((ComboboxItem)txtOption.SelectedItem).Value);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Élève ajouté avec succès!", "Succès",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                _parentForm.ChargerElèves();
                vider();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'ajout: {ex.Message}", "Erreur",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void vider()
        {
            txtNom.Clear();
            txtCode.Clear();
            // Pour les ComboBox (sélection vide)
            txtClasse.SelectedIndex = -1;  // Correct avec le signe = et la valeur -1
            txtOption.SelectedIndex = -1;  // Correct avec le signe = et la valeur -1

        }
        private bool EleveExisteDeja()
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT COUNT(*) FROM Eleve 
                                   WHERE Nom = @Nom COLLATE NOCASE
                                   AND ClasseId = @ClasseId
                                   AND OptionId = @OptionId";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Nom", txtNom.Text.Trim());
                        command.Parameters.AddWithValue("@ClasseId", ((ComboboxItem)txtClasse.SelectedItem).Value);
                        command.Parameters.AddWithValue("@OptionId", ((ComboboxItem)txtOption.SelectedItem).Value);

                        long count = (long)command.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        private string GenererCodeEleve()
        {
            string nom = txtNom.Text.Trim();
            string prefixeNom = nom.Length >= 2 ? nom.Substring(0, 2).ToUpper() : nom.ToUpper();

            string option = ((ComboboxItem)txtOption.SelectedItem).Text;
            string prefixeOption = option.Length >= 2 ? option.Substring(0, 2).ToUpper() : option.ToUpper();

            // Générer 3 chiffres uniques
            string suffixeNumerique = GenererSuffixeNumeriqueUnique(prefixeNom + prefixeOption);

            return prefixeNom + prefixeOption + suffixeNumerique;
        }

        private string GenererSuffixeNumeriqueUnique(string prefixe)
        {
            Random random = new Random();
            string suffixe;
            bool existeDeja;

            do
            {
                suffixe = random.Next(100, 1000).ToString(); // Génère un nombre entre 100 et 999
                existeDeja = CodeEleveExisteDeja(prefixe + suffixe);
            } while (existeDeja);

            return suffixe;
        }

        private bool CodeEleveExisteDeja(string code)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Eleve WHERE CodeEleve = @CodeEleve";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CodeEleve", code);
                    long count = (long)command.ExecuteScalar();
                    return count > 0;
                }
            }
        }
        private class ComboboxItem
        {
            public object Value { get; set; }
            public string Text { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }
        private void guna2CirclePictureBox2_Click(object sender, EventArgs e)
        {
            _parentForm.ChargerElèves();
            this.Close();// Ferme le formulaire actuel
        }

        private void txtNom_TextChanged(object sender, EventArgs e)
        {
            VerifierConditions();
        }

        private void txtClasse_SelectedIndexChanged(object sender, EventArgs e)
        {
            VerifierConditions();
        }

        private void txtOption_SelectedIndexChanged(object sender, EventArgs e)
        {
            VerifierConditions();
        }

        private void btnEffacer_Click(object sender, EventArgs e)
        {
            vider();
        }
    }
}
