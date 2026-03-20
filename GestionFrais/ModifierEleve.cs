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
    public partial class ModifierEleve : Form
    {
        private readonly string connectionString = "Data Source=Perception_Frais.db";
        private readonly ElèveForm _parentForm;
        private readonly int _idEleve;

        public ModifierEleve(ElèveForm parentForm, int idEleve, string nom, string code, string classe, string option)
        {
            InitializeComponent();
            _parentForm = parentForm;
            _idEleve = idEleve;

            // Initialiser les champs avec les valeurs existantes
            txtNom.Text = nom;
            txtCode.Text = code;
            txtCode.Enabled = false; // Le code est non modifiable

            ChargerCombobox(classe, option);
        }
        private void ChargerCombobox(string classeSelectionnee, string optionSelectionnee)
        {
            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    // Charger les classes (noms complets)
                    txtClasse.Items.Clear();
                    string queryClasses = "SELECT IdClasse, Nom FROM Classe ORDER BY Nom";
                    using (var cmd = new SQLiteCommand(queryClasses, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new ComboboxItem
                            {
                                Text = reader["Nom"].ToString(),
                                Value = reader["IdClasse"]
                            };
                            txtClasse.Items.Add(item);

                            // Comparaison insensible à la casse et aux espaces
                            if (reader["Nom"].ToString().Trim().Equals(classeSelectionnee.Trim(), StringComparison.OrdinalIgnoreCase))
                            {
                                txtClasse.SelectedItem = item;
                            }
                        }
                    }

                    // Charger les options (noms complets)
                    txtOption.Items.Clear();
                    string queryOptions = "SELECT IdOption, Nom FROM [Option] ORDER BY Nom";
                    using (var cmd = new SQLiteCommand(queryOptions, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new ComboboxItem
                            {
                                Text = reader["Nom"].ToString(),
                                Value = reader["IdOption"]
                            };
                            txtOption.Items.Add(item);

                            // Comparaison insensible à la casse et aux espaces
                            if (reader["Nom"].ToString().Trim().Equals(optionSelectionnee.Trim(), StringComparison.OrdinalIgnoreCase))
                            {
                                txtOption.SelectedItem = item;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement: {ex.Message}", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                txtClasse.SelectedItem == null ||
                txtOption.SelectedItem == null)
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires", "Champs manquants",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Eleve 
                                    SET Nom = @Nom,
                                        ClasseId = @ClasseId,
                                        OptionId = @OptionId
                                    WHERE Id = @Id";

                    using (var command = new SQLiteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Nom", txtNom.Text.Trim());
                        command.Parameters.AddWithValue("@ClasseId", ((ComboboxItem)txtClasse.SelectedItem).Value);
                        command.Parameters.AddWithValue("@OptionId", ((ComboboxItem)txtOption.SelectedItem).Value);
                        command.Parameters.AddWithValue("@Id", _idEleve);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Élève modifié avec succès!", "Succès",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            _parentForm.ChargerElèves();
                            this.Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la modification: {ex.Message}", "Erreur",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnEffacer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void guna2CirclePictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}