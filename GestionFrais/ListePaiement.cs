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
    public partial class ListePaiement : Form
    {
        private string connectionString = @"Data Source=Perception_Frais.db;Version=3;";
        private List<Eleve> eleves = new List<Eleve>();
        private List<Tranche> tranches = new List<Tranche>();
        private DataTable _sourceDataTable;
        public ListePaiement()
        {
            InitializeComponent();
            ChargerDonneesInitiales();
            // Ajouter cet événement au constructeur de ListePaiement
            ListePaiment.CellDoubleClick += ListePaiment_CellDoubleClick;

            txtClasse.Enabled = false;
            txtOption.Enabled = false;
            txtTranche.Enabled = false;
            ChargerComboClasses();
            ChargerComboOptions();
            // Initialiser le ComboBox des dates
            InitialiserComboDates();
            InitialiserDates();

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
        private bool ValiderFormulaire()
        {
            if (string.IsNullOrWhiteSpace(txtEleve.Text))
            {
                MessageBox.Show("Veuillez sélectionner un élève");
                return false;
            }

            if (!decimal.TryParse(txtMontant.Text, out decimal montant) || montant <= 0)
            {
                MessageBox.Show("Veuillez saisir un montant valide");
                return false;
            }

            // Vérifier si le solde est déjà complètement payé
            if (txtTranche.Text.Contains("Solde complètement payé"))
            {
                MessageBox.Show("Cet élève est déjà en ordre de paiement. Le solde est complètement payé.");
                return false;
            }

            // Vérifier si le montant saisi dépasse le reste à payer
            // Vérifier si le montant saisi dépasse le reste à payer
            if (txtTranche.Text.StartsWith("Reste à payer:"))
            {
                try
                {
                    // Extraire le montant numérique du texte
                    string resteText = txtTranche.Text.Split(':')[1].Trim();
                    resteText = resteText.Split('F')[0].Trim(); // Enlever "FC"

                    // Supprimer tous les caractères non numériques sauf le point décimal
                    resteText = new string(resteText.Where(c => char.IsDigit(c) || c == '.').ToArray());

                    if (decimal.TryParse(resteText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal resteAPayer))
                    {
                        if (montant > resteAPayer)
                        {
                            MessageBox.Show($"Le montant saisi ({montant:N2} FC) dépasse le reste à payer ({resteAPayer:N2} FC).\nVeuillez saisir un montant égal ou inférieur.");
                            return false;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Impossible de déterminer le montant restant à payer.");
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de la vérification du montant: {ex.Message}");
                }
            }
            return true;
        }
        private void EnregistrerPaiement(Eleve eleve, decimal montant)
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string codeFacture = GenererCodeFacture(eleve);

                            const string query = @"INSERT INTO Perception 
                                        (EleveId, Montant, DateEnregistrement, CodeRecu) 
                                        VALUES (@eleveId, @montant, @date, @CodeRecu)";

                            using (var cmd = new SQLiteCommand(query, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@eleveId", eleve.Id);
                                cmd.Parameters.AddWithValue("@montant", montant);
                                cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")); // Ajout de l'heure
                                cmd.Parameters.AddWithValue("@CodeRecu", codeFacture);

                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            MessageBox.Show($"Paiement enregistré avec succès!\nCode Recu: {codeFacture}");
                            ReinitialiserChamps();
                            vider();
                            ChargerListePaiements(); // Recharge avec le nouveau tri
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show($"Erreur lors de l'enregistrement: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur de connexion: {ex.Message}");
            }
        }

        private string GenererCodeFacture(Eleve eleve)
        {
            var random = new Random();

            // Prendre le premier caractère du nom (ou "X" si vide)
            char initialeNom = eleve.Nom.Length > 0 ? eleve.Nom[0] : 'X';

            // Prendre les 3 premiers caractères de l'option (ou compléter avec "X")
            string abrevOption = eleve.Option.Length >= 3 ?
                eleve.Option.Substring(0, 3) :
                eleve.Option.PadRight(3, 'X');

            return $"{initialeNom}-{eleve.CodeEleve}-{abrevOption}-{random.Next(100, 999)}";
        }
        private void ReinitialiserChamps()
        {
            txtClasse.Clear();
            txtOption.Clear();
            txtMontant.Clear();
            txtTranche.Clear();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValiderFormulaire()) return;

            var eleve = eleves.Find(el => el.Nom == txtEleve.Text);
            decimal montant = decimal.Parse(txtMontant.Text);

            EnregistrerPaiement(eleve, montant);
        }
       
        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEleve.Text))
            {
                ReinitialiserChamps();
                return;
            }

            // Changer le nom du paramètre 'e' en 'eleveItem' pour éviter le conflit
            var eleve = eleves.Find(eleveItem => eleveItem.Nom.Equals(txtEleve.Text, StringComparison.OrdinalIgnoreCase));
            if (eleve != null)
            {
                AfficherInfosEleve(eleve);
                CalculerPaiement(eleve.Id);
            }
            else
            {
                ReinitialiserChamps();
            }
        }
        private void AfficherInfosEleve(Eleve eleve)
        {
            txtClasse.Text = eleve.Classe;
            txtOption.Text = eleve.Option;
        }
        private void CalculerPaiement(int idEleve)
        {
            if (tranches.Count == 0)
            {
                txtTranche.Text = "Aucune tranche configurée";
                return;
            }

            decimal totalPaye = GetTotalPaiements(idEleve);
            decimal montantSaisi = decimal.TryParse(txtMontant.Text, out decimal m) ? m : 0;
            decimal totalTranches = GetTotalTranches();

            // Debug: Afficher les valeurs pour vérification
            Console.WriteLine($"Total payé: {totalPaye}, Total tranches: {totalTranches}");

            if (totalPaye >= totalTranches)
            {
                txtTranche.Text = "Solde complètement payé";
                return;
            }

            decimal resteAPayer = totalTranches - totalPaye;
            txtTranche.Text = $"Reste à payer: {resteAPayer:N0} FC"; // N0 pour afficher sans décimales

            if (montantSaisi > 0)
            {
                if (montantSaisi > resteAPayer)
                {
                    txtTranche.Text += $"\nAttention: montant excédentaire de {(montantSaisi - resteAPayer):N0} FC";
                }
                else
                {
                    txtTranche.Text += $"\nNouveau solde après paiement: {(resteAPayer - montantSaisi):N0} FC";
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
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    const string query = "SELECT SUM(Montant) FROM Somme";

                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        var result = cmd.ExecuteScalar();
                        return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du calcul du total des tranches: {ex.Message}");
                return 0;
            }
        }
        private void vider()
        {
            txtEleve.Clear();
            txtOption.Clear();
            txtMontant.Clear();
            txtClasse.Clear();
            txtMontant.Clear();
        }      
        private void txtEleve_KeyDown(object sender, KeyEventArgs e)
        {
            // Permettre d'effacer complètement le texte avec Backspace ou Delete
            if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete)
            {
                txtEleve.Text = "";
                txtEleve.SelectionStart = 0;
            }
        }   
        private void txtMontant_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtEleve.Text) && eleves.Exists(eleveItem => eleveItem.Nom == txtEleve.Text))
            {
                // Changer le nom du paramètre 'e' en 'eleveItem'
                var eleve = eleves.Find(eleveItem => eleveItem.Nom == txtEleve.Text);
                CalculerPaiement(eleve.Id);
            }
        }
        private void ChargerListePaiements()
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    // Modifier l'ordre de tri pour afficher les plus récents en premier
                    const string query = @"SELECT 
                        p.Id as N°,
                        e.Nom as Élève,
                        e.CodeEleve as Code,
                        c.Nom as Classe,
                        o.Nom as Option,
                        p.Montant,
                        p.DateEnregistrement as Date,
                        p.CodeRecu as 'Code Reçu'
                      FROM Perception p
                      JOIN Eleve e ON p.EleveId = e.Id
                      JOIN Classe c ON e.ClasseId = c.IdClasse
                      JOIN [Option] o ON e.OptionId = o.IdOption
                      ORDER BY p.DateEnregistrement DESC, p.Id DESC"; // Double critère de tri

                    using (var adapter = new SQLiteDataAdapter(query, conn))
                    {
                        _sourceDataTable = new DataTable();
                        adapter.Fill(_sourceDataTable);
                        ListePaiment.DataSource = _sourceDataTable;
                    }
                }
                ConfigurerStyleDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des paiements: {ex.Message}");
            }
        }
        private void ConfigurerStyleDataGridView()
        {
            // Configuration de base
            ListePaiment.AutoGenerateColumns = false;
            ListePaiment.AllowUserToAddRows = false;
            ListePaiment.AllowUserToDeleteRows = false;
            ListePaiment.ReadOnly = true;
            ListePaiment.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ListePaiment.MultiSelect = false;
            ListePaiment.RowHeadersVisible = false;
            ListePaiment.BackgroundColor = Color.White;
            ListePaiment.BorderStyle = BorderStyle.Fixed3D;
            ListePaiment.EnableHeadersVisualStyles = false;

            // Hauteur des lignes (augmentée à 28px au lieu de la valeur par défaut ~22px)
            ListePaiment.RowTemplate.Height = 28;

            // Style général
            ListePaiment.DefaultCellStyle.Font = new Font("Segoe UI", 12);
            ListePaiment.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            // Couleurs alternées pour les lignes
            ListePaiment.AlternatingRowsDefaultCellStyle.BackColor = Color.WhiteSmoke;
            ListePaiment.RowsDefaultCellStyle.BackColor = Color.White;

            // Style des cellules
            ListePaiment.DefaultCellStyle.SelectionBackColor = Color.Gray;
            ListePaiment.DefaultCellStyle.SelectionForeColor = Color.Black;
            ListePaiment.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

            // Style des en-têtes de colonnes
            ListePaiment.ColumnHeadersDefaultCellStyle.BackColor = Color.Gray;
            ListePaiment.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            ListePaiment.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            ListePaiment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            ListePaiment.ColumnHeadersHeight = 35;

            // Bordures visibles
            ListePaiment.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            ListePaiment.GridColor = Color.LightGray;

            // Configuration des colonnes
            CreateColumns();
        }
        private void CreateColumns()
        {
          
            // Ajout des boutons d'action
            AjouterBoutonsActions();

            // Formatage des colonnes
            if (ListePaiment.Columns.Count > 0)
            {
                if (ListePaiment.Columns["Montant"] != null)
                {
                    // Désactive tout formatage spécifique
                    ListePaiment.Columns["Montant"].DefaultCellStyle.Format = string.Empty;
                }

                // Formater la colonne Date
                if (ListePaiment.Columns["Date"] != null)
                {
                    ListePaiment.Columns["Date"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                // Centrer certaines colonnes
                string[] colonnesACentrer = { "N°", "Code", "Classe" };
                foreach (var colName in colonnesACentrer)
                {
                    if (ListePaiment.Columns[colName] != null)
                    {
                        ListePaiment.Columns[colName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                }
            }
        }
        private void AjouterBoutonsActions()
        {
            // Vérifier si les colonnes existent déjà
            if (!ListePaiment.Columns.Contains("Imprimer"))
            {
                // Colonne Imprimer
                var colImprimer = new DataGridViewButtonColumn
                {
                    Name = "Imprimer",
                    Text = "Imprimer",
                    HeaderText = "Action",
                    UseColumnTextForButtonValue = true,
                    FlatStyle = FlatStyle.Flat,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        BackColor = Color.Green,
                        ForeColor = Color.Black,
                        Alignment = DataGridViewContentAlignment.MiddleCenter
                    }
                };
                ListePaiment.Columns.Add(colImprimer);
            }

            if (!ListePaiment.Columns.Contains("Supprimer"))
            {
                // Colonne Supprimer
                var colSupprimer = new DataGridViewButtonColumn
                {
                    Name = "Supprimer",
                    Text = "Supprimer",
                    HeaderText = "Action",
                    UseColumnTextForButtonValue = true,
                    FlatStyle = FlatStyle.Flat,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        BackColor = Color.Red,
                        ForeColor = Color.Black,
                        Alignment = DataGridViewContentAlignment.MiddleCenter
                    }
                };
                ListePaiment.Columns.Add(colSupprimer);
            }
        }
        private void ListePaiment_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Vérifier qu'on a cliqué sur un bouton et pas sur l'en-tête
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var columnName = ListePaiment.Columns[e.ColumnIndex].Name;
            var idPaiement = Convert.ToInt32(ListePaiment.Rows[e.RowIndex].Cells["N°"].Value);

            if (columnName == "Supprimer")
            {
                SupprimerPaiement(idPaiement, e.RowIndex);
            }
            else if (columnName == "Imprimer")
            {
                var printService = new PrintPaiementService(connectionString);
                printService.ImprimerReçu(idPaiement);
            }
        }
        private void SupprimerPaiement(int idPaiement, int rowIndex)
        {
            var confirmation = MessageBox.Show("Voulez-vous vraiment supprimer ce paiement?",
                                            "Confirmation",
                                            MessageBoxButtons.YesNo,
                                            MessageBoxIcon.Warning);

            if (confirmation == DialogResult.Yes)
            {
                try
                {
                    using (var conn = new SQLiteConnection(connectionString))
                    {
                        conn.Open();
                        const string query = "DELETE FROM Perception WHERE Id = @id";

                        using (var cmd = new SQLiteCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", idPaiement);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Paiement supprimé avec succès!");
                                ListePaiment.Rows.RemoveAt(rowIndex);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur lors de la suppression: {ex.Message}");
                }
            }
        }
        private void AppliquerFiltres()
        {
            if (_sourceDataTable == null) return;

            string nomFiltre = txtRechercheNom.Text.Trim();
            string dateFiltre = txtDate.Text;

            string filterExpression = "";

            // Filtre par nom
            if (!string.IsNullOrEmpty(nomFiltre))
            {
                filterExpression += $"[Élève] LIKE '%{EscapeLikeValue(nomFiltre)}%'";
            }

            // Filtre par date
            if (!string.IsNullOrEmpty(dateFiltre) && dateFiltre != "Toutes les dates")
            {
                if (!string.IsNullOrEmpty(filterExpression))
                    filterExpression += " AND ";

                if (DateTime.TryParse(dateFiltre, out DateTime date))
                {
                    string dateFormatee = date.ToString("yyyy-MM-dd");
                    filterExpression += $"CONVERT([Date], System.String) LIKE '{dateFormatee}%'";
                }
            }

      // Appliquer le filtre
      (_sourceDataTable.DefaultView as DataView).RowFilter = filterExpression;
        }
        private string EscapeLikeValue(string value)
        {
            // Échapper les caractères spéciaux pour le filtre LIKE
            return value.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        }

        private void ListePaiement_Load(object sender, EventArgs e)
        {
            ChargerListePaiements();
            InitialiserComboDates();
            InitialiserDates();
        }

        private void txtDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            AppliquerFiltres();
        }

        private void txtRechercheNom_TextChanged(object sender, EventArgs e)
        {
            AppliquerFiltres();
        }
        private void InitialiserComboDates()
        {
            cmboxDate.Items.Clear();
            cmboxDate.Items.Add("Toutes les dates");
            cmboxDate.SelectedIndex = 0;

            try
            {
                if (_sourceDataTable != null)
                {
                    var datesDistinctes = _sourceDataTable.AsEnumerable()
                        .Select(row => row.Field<string>("Date").Split(' ')[0])
                        .Distinct()
                        .OrderByDescending(date => DateTime.Parse(date)); // Tri par date décroissante

                    foreach (var date in datesDistinctes)
                    {
                        cmboxDate.Items.Add(date);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des dates: {ex.Message}");
            }
        }
        private void InitialiserDates()
        {
            txtDate.Items.Clear();
            txtDate.Items.Add("Toutes les dates");
            txtDate.SelectedIndex = 0;

            try
            {
                if (_sourceDataTable != null)
                {
                    var datesDistinctes = _sourceDataTable.AsEnumerable()
                        .Select(row => row.Field<string>("Date").Split(' ')[0])
                        .Distinct()
                        .OrderByDescending(date => DateTime.Parse(date)); // Tri par date décroissante

                    foreach (var date in datesDistinctes)
                    {
                        txtDate.Items.Add(date);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des dates: {ex.Message}");
            }
        }
        private void ChargerComboClasses()
        {
            try
            {
                CmboxClasse.Items.Clear();
                CmboxClasse.Items.Add("Toutes les classes");
                CmboxClasse.SelectedIndex = 0;

                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    const string query = "SELECT DISTINCT Nom FROM Classe ORDER BY Nom";

                    using (var cmd = new SQLiteCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CmboxClasse.Items.Add(reader["Nom"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des classes: {ex.Message}");
            }
        }
        private void ChargerComboOptions()
        {
            try
            {
                cmboxOption.Items.Clear();
                cmboxOption.Items.Add("Toutes les options");
                cmboxOption.SelectedIndex = 0;

                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    const string query = "SELECT DISTINCT Abreviation FROM [Option] ORDER BY Abreviation";

                    using (var cmd = new SQLiteCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmboxOption.Items.Add(reader["Abreviation"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des options: {ex.Message}");
            }
        }
        private void btnImprimerTout_Click(object sender, EventArgs e)
        {
            // Récupérer les valeurs des filtres
            string classeFilter = (CmboxClasse.SelectedIndex <= 0 || CmboxClasse.Text == "Toutes les classes") ? null : CmboxClasse.Text;
            string optionFilter = (cmboxOption.SelectedIndex <= 0 || cmboxOption.Text == "Toutes les options") ? null : cmboxOption.Text;
            string dateFilter = (cmboxDate.SelectedIndex <= 0 || cmboxDate.Text == "Toutes les dates") ? null : cmboxDate.Text;

            // Passer les filtres au service d'impression (null si pas de filtre)
            var serviceImpression = new ImprimerToutService(connectionString, classeFilter, optionFilter, dateFilter);
            serviceImpression.GenererRapportCaisse();
        }

        private void btnEffacer_Click(object sender, EventArgs e)
        {
            vider();
        }

        private void ListePaiment_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void ListePaiment_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var idPaiement = Convert.ToInt32(ListePaiment.Rows[e.RowIndex].Cells["N°"].Value);
            var formModif = new ModifierPaiement(idPaiement);
            if (formModif.ShowDialog() == DialogResult.OK)
            {
                // Recharger la liste si une modification a été effectuée
                ChargerListePaiements();
            }
        }

        private void cmboxOption_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
public class Eleve
{
    public int Id { get; set; }
    public string CodeEleve { get; set; }
    public string Nom { get; set; }
    public string Classe { get; set; }
    public string Option { get; set; }
}
public class Tranche
{
    public int Id { get; set; }
    public decimal Montant { get; set; }
    public string Nom { get; set; }
}