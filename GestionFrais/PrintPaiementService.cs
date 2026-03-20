using System;
using System.Drawing; // Pour System.Drawing.Font, Image, etc.
using System.Drawing.Printing;
using System.IO;
using System.Data.SQLite;
using System.Globalization;
using System.Windows.Forms;
// Pour iTextSharp
using iTextSharp.text;
using iTextSharp.text.pdf;
// Alias pour éviter les conflits
using PdfFont = iTextSharp.text.Font;
using PdfImage = iTextSharp.text.Image;
using DrawingFont = System.Drawing.Font;
using DrawingImage = System.Drawing.Image;
using Image = System.Drawing.Image;
using Font = iTextSharp.text.Font;
using Rectangle = iTextSharp.text.Rectangle;


namespace GestionFrais.Services
{
    public class PrintPaiementService
    {
        private readonly string _connectionString;

        public PrintPaiementService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void ImprimerReçu(int idPaiement)
        {
            try
            {
                var paiement = GetPaiementById(idPaiement);
                if (paiement == null)
                {
                    MessageBox.Show("Paiement introuvable", "Erreur",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var parametres = GetParametresInstitution();

                // Afficher l'aperçu avant impression
                var printDoc = new PrintDocument();
                printDoc.PrintPage += (sender, e) => PrintPageHandler(e, paiement, parametres);

                var printPreview = new PrintPreviewDialog
                {
                    Document = printDoc,
                    WindowState = FormWindowState.Maximized,
                    StartPosition = FormStartPosition.CenterScreen
                };

                printPreview.ShowDialog();

                // Option pour exporter en PDF
                if (MessageBox.Show("Voulez-vous exporter en PDF ?", "Export PDF",
                                   MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ExporterEnPDF(paiement, parametres);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'impression : {ex.Message}", "Erreur",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Paiement GetPaiementById(int idPaiement)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                const string query = @"SELECT 
                                    p.Id, p.Montant, p.DateEnregistrement, p.CodeRecu,
                                    e.Nom as EleveNom, e.CodeEleve,
                                    c.Nom as Classe,
                                    o.Nom as Option
                                  FROM Perception p
                                  JOIN Eleve e ON p.EleveId = e.Id
                                  JOIN Classe c ON e.ClasseId = c.IdClasse
                                  JOIN [Option] o ON e.OptionId = o.IdOption
                                  WHERE p.Id = @id";

                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idPaiement);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Paiement
                            {
                                Id = reader.GetInt32(0),
                                Montant = reader.GetDecimal(1),
                                Date = DateTime.Parse(reader.GetString(2)),
                                CodeRecu = reader.GetString(3),
                                EleveNom = reader.GetString(4),
                                CodeEleve = reader.GetString(5),
                                Classe = reader.GetString(6),
                                Option = reader.GetString(7)
                            };
                        }
                    }
                }
            }
            return null;
        }

        private ParametreInstitution GetParametresInstitution()
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                const string query = "SELECT * FROM Parametre LIMIT 1";

                using (var cmd = new SQLiteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        byte[] logoBytes = reader["Logo"] != DBNull.Value ? (byte[])reader["Logo"] : null;
                        Image logo = null;

                        if (logoBytes != null)
                        {
                            using (var ms = new MemoryStream(logoBytes))
                            {
                                logo = Image.FromStream(ms);
                            }
                        }

                        return new ParametreInstitution
                        {
                            NomEntreprise = reader["NomEntreprise"].ToString(),
                            Adresse = reader["Adresse"].ToString(),
                            TypeSociete = reader["TypeSociete"].ToString(),
                            Email = reader["AdresseEmail"].ToString(),
                            Telephone = reader["NumTel"].ToString(),
                            SiteWeb = reader["SiteWeb"].ToString(),
                            Fax = reader["NumFax"].ToString(),
                            Logo = logo,
                            Slogan = reader["Slogan"].ToString(),
                            RegistreCommerce = reader["RegistreCommerce"].ToString(),
                            NumFiscal = reader["NumFiscal"].ToString(),
                            Ville = reader["Ville"].ToString(),
                            Pays = reader["Pays"].ToString()
                        };
                    }
                }
            }
            return new ParametreInstitution();
        }

        private void PrintPageHandler(PrintPageEventArgs e, Paiement paiement, ParametreInstitution parametres)
        {
            // Utiliser System.Drawing.Graphics
            System.Drawing.Graphics g = e.Graphics;

            // Utiliser System.Drawing.Font
            System.Drawing.Font titleFont = new System.Drawing.Font("Times New Roman", 18, System.Drawing.FontStyle.Bold);
            System.Drawing.Font headerFont = new System.Drawing.Font("Times New Roman", 14, System.Drawing.FontStyle.Bold);
            System.Drawing.Font normalFont = new System.Drawing.Font("Times New Roman", 12);
            System.Drawing.Font smallFont = new System.Drawing.Font("Times New Roman", 10);

            // Couleurs professionnelles
            System.Drawing.Brush primaryColor = System.Drawing.Brushes.DarkBlue;
            System.Drawing.Brush secondaryColor = System.Drawing.Brushes.DarkSlateGray;
            System.Drawing.Brush accentColor = System.Drawing.Brushes.Goldenrod;

            float yPos = 50;
            float leftMargin = e.MarginBounds.Left;
            float rightMargin = e.MarginBounds.Right;

            // En-tête avec cadre
            System.Drawing.RectangleF headerRect = new System.Drawing.RectangleF(leftMargin, yPos, e.MarginBounds.Width, 120);
            g.FillRectangle(System.Drawing.Brushes.WhiteSmoke, headerRect);
            g.DrawRectangle(new System.Drawing.Pen(System.Drawing.Color.DarkBlue, 2),
                          System.Drawing.Rectangle.Round(headerRect));

            // Logo à gauche
            if (parametres.Logo != null)
            {
                g.DrawImage(parametres.Logo, leftMargin + 10, yPos + 10, 80, 80);
            }

            // Informations de l'institution
            System.Drawing.StringFormat centerFormat = new System.Drawing.StringFormat
            {
                Alignment = System.Drawing.StringAlignment.Center
            };

            // Nom de l'institution
            g.DrawString(parametres.NomEntreprise.ToUpper(), titleFont, primaryColor,
                        new System.Drawing.RectangleF(leftMargin, yPos + 20, e.MarginBounds.Width, 30), centerFormat);

            // Type d'établissement
            g.DrawString(parametres.TypeSociete, headerFont, secondaryColor,
                        new System.Drawing.RectangleF(leftMargin, yPos + 50, e.MarginBounds.Width, 20), centerFormat);

            // Adresse
            g.DrawString(parametres.Adresse, normalFont, secondaryColor,
                        new System.Drawing.RectangleF(leftMargin, yPos + 75, e.MarginBounds.Width, 20), centerFormat);

            // Contacts
            string contacts = $"Tél: {parametres.Telephone} | Email: {parametres.Email} | {parametres.SiteWeb}";
            g.DrawString(contacts, smallFont, secondaryColor,
                        new System.Drawing.RectangleF(leftMargin, yPos + 95, e.MarginBounds.Width, 20), centerFormat);

            yPos += 130;

            // Titre du reçu avec ligne décorative
            g.DrawString("REÇU DE PAIEMENT", titleFont, primaryColor,
                        new System.Drawing.RectangleF(leftMargin, yPos, e.MarginBounds.Width, 30), centerFormat);

            // Ligne décorative
            g.DrawLine(new System.Drawing.Pen(accentColor, 2), leftMargin + 50, yPos + 35, rightMargin - 50, yPos + 35);

            yPos += 50;

            // Détails du paiement dans un tableau visuel
            float column1 = leftMargin + 20;
            float column2 = leftMargin + 150;

            // Numéro de reçu
            g.DrawString("Numéro:", normalFont, primaryColor, column1, yPos);
            g.DrawString(paiement.CodeRecu, normalFont, System.Drawing.Brushes.Black, column2, yPos);
            yPos += 25;

            // Date
            g.DrawString("Date:", normalFont, primaryColor, column1, yPos);
            g.DrawString(paiement.Date.ToString("dd/MM/yyyy"), normalFont, System.Drawing.Brushes.Black, column2, yPos);
            yPos += 25;

            // Séparateur
            g.DrawLine(new System.Drawing.Pen(System.Drawing.Color.LightGray, 1), leftMargin, yPos, rightMargin, yPos);
            yPos += 15;

            // Informations élève
            g.DrawString("INFORMATIONS ÉLÈVE", headerFont, primaryColor, leftMargin, yPos);
            yPos += 25;

            g.DrawString("Nom:", normalFont, primaryColor, column1, yPos);
            g.DrawString(paiement.EleveNom, normalFont, System.Drawing.Brushes.Black, column2, yPos);
            yPos += 25;

            g.DrawString("Code:", normalFont, primaryColor, column1, yPos);
            g.DrawString(paiement.CodeEleve, normalFont, System.Drawing.Brushes.Black, column2, yPos);
            yPos += 25;

            g.DrawString("Classe:", normalFont, primaryColor, column1, yPos);
            g.DrawString(paiement.Classe, normalFont, System.Drawing.Brushes.Black, column2, yPos);
            yPos += 25;

            g.DrawString("Option:", normalFont, primaryColor, column1, yPos);
            g.DrawString(paiement.Option, normalFont, System.Drawing.Brushes.Black, column2, yPos);
            yPos += 30;

            // Séparateur
            g.DrawLine(new System.Drawing.Pen(System.Drawing.Color.LightGray, 1), leftMargin, yPos, rightMargin, yPos);
            yPos += 15;

            // Montant en gras avec cadre
            System.Drawing.RectangleF amountRect = new System.Drawing.RectangleF(leftMargin, yPos, e.MarginBounds.Width, 40);
            g.FillRectangle(System.Drawing.Brushes.LightYellow, amountRect);
            g.DrawRectangle(new System.Drawing.Pen(accentColor, 1), System.Drawing.Rectangle.Round(amountRect));

            // Remplacer cette partie :
            g.DrawString("MONTANT PAYÉ:", headerFont, primaryColor, leftMargin + 10, yPos + 10);
            g.DrawString("FC", headerFont, System.Drawing.Brushes.Green, rightMargin - 100, yPos + 10);

            // Par :
            g.DrawString("MONTANT PAYÉ:", headerFont, primaryColor, leftMargin + 10, yPos + 10);
            g.DrawString($"{paiement.Montant:N0} ", headerFont, System.Drawing.Brushes.Green, rightMargin - 150, yPos + 10);
            yPos += 50;

            // Signature
            g.DrawString("Signature:", normalFont, primaryColor, rightMargin - 150, yPos);
            g.DrawLine(new System.Drawing.Pen(System.Drawing.Color.Black, 1), rightMargin - 150, yPos + 20, rightMargin, yPos + 20);

            yPos += 40;

            // Pied de page
            System.Drawing.StringFormat footerFormat = new System.Drawing.StringFormat
            {
                Alignment = System.Drawing.StringAlignment.Center,
                LineAlignment = System.Drawing.StringAlignment.Far
            };

            g.DrawString(parametres.Slogan, smallFont, secondaryColor,
                        new System.Drawing.RectangleF(leftMargin, yPos, e.MarginBounds.Width, 20), footerFormat);
            yPos += 20;

            string footerInfo = $"{parametres.Ville}, le {DateTime.Today:dd/MM/yyyy} | RC: {parametres.RegistreCommerce} | NIF: {parametres.NumFiscal}";
            g.DrawString(footerInfo, smallFont, secondaryColor,
                        new System.Drawing.RectangleF(leftMargin, yPos, e.MarginBounds.Width, 20), footerFormat);
        }

        private void ExporterEnPDF(Paiement paiement, ParametreInstitution parametres)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Fichiers PDF (*.pdf)|*.pdf";
                saveDialog.FileName = $"Reçu_{paiement.CodeRecu}.pdf";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    // Format de page A4 avec marges
                    Document doc = new Document(PageSize.A4, 40, 40, 60, 40);

                    try
                    {
                        PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(saveDialog.FileName, FileMode.Create));
                        doc.Open();

                        // Police de base
                        BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);

                        // Polices personnalisées
                        Font titleFont = new Font(bf, 18, Font.BOLD, new BaseColor(0, 0, 139)); // DarkBlue
                        Font headerFont = new Font(bf, 14, Font.BOLD, new BaseColor(47, 79, 79)); // DarkSlateGray
                        Font normalFont = new Font(bf, 12, Font.NORMAL, BaseColor.BLACK);
                        Font smallFont = new Font(bf, 10, Font.NORMAL, new BaseColor(47, 79, 79));
                        Font amountFont = new Font(bf, 14, Font.BOLD, BaseColor.BLACK);

                        // En-tête avec cadre
                        PdfPTable headerTable = new PdfPTable(1);
                        headerTable.WidthPercentage = 100;
                        headerTable.DefaultCell.Border = iTextSharp.text.Rectangle.BOX;
                        headerTable.DefaultCell.BorderColor = new BaseColor(0, 0, 139);
                        headerTable.DefaultCell.BorderWidth = 1.5f;
                        headerTable.DefaultCell.BackgroundColor = new BaseColor(245, 245, 245); // WhiteSmoke
                        headerTable.DefaultCell.Padding = 10;

                        // Logo et informations de l'institution
                        PdfPCell headerCell = new PdfPCell();
                        headerCell.Border = Rectangle.NO_BORDER;
                        headerCell.Padding = 5;

                        // Tableau pour logo + texte
                        PdfPTable innerTable = new PdfPTable(parametres.Logo != null ? 2 : 1);
                        innerTable.WidthPercentage = 100;

                        if (parametres.Logo != null)
                        {
                            // Logo
                            using (MemoryStream ms = new MemoryStream())
                            {
                                parametres.Logo.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                                PdfImage logo = PdfImage.GetInstance(ms.ToArray());
                                logo.ScaleToFit(80, 80);

                                PdfPCell logoCell = new PdfPCell(logo);
                                logoCell.HorizontalAlignment = Element.ALIGN_CENTER;
                                logoCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                                logoCell.Border = Rectangle.NO_BORDER;
                                innerTable.AddCell(logoCell);
                            }
                        }

                        // Informations texte
                        PdfPCell textCell = new PdfPCell();
                        textCell.Border = Rectangle.NO_BORDER;

                        // Nom de l'institution
                        Paragraph institutionName = new Paragraph(parametres.NomEntreprise.ToUpper(), titleFont);
                        institutionName.Alignment = Element.ALIGN_CENTER;
                        textCell.AddElement(institutionName);

                        // Type d'établissement
                        Paragraph institutionType = new Paragraph(parametres.TypeSociete, headerFont);
                        institutionType.Alignment = Element.ALIGN_CENTER;
                        textCell.AddElement(institutionType);

                        // Adresse
                        Paragraph address = new Paragraph(parametres.Adresse, normalFont);
                        address.Alignment = Element.ALIGN_CENTER;
                        textCell.AddElement(address);

                        // Contacts
                        string contacts = $"Tél: {parametres.Telephone} | Email: {parametres.Email} | {parametres.SiteWeb}";
                        Paragraph contactInfo = new Paragraph(contacts, smallFont);
                        contactInfo.Alignment = Element.ALIGN_CENTER;
                        textCell.AddElement(contactInfo);

                        innerTable.AddCell(textCell);
                        headerCell.AddElement(innerTable);
                        headerTable.AddCell(headerCell);
                        doc.Add(headerTable);

                        // Titre du document
                        Paragraph docTitle = new Paragraph("REÇU DE PAIEMENT", titleFont);
                        docTitle.Alignment = Element.ALIGN_CENTER;
                        docTitle.SpacingAfter = 20f;

                        // Ligne décorative
                        Paragraph line = new Paragraph(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(1.5f, 100f,
                            new BaseColor(218, 165, 32), Element.ALIGN_CENTER, -1)));
                        line.SpacingAfter = 15f;

                        doc.Add(docTitle);
                        doc.Add(line);

                        // Tableau des informations
                        PdfPTable infoTable = new PdfPTable(2);
                        infoTable.WidthPercentage = 100;
                        infoTable.SetWidths(new float[] { 30, 70 });
                        infoTable.SpacingAfter = 15f;

                        // Numéro de reçu
                        AddInfoRow(infoTable, "Numéro:", paiement.CodeRecu, headerFont, normalFont);

                        // Date
                        AddInfoRow(infoTable, "Date:", paiement.Date.ToString("dd/MM/yyyy"), headerFont, normalFont);

                        // Séparateur
                        AddSeparatorRow(infoTable);

                        // Titre section élève
                        PdfPCell studentTitleCell = new PdfPCell(new Phrase("INFORMATIONS ÉLÈVE", headerFont));
                        studentTitleCell.Colspan = 2;
                        studentTitleCell.Border = Rectangle.NO_BORDER;
                        studentTitleCell.PaddingBottom = 10f;
                        infoTable.AddCell(studentTitleCell);

                        // Informations élève
                        AddInfoRow(infoTable, "Nom:", paiement.EleveNom, headerFont, normalFont);
                        AddInfoRow(infoTable, "Code:", paiement.CodeEleve, headerFont, normalFont);
                        AddInfoRow(infoTable, "Classe:", paiement.Classe, headerFont, normalFont);
                        AddInfoRow(infoTable, "Option:", paiement.Option, headerFont, normalFont);

                        // Séparateur
                        AddSeparatorRow(infoTable);

                        // Montant
                        PdfPCell amountLabelCell = new PdfPCell(new Phrase("MONTANT PAYÉ:", headerFont));
                        amountLabelCell.Border = Rectangle.NO_BORDER;
                        infoTable.AddCell(amountLabelCell);

                        PdfPCell amountValueCell = new PdfPCell(new Phrase(
     $"{paiement.Montant:N0} FC",
     new Font(bf, 14, Font.BOLD, new BaseColor(0, 128, 0))));// Juste "FC" en vert

                        doc.Add(infoTable);

                        // Signature
                        Paragraph signature = new Paragraph("Signature: ___________________________", normalFont);
                        signature.Alignment = Element.ALIGN_RIGHT;
                        signature.SpacingBefore = 30f;
                        doc.Add(signature);

                        // Pied de page
                        Paragraph footer = new Paragraph();
                        footer.Add(new Chunk(new iTextSharp.text.pdf.draw.LineSeparator(0.5f, 100f,
                            BaseColor.LIGHT_GRAY, Element.ALIGN_CENTER, -1)));
                        footer.Add(new Paragraph(parametres.Slogan, smallFont) { Alignment = Element.ALIGN_CENTER });

                        string footerInfo = $"{parametres.Ville}, le {DateTime.Today:dd/MM/yyyy} | RC: {parametres.RegistreCommerce} | NIF: {parametres.NumFiscal}";
                        footer.Add(new Paragraph(footerInfo, smallFont) { Alignment = Element.ALIGN_CENTER });

                        footer.SpacingBefore = 40f;
                        doc.Add(footer);
                    }
                    finally
                    {
                        doc.Close();
                    }

                    MessageBox.Show($"Reçu exporté avec succès sous:\n{saveDialog.FileName}", "Export PDF",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void AddInfoRow(PdfPTable table, string label, string value, Font labelFont, Font valueFont)
        {
            PdfPCell labelCell = new PdfPCell(new Phrase(label, labelFont));
            //labelCell.Border = System.Drawing.Rectangle.NO_BORDER;
            labelCell.PaddingBottom = 5f;
            table.AddCell(labelCell);

            PdfPCell valueCell = new PdfPCell(new Phrase(value, valueFont));
            valueCell.Border = Rectangle.NO_BORDER;
            valueCell.PaddingBottom = 5f;
            table.AddCell(valueCell);
        }

        private void AddSeparatorRow(PdfPTable table)
        {
            PdfPCell separatorCell = new PdfPCell(new Phrase(new Chunk(
                new iTextSharp.text.pdf.draw.LineSeparator(0.5f, 100f, BaseColor.LIGHT_GRAY, Element.ALIGN_CENTER, -1))));
            separatorCell.Colspan = 2;
            separatorCell.Border = Rectangle.NO_BORDER;
            separatorCell.PaddingTop = 5f;
            separatorCell.PaddingBottom = 10f;
            table.AddCell(separatorCell);
        }
    }

    public class Paiement
    {
        public int Id { get; set; }
        public decimal Montant { get; set; }
        public DateTime Date { get; set; }
        public string CodeRecu { get; set; }
        public string EleveNom { get; set; }
        public string CodeEleve { get; set; }
        public string Classe { get; set; }
        public string Option { get; set; }
    }

    public class ParametreInstitution
    {
        public string NomEntreprise { get; set; } = "Nom de l'institution";
        public string Adresse { get; set; } = "Adresse";
        public string TypeSociete { get; set; } = "Établissement scolaire";
        public string Email { get; set; } = "contact@ecole.com";
        public string Telephone { get; set; } = "+243 XX XXX XX XX";
        public string SiteWeb { get; set; } = "www.ecole.com";
        public string Fax { get; set; } = "";
        public Image Logo { get; set; }
        public string Slogan { get; set; } = "L'excellence éducative";
        public string RegistreCommerce { get; set; } = "RC/12345";
        public string NumFiscal { get; set; } = "ID123456789";
        public string Ville { get; set; } = "Ville";
        public string Pays { get; set; } = "Pays";
    }
}



