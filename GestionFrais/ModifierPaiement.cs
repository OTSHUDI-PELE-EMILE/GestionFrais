using GestionFrais.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionFrais
{
    public partial class ModifierPaiement : Form
    {
        private string connectionString = @"Data Source=Perception_Frais.db;Version=3;";
        private List<Eleve> eleves = new List<Eleve>();
        private List<Tranche> tranches = new List<Tranche>();
        private int paiementId;
        private int eleveId;
        public ModifierPaiement(int idPaiement)
        {
            InitializeComponent();
            paiementId = idPaiement;
            ChargerDonneesInitiales();
            ChargerInfosPaiement();
            ConfigurerChamps();
        }

        private void ChargerDonneesInitiales()
        {
            ChargerEleves();
            ChargerTranches();
        }
        private void ChargerEleves()
        {
            try
            {
                eleves.Clear();
                txtEleve.AutoCompleteCustomSource?.Clear();

                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    const string query = @"SELECT e.Id, e.CodeEleve, e.Nom, c.Nom as Classe, o.Nom as Option 
                                        FROM Eleve e
                                        JOIN Classe c ON e.ClasseId = c.IdClasse
                                        JOIN [Option] o ON e.OptionId = o.IdOption
                                        ORDER BY e.Nom";

                    using (var cmd = new SQLiteCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        var autoCompleteSource = new AutoCompleteStringCollection();

                        while (reader.Read())
                        {
                            var eleve = new Eleve
                            {
                                Id = reader.GetInt32(0),
                                CodeEleve = reader.GetString(1),
                                Nom = reader.GetString(2),
                                Classe = reader.GetString(3),
                                Option = reader.GetString(4)
                            };

                            eleves.Add(eleve);
                            autoCompleteSource.Add(eleve.Nom);
                        }

                        txtEleve.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                        txtEleve.AutoCompleteSource = AutoCompleteSource.CustomSource;
                        txtEleve.AutoCompleteCustomSource = autoCompleteSource;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des élèves: {ex.Message}");
            }
        }

        private void ChargerTranches()
        {
            try
            {
                tranches.Clear();
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    const string query = "SELECT IdPerception, Montant, Tranche FROM Somme ORDER BY IdPerception";

                    using (var cmd = new SQLiteCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tranches.Add(new Tranche
                            {
                                Id = reader.GetInt32(0),
                                Montant = reader.GetDecimal(1),
                                Nom = reader.GetString(2)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des tranches: {ex.Message}");
            }
        }

        private void ConfigurerChamps()
        {
            txtClasse.Enabled = false;
            txtOption.Enabled = false;
            txtTranche.Enabled = false;
            txtMontant.KeyPress += txtMontant_KeyPress;
        }


        private void guna2CirclePictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (!ValiderFormulaire()) return;

            var confirmation = MessageBox.Show("Confirmez-vous la modification de ce paiement?",
                                            "Confirmation",
                                            MessageBoxButtons.YesNo,
                                            MessageBoxIcon.Question);

            if (confirmation == DialogResult.Yes)
            {
                ModifierPaiementEnBase();
            }
        }

        private void txtMontant_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Autoriser chiffres, contrôle, point et virgule
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Remplacer le point par une virgule
            if (e.KeyChar == '.')
            {
                e.KeyChar = ',';
            }

            // Une seule virgule autorisée
            if ((e.KeyChar == ',') && ((sender as TextBox).Text.IndexOf(',') > -1))
            {
                e.Handled = true;
            }
        }
        private void ChargerInfosPaiement()
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    const string query = @"SELECT 
                                        p.EleveId, e.Nom as EleveNom, e.CodeEleve, 
                                        c.Nom as Classe, o.Nom as Option, 
                                        p.Montant, p.DateEnregistrement, p.CodeRecu
                                        FROM Perception p
                                        JOIN Eleve e ON p.EleveId = e.Id
                                        JOIN Classe c ON e.ClasseId = c.IdClasse
                                        JOIN [Option] o ON e.OptionId = o.IdOption
                                        WHERE p.Id = @idPaiement";

                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@idPaiement", paiementId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                eleveId = reader.GetInt32(0);
                                txtEleve.Text = reader.GetString(1);
                                txtClasse.Text = reader.GetString(3);
                                txtOption.Text = reader.GetString(4);
                                txtMontant.Text = reader.GetDecimal(5).ToString(CultureInfo.InvariantCulture);
                                lblCodeRecu.Text = reader.GetString(7);
                                lblDatePaiement.Text = DateTime.Parse(reader.GetString(6)).ToString("dd/MM/yyyy");

                                // Calculer le reste à payer
                                CalculerPaiement(eleveId);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement du paiement: {ex.Message}");
            }
        }
        private decimal GetMontantPaiementActuel()
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    const string query = "SELECT Montant FROM Perception WHERE Id = @idPaiement";

                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@idPaiement", paiementId);
                        var result = cmd.ExecuteScalar();
                        return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la récupération du montant actuel: {ex.Message}");
                return 0;
            }
        }
        private void CalculerPaiement(int idEleve)
        {
            if (tranches.Count == 0)
            {
                txtTranche.Text = "Aucune tranche configurée";
                return;
            }

            decimal montantActuel = GetMontantPaiementActuel();
            decimal montantSaisi = decimal.TryParse(txtMontant.Text, out decimal m) ? m : 0;
            decimal totalTranches = GetTotalTranches();
            decimal totalPaye = GetTotalPaiements(idEleve);

            // Calculer le maximum qu'on peut ajouter sans dépasser le total des tranches
            decimal maximumAutorise = totalTranches - (totalPaye - montantActuel);

            txtTranche.Text = $"Total des tranches: {totalTranches:N2} FC\n";
            txtTranche.Text += $"Total déjà payé: {totalPaye:N2} FC\n";
            txtTranche.Text += $"Montant actuel de ce paiement: {montantActuel:N2} FC\n";
            txtTranche.Text += $"Maximum autorisé pour cette modification: {maximumAutorise:N2} FC";

            if (montantSaisi > 0)
            {
                decimal totalApresModif = totalPaye - montantActuel + montantSaisi;

                if (totalApresModif > totalTranches)
                {
                    txtTranche.Text += $"\n\nATTENTION: Ce montant entraînerait un dépassement de {(totalApresModif - totalTranches):N2} FC";
                }
                else
                {
                    txtTranche.Text += $"\n\nNouveau total payé après modification: {totalApresModif:N2} FC";
                }
            }
        }

        private decimal GetTotalPaiements(int idEleve)
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    const string query = "SELECT SUM(Montant) FROM Perception WHERE EleveId = @idEleve";

                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@idEleve", idEleve);
                        var result = cmd.ExecuteScalar();
                        return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du calcul des paiements: {ex.Message}");
                return 0;
            }
        }

        private decimal GetTotalTranches()
        {
            decimal total = 0;
            foreach (var tranche in tranches)
            {
                total += tranche.Montant;
            }
            return total;
        }

        private bool ValiderFormulaire()
        {
            if (string.IsNullOrWhiteSpace(txtEleve.Text))
            {
                MessageBox.Show("Veuillez sélectionner un élève");
                return false;
            }

            // Conversion du montant saisi
            if (!decimal.TryParse(txtMontant.Text.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal nouveauMontant) || nouveauMontant <= 0)
            {
                MessageBox.Show("Veuillez saisir un montant valide");
                return false;
            }

            // Récupérer les données nécessaires
            decimal montantActuel = GetMontantPaiementActuel();
            decimal totalPaye = GetTotalPaiements(eleveId);
            decimal totalTranches = GetTotalTranches();

            // Calculer le total payé si on applique la modification
            decimal totalPayeApresModification = totalPaye - montantActuel + nouveauMontant;

            // Vérifier si le total dépasse les tranches prévues
            if (totalPayeApresModification > totalTranches)
            {
                decimal maximumAutorise = totalTranches - (totalPaye - montantActuel);
                MessageBox.Show($"Le montant saisi dépasse le total des tranches prévues.\n" +
                               $"Maximum autorisé pour cette modification: {maximumAutorise:N2} FC\n" +
                               $"Total des tranches: {totalTranches:N2} FC\n" +
                               $"Total déjà payé (hors ce paiement): {(totalPaye - montantActuel):N2} FC");
                return false;
            }

            return true;
        }
        private void ModifierPaiementEnBase()
        {
            try
            {
                decimal nouveauMontant = decimal.Parse(txtMontant.Text.Replace(",", "."), CultureInfo.InvariantCulture);

                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            const string query = @"UPDATE Perception 
                                        SET Montant = @montant,
                                            DateEnregistrement = @date
                                        WHERE Id = @idPaiement";

                            using (var cmd = new SQLiteCommand(query, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@montant", nouveauMontant);
                                cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd"));
                                cmd.Parameters.AddWithValue("@idPaiement", paiementId);

                                if (cmd.ExecuteNonQuery() > 0)
                                {
                                    transaction.Commit();
                                    MessageBox.Show("Paiement modifié avec succès !");
                                    this.DialogResult = DialogResult.OK;
                                    this.Close();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show($"Erreur lors de la modification : {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}");
            }
        }
        private void txtEleve_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEleve.Text))
            {
                return;
            }

            var eleve = eleves.Find(el => el.Nom.Equals(txtEleve.Text, StringComparison.OrdinalIgnoreCase));
            if (eleve != null)
            {
                eleveId = eleve.Id;
                txtClasse.Text = eleve.Classe;
                txtOption.Text = eleve.Option;
                CalculerPaiement(eleveId);
            }
        }

        private void txtMontant_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtEleve.Text) && eleves.Exists(el => el.Nom == txtEleve.Text))
            {
                CalculerPaiement(eleveId);
            }
        }

        private void btnImprimer_Click(object sender, EventArgs e)
        {
            var printService = new PrintPaiementService(connectionString);
            printService.ImprimerReçu(paiementId);
        }
    }
}
