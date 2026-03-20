// Pour iTextSharp
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.draw;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing; // Pour System.Drawing.Font, Image, etc.
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using DrawingFont = System.Drawing.Font;
using DrawingImage = System.Drawing.Image;
using Font = iTextSharp.text.Font;
using Image = System.Drawing.Image;
// Alias pour éviter les conflits
using PdfFont = iTextSharp.text.Font;
using PdfImage = iTextSharp.text.Image;
using Rectangle = iTextSharp.text.Rectangle;

namespace GestionFrais.Services
{
    public class ImprimerToutService
    {
        private readonly string _connectionString;
      
        private readonly string _classeFilter;
        private readonly string _optionFilter;
        private readonly string _dateFilter;

        public ImprimerToutService(string connectionString, string classeFilter = null, string optionFilter = null, string dateFilter = null)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            _classeFilter = classeFilter;
            _optionFilter = optionFilter;
            _dateFilter = dateFilter;
        }
        public void GenererRapportCaisse()
        {
            try
            {
                var parametres = ObtenirParametresInstitution();
                var paiements = ObtenirTousLesPaiements();
                var resume = CalculerResumePaiements(paiements);

                using (var printDoc = new PrintDocument())
                {
                    printDoc.PrintPage += (sender, e) => DessinerRapportCaisse(e, paiements, resume, parametres);

                    using (var preview = new PrintPreviewDialog
                    {
                        Document = printDoc,
                        WindowState = FormWindowState.Maximized,
                        StartPosition = FormStartPosition.CenterScreen
                    })
                    {
                        preview.ShowDialog();
                    }
                }

                if (MessageBox.Show("Voulez-vous exporter en PDF ?", "Export PDF",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ExporterRapportEnPDF(paiements, resume, parametres);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la génération du rapport : {ex.Message}", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private List<PaiementEleve> ObtenirTousLesPaiements()
        {
            var paiements = new List<PaiementEleve>();

            using (var connexion = new SQLiteConnection(_connectionString))
            {
                connexion.Open();
                var requete = new StringBuilder(@"SELECT 
                                    e.Nom as EleveNom,
                                    e.CodeEleve,
                                    c.Nom as Classe,
                                    o.Abreviation as Option,
                                    p.Montant,
                                    p.DateEnregistrement as Date
                                  FROM Perception p
                                  JOIN Eleve e ON p.EleveId = e.Id
                                  JOIN Classe c ON e.ClasseId = c.IdClasse
                                  JOIN [Option] o ON e.OptionId = o.IdOption
                                  WHERE 1=1");

                // Ajouter les filtres seulement s'ils ont une valeur
                if (!string.IsNullOrEmpty(_classeFilter))
                    requete.Append(" AND c.Nom = @classe");

                if (!string.IsNullOrEmpty(_optionFilter))
                    requete.Append(" AND o.Abreviation = @option");

                if (!string.IsNullOrEmpty(_dateFilter))
                    requete.Append(" AND date(p.DateEnregistrement) = @date");

                requete.Append(" ORDER BY e.Nom, p.DateEnregistrement");

                using (var commande = new SQLiteCommand(requete.ToString(), connexion))
                {
                    // Ajouter les paramètres seulement si les filtres sont spécifiés
                    if (!string.IsNullOrEmpty(_classeFilter))
                        commande.Parameters.AddWithValue("@classe", _classeFilter);

                    if (!string.IsNullOrEmpty(_optionFilter))
                        commande.Parameters.AddWithValue("@option", _optionFilter);

                    if (!string.IsNullOrEmpty(_dateFilter))
                        commande.Parameters.AddWithValue("@date", _dateFilter);

                    using (var lecteur = commande.ExecuteReader())
                    {
                        while (lecteur.Read())
                        {
                            paiements.Add(new PaiementEleve
                            {
                                NomEleve = lecteur["EleveNom"].ToString(),
                                CodeEleve = lecteur["CodeEleve"].ToString(),
                                Classe = lecteur["Classe"].ToString(),
                                Option = lecteur["Option"].ToString(),
                                TotalPaye = Convert.ToDecimal(lecteur["Montant"]),
                                Date = DateTime.Parse(lecteur["Date"].ToString())
                            });
                        }
                    }
                }
            }

            return paiements;
        }
        private static ResumePaiements CalculerResumePaiements(IReadOnlyCollection<PaiementEleve> paiements)
        {
            decimal totalGeneral = 0;
            foreach (var paiement in paiements)
            {
                totalGeneral += paiement.TotalPaye;
            }

            return new ResumePaiements
            {
                NombreEleves = paiements.Count,
                TotalGeneral = totalGeneral,
                DateGeneration = DateTime.Now
            };
        }
        private ParametresInstitution ObtenirParametresInstitution()
        {
            using (var connexion = new SQLiteConnection(_connectionString))
            {
                connexion.Open();
                const string requete = "SELECT * FROM Parametre LIMIT 1";

                using (var commande = new SQLiteCommand(requete, connexion))
                using (var lecteur = commande.ExecuteReader())
                {
                    if (lecteur.Read())
                    {
                        byte[] logoBytes = lecteur["Logo"] != DBNull.Value ? (byte[])lecteur["Logo"] : null;
                        Image logo = null;

                        if (logoBytes != null)
                        {
                            using (var ms = new MemoryStream(logoBytes))
                            {
                                logo = Image.FromStream(ms);
                            }
                        }

                        return new ParametresInstitution
                        {
                            NomEntreprise = lecteur["NomEntreprise"].ToString(),
                            Adresse = lecteur["Adresse"].ToString(),
                            TypeSociete = lecteur["TypeSociete"].ToString(),
                            Email = lecteur["AdresseEmail"].ToString(),
                            Telephone = lecteur["NumTel"].ToString(),
                            SiteWeb = lecteur["SiteWeb"].ToString(),
                            Logo = logo,
                            Slogan = lecteur["Slogan"].ToString(),
                            RegistreCommerce = lecteur["RegistreCommerce"].ToString(),
                            NumFiscal = lecteur["NumFiscal"].ToString()
                        };
                    }
                }
            }
            return new ParametresInstitution();
        }
        private static void DessinerRapportCaisse(PrintPageEventArgs e, IReadOnlyList<PaiementEleve> paiements,
     ResumePaiements resume, ParametresInstitution parametres)
        {
            var g = e.Graphics;

            // Polices System.Drawing
            var titleFont = new System.Drawing.Font("Arial", 20, System.Drawing.FontStyle.Bold);
            var headerFont = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
            var subHeaderFont = new System.Drawing.Font("Arial", 12);
            var dataFont = new System.Drawing.Font("Arial", 10);
            var summaryFont = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Bold);

            // Couleurs System.Drawing
            var primaryColor = Color.FromArgb(0, 71, 171);
            var secondaryColor = Color.FromArgb(79, 129, 189);

            // Marges
            var leftMargin = e.MarginBounds.Left;
            var topMargin = e.MarginBounds.Top;
            var yPos = topMargin;

            // 1. En-tête avec fond coloré
            var headerRect = new RectangleF(leftMargin, yPos, e.MarginBounds.Width, 120);
            using (var headerBrush = new SolidBrush(primaryColor))
            {
                g.FillRectangle(headerBrush, headerRect);
            }

            // Logo
            if (parametres.Logo != null)
            {
                g.DrawImage(parametres.Logo, leftMargin + 20, yPos + 20, 80, 80);
            }

            // Texte de l'en-tête (en blanc)
            using (var whiteBrush = new SolidBrush(Color.White))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center };

                g.DrawString(parametres.NomEntreprise.ToUpper(), titleFont, whiteBrush,
                    new RectangleF(leftMargin, yPos + 20, e.MarginBounds.Width, 30), sf);

                g.DrawString(parametres.TypeSociete, subHeaderFont, whiteBrush,
                    new RectangleF(leftMargin, yPos + 55, e.MarginBounds.Width, 20), sf);
                g.DrawString(parametres.Adresse, subHeaderFont, whiteBrush,
                    new RectangleF(leftMargin, yPos + 80, e.MarginBounds.Width, 20), sf);
            }

            yPos += 130;

            // 2. Titre du rapport
            using (var primaryBrush = new SolidBrush(primaryColor))
            {
                g.DrawString("RAPPORT DE CAISSE", headerFont, primaryBrush,
                    new RectangleF(leftMargin, yPos, e.MarginBounds.Width, 30),
                    new StringFormat { Alignment = StringAlignment.Center });
            }
            yPos += 40;

            // 3. Date du rapport
            g.DrawString($"Date: {DateTime.Now:dd/MM/yyyy HH:mm}", dataFont,
                Brushes.Black, leftMargin, yPos);
            yPos += 30;

            // 4. Entêtes des colonnes avec fond coloré
            var columnHeaderRect = new RectangleF(leftMargin, yPos, e.MarginBounds.Width, 30);
            using (var columnHeaderBrush = new SolidBrush(secondaryColor))
            {
                g.FillRectangle(columnHeaderBrush, columnHeaderRect);
            }

            using (var whiteBrush = new SolidBrush(Color.White))
            {
                float xPos = leftMargin + 10;

                g.DrawString("Nom", dataFont, whiteBrush, xPos, yPos + 8);
                xPos += 150;

                g.DrawString("Code", dataFont, whiteBrush, xPos, yPos + 8);
                xPos += 100;

                g.DrawString("Classe", dataFont, whiteBrush, xPos, yPos + 8);
                xPos += 100;

                g.DrawString("Option", dataFont, whiteBrush, xPos, yPos + 8);
                xPos += 100;

                g.DrawString("Montant", dataFont, whiteBrush, xPos, yPos + 8);
            }
            yPos += 35;

            // 5. Données des élèves avec alternance de couleurs
            var alternateRow = false;
            foreach (var paiement in paiements)
            {
                if (yPos > e.MarginBounds.Height - 100)
                {
                    e.HasMorePages = true;
                    return;
                }

                if (alternateRow)
                {
                    using (var rowBrush = new SolidBrush(Color.FromArgb(240, 240, 240)))
                    {
                        g.FillRectangle(rowBrush, leftMargin, yPos, e.MarginBounds.Width, 25);
                    }
                }
                alternateRow = !alternateRow;

                var xPos = leftMargin + 10;
                g.DrawString(paiement.NomEleve, dataFont, Brushes.Black, xPos, yPos + 5);
                xPos += 150;

                g.DrawString(paiement.CodeEleve, dataFont, Brushes.Black, xPos, yPos + 5);
                xPos += 100;

                g.DrawString(paiement.Classe, dataFont, Brushes.Black, xPos, yPos + 5);
                xPos += 100;

                g.DrawString(paiement.Option, dataFont, Brushes.Black, xPos, yPos + 5);
                xPos += 100;

                // Afficher le montant avec espace suffisant
                string montant = paiement.TotalPaye.ToString("N0", CultureInfo.GetCultureInfo("fr-FR")) + " FC";
                var montantSize = g.MeasureString(montant, dataFont);
                g.DrawString(montant, dataFont, Brushes.Black, e.MarginBounds.Right - montantSize.Width - 10, yPos + 5);

                yPos += 25;
            }

            // 6. Résumé avec fond coloré
            yPos += 20;
            var summaryRect = new RectangleF(leftMargin, yPos, e.MarginBounds.Width, 40);
            using (var summaryBrush = new SolidBrush(primaryColor))
            {
                g.FillRectangle(summaryBrush, summaryRect);
            }

            using (var whiteBrush = new SolidBrush(Color.White))
            {
                g.DrawString($"Nombre d'élèves: {paiements.Count}", summaryFont, whiteBrush,
                    leftMargin + 20, yPos + 12);
                g.DrawString($"Total général: {resume.TotalGeneral:C}",
                    summaryFont, whiteBrush, leftMargin + 300, yPos + 12);
            }
        }
        private void ExporterRapportEnPDF(IReadOnlyList<PaiementEleve> paiements, ResumePaiements resume,
            ParametresInstitution parametres)
        {
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Fichiers PDF (*.pdf)|*.pdf";
                saveDialog.FileName = $"Rapport_Caisse_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                if (saveDialog.ShowDialog() != DialogResult.OK) return;

                using (var document = new Document(PageSize.A4.Rotate(), 30, 30, 50, 10))
                {
                    try
                    {
                        PdfWriter.GetInstance(document, new FileStream(saveDialog.FileName, FileMode.Create));
                        document.Open();

                        // Couleurs iTextSharp
                        var primaryColor = new BaseColor(0, 71, 171);
                        var secondaryColor = new BaseColor(79, 129, 189);

                        // Polices iTextSharp
                        var baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                        var titleFont = new Font(baseFont, 20, Font.BOLD, primaryColor);
                        var headerFont = new Font(baseFont, 14, Font.BOLD, primaryColor);
                        var subHeaderFont = new Font(baseFont, 12, Font.NORMAL, BaseColor.BLACK);
                        var dataFont = new Font(baseFont, 10, Font.NORMAL, BaseColor.BLACK);
                        var summaryFont = new Font(baseFont, 11, Font.BOLD, BaseColor.WHITE);

                        // 1. En-tête avec logo
                        var headerTable = new PdfPTable(parametres.Logo != null ? 2 : 1)
                        {
                            WidthPercentage = 100
                        };
                        headerTable.DefaultCell.Border = Rectangle.NO_BORDER;

                        if (parametres.Logo != null)
                        {
                            using (var ms = new MemoryStream())
                            {
                                parametres.Logo.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                                var logo = PdfImage.GetInstance(ms.ToArray());
                                logo.ScaleToFit(80, 80);

                                var logoCell = new PdfPCell(logo)
                                {
                                    HorizontalAlignment = Element.ALIGN_CENTER,
                                    Border = Rectangle.NO_BORDER,
                                    PaddingBottom = 10
                                };
                                headerTable.AddCell(logoCell);
                            }
                        }

                        var textCell = new PdfPCell
                        {
                            Border = Rectangle.NO_BORDER,
                            PaddingBottom = 10
                        };

                        textCell.AddElement(new Paragraph(parametres.NomEntreprise.ToUpper(), titleFont)
                        { Alignment = Element.ALIGN_CENTER });
                        textCell.AddElement(new Paragraph(parametres.TypeSociete, headerFont)
                        { Alignment = Element.ALIGN_CENTER });
                        textCell.AddElement(new Paragraph(parametres.Adresse, subHeaderFont)
                        { Alignment = Element.ALIGN_CENTER });
                        textCell.AddElement(new Paragraph(
                            $"Tél: {parametres.Telephone} | Email: {parametres.Email} | {parametres.SiteWeb}",
                            subHeaderFont)
                        { Alignment = Element.ALIGN_CENTER });

                        headerTable.AddCell(textCell);
                        document.Add(headerTable);

                        // 2. Titre du rapport
                        document.Add(new Paragraph("RAPPORT DE CAISSE", titleFont)
                        {
                            Alignment = Element.ALIGN_CENTER,
                            SpacingAfter = 20
                        });

                        // 3. Date du rapport
                        document.Add(new Paragraph($"Date du rapport: {resume.DateGeneration:dd/MM/yyyy HH:mm}",
                            subHeaderFont)
                        { SpacingAfter = 15 });

                        // 4. Tableau des données
                        var dataTable = new PdfPTable(5)
                        {
                            WidthPercentage = 100,
                            SpacingBefore = 10
                        };
                        dataTable.SetWidths(new float[] { 3, 1.5f, 1.5f, 1.5f, 2f });

                        string[] headers = { "Nom", "Code", "Classe", "Option", "Total payé" };
                        foreach (var header in headers)
                        {
                            dataTable.AddCell(new PdfPCell(new Phrase(header,
                                new Font(baseFont, 10, Font.BOLD, BaseColor.WHITE)))
                            {
                                BackgroundColor = secondaryColor,
                                Padding = 5,
                                HorizontalAlignment = Element.ALIGN_CENTER
                            });
                        }

                        var alternateRow = false;
                        foreach (var paiement in paiements)
                        {
                            dataTable.AddCell(new PdfPCell(new Phrase(paiement.NomEleve, dataFont))
                            {
                                Padding = 5,
                                BackgroundColor = alternateRow ?
                                    new BaseColor(240, 240, 240) : BaseColor.WHITE
                            });

                            dataTable.AddCell(new PdfPCell(new Phrase(paiement.CodeEleve, dataFont))
                            {
                                Padding = 5,
                                BackgroundColor = alternateRow ?
                                    new BaseColor(240, 240, 240) : BaseColor.WHITE
                            });

                            dataTable.AddCell(new PdfPCell(new Phrase(paiement.Classe, dataFont))
                            {
                                Padding = 5,
                                BackgroundColor = alternateRow ?
                                    new BaseColor(240, 240, 240) : BaseColor.WHITE
                            });

                            dataTable.AddCell(new PdfPCell(new Phrase(paiement.Option, dataFont))
                            {
                                Padding = 5,
                                BackgroundColor = alternateRow ?
                                    new BaseColor(240, 240, 240) : BaseColor.WHITE
                            });

                            dataTable.AddCell(new PdfPCell(new Phrase(
             paiement.TotalPaye.ToString("N0", CultureInfo.GetCultureInfo("fr-FR")) + " FC",
             dataFont))
                            {
                                Padding = 5,
                                BackgroundColor = alternateRow ?
                 new BaseColor(240, 240, 240) : BaseColor.WHITE,
                                HorizontalAlignment = Element.ALIGN_RIGHT
                            });

                            alternateRow = !alternateRow;
                        }

                        document.Add(dataTable);

                        // 5. Résumé avec fond coloré
                        var summaryTable = new PdfPTable(2)
                        {
                            WidthPercentage = 100,
                            SpacingBefore = 20
                        };
                        summaryTable.DefaultCell.Border = Rectangle.NO_BORDER;

                        summaryTable.AddCell(new PdfPCell(new Phrase("RÉSUMÉ",
                            new Font(baseFont, 12, Font.BOLD, BaseColor.WHITE)))
                        {
                            BackgroundColor = primaryColor,
                            Padding = 10,
                            Colspan = 2
                        });

                        summaryTable.AddCell(new PdfPCell(new Phrase("Nombre d'élèves:", summaryFont))
                        {
                            BackgroundColor = primaryColor,
                            Padding = 5
                        });
                        summaryTable.AddCell(new PdfPCell(new Phrase(resume.NombreEleves.ToString(), summaryFont))
                        {
                            BackgroundColor = primaryColor,
                            Padding = 5,
                            HorizontalAlignment = Element.ALIGN_RIGHT
                        });

                        summaryTable.AddCell(new PdfPCell(new Phrase("Total général:", summaryFont))
                        {
                            BackgroundColor = primaryColor,
                            Padding = 5
                        });
                        summaryTable.AddCell(new PdfPCell(new Phrase(
                            resume.TotalGeneral.ToString("FC", CultureInfo.GetCultureInfo("fr-FR")),
                            summaryFont))
                        {
                            BackgroundColor = primaryColor,
                            Padding = 5,
                            HorizontalAlignment = Element.ALIGN_RIGHT
                        });

                        document.Add(summaryTable);

                        // 6. Pied de page
                        var footer = new Paragraph
                        {
                            SpacingBefore = 20
                        };
                        footer.Add(new Chunk(new LineSeparator(0.5f, 100f, BaseColor.LIGHT_GRAY, Element.ALIGN_CENTER, 0)));
                        footer.Add(new Paragraph(parametres.Slogan, subHeaderFont)
                        { Alignment = Element.ALIGN_CENTER });
                        footer.Add(new Paragraph(
                            $"{DateTime.Today:dd/MM/yyyy} | RC: {parametres.RegistreCommerce} | NIF: {parametres.NumFiscal}",
                            dataFont)
                        { Alignment = Element.ALIGN_CENTER });

                        document.Add(footer);
                    }
                    finally
                    {
                        document.Close();
                        MessageBox.Show($"Rapport exporté avec succès sous:\n{saveDialog.FileName}",
                            "Export PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
    }
    public class PaiementEleve
    {
        public string NomEleve { get; set; }
        public string CodeEleve { get; set; }
        public string Classe { get; set; }
        public string Option { get; set; }
        public decimal TotalPaye { get; set; }
        public DateTime Date { get; set; }
    }

    public class ResumePaiements
    {
        public int NombreEleves { get; set; }
        public decimal TotalGeneral { get; set; }
        public DateTime DateGeneration { get; set; }
    }

    public class ParametresInstitution
    {
        public string NomEntreprise { get; set; } = "Nom de l'institution";
        public string Adresse { get; set; } = "Adresse";
        public string TypeSociete { get; set; } = "Établissement scolaire";
        public string Email { get; set; } = "contact@ecole.com";
        public string Telephone { get; set; } = "+243 XX XXX XX XX";
        public string SiteWeb { get; set; } = "www.ecole.com";
        public Image Logo { get; set; }
        public string Slogan { get; set; } = "L'excellence éducative";
        public string RegistreCommerce { get; set; } = "RC/12345";
        public string NumFiscal { get; set; } = "ID123456789";
    }
}