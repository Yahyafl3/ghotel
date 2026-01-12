using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace Ghotel.Services
{
    public class ExportService
    {
        // Couleurs modernes (Bleu)
        private static readonly BaseColor PrimaryBlue = new BaseColor(14, 165, 233);      // #0ea5e9
        private static readonly BaseColor DarkBlue = new BaseColor(2, 132, 199);          // #0284c7
        private static readonly BaseColor LightBlue = new BaseColor(224, 242, 254);       // #e0f2fe
        private static readonly BaseColor TextDark = new BaseColor(31, 41, 55);           // #1f2937
        private static readonly BaseColor TextGray = new BaseColor(107, 114, 128);        // #6b7280
        private static readonly BaseColor BorderGray = new BaseColor(229, 231, 235);      // #e5e7eb

        // Export en PDF moderne
        public static byte[] ExportToPdf(string title, List<string> headers, List<List<string>> rows)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                // Document avec marges personnalisées
                Document doc = new Document(PageSize.A4, 40, 40, 60, 60);
                PdfWriter writer = PdfWriter.GetInstance(doc, ms);
                doc.Open();

                // === EN-TÊTE DU DOCUMENT ===
                // Logo/Icône (simulé avec texte stylisé)
                Paragraph logo = new Paragraph("GHOTEL");
                logo.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 24, PrimaryBlue);
                logo.Alignment = Element.ALIGN_CENTER;
                doc.Add(logo);

                Paragraph subtitle = new Paragraph("Système de Gestion Hôtelière");
                subtitle.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, TextGray);
                subtitle.Alignment = Element.ALIGN_CENTER;
                subtitle.SpacingAfter = 20;
                doc.Add(subtitle);

                // Ligne de séparation
                PdfPTable separatorLine = new PdfPTable(1);
                separatorLine.WidthPercentage = 100;
                PdfPCell lineCell = new PdfPCell();
                lineCell.BackgroundColor = PrimaryBlue;
                lineCell.FixedHeight = 3f;
                lineCell.Border = Rectangle.NO_BORDER;
                separatorLine.AddCell(lineCell);
                separatorLine.SpacingAfter = 20;
                doc.Add(separatorLine);

                // === TITRE DU RAPPORT ===
                Paragraph titlePara = new Paragraph(title);
                titlePara.Alignment = Element.ALIGN_LEFT;
                titlePara.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, TextDark);
                titlePara.SpacingAfter = 5;
                doc.Add(titlePara);

                // Date et heure
                Paragraph datePara = new Paragraph($"Généré le {DateTime.Now:dd/MM/yyyy} à {DateTime.Now:HH:mm}");
                datePara.Font = FontFactory.GetFont(FontFactory.HELVETICA, 10, TextGray);
                datePara.SpacingAfter = 20;
                doc.Add(datePara);

                // === TABLEAU MODERNE ===
                PdfPTable table = new PdfPTable(headers.Count);
                table.WidthPercentage = 100;
                table.SpacingBefore = 10;
                table.SpacingAfter = 20;

                // Style des en-têtes (gradient simulé avec couleur unie)
                foreach (var header in headers)
                {
                    PdfPCell headerCell = new PdfPCell(new Phrase(header));
                    headerCell.BackgroundColor = PrimaryBlue;
                    headerCell.BorderColor = DarkBlue;
                    headerCell.BorderWidth = 1.5f;
                    headerCell.Padding = 10;
                    headerCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    headerCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    
                    Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, new BaseColor(255, 255, 255));
                    headerCell.Phrase = new Phrase(header, headerFont);
                    
                    table.AddCell(headerCell);
                }

                // Lignes du tableau avec alternance de couleurs
                bool isAlternate = false;
                foreach (var row in rows)
                {
                    foreach (var cellText in row)
                    {
                        PdfPCell dataCell = new PdfPCell(new Phrase(cellText ?? ""));
                        
                        // Alternance de couleurs pour meilleure lisibilité
                        dataCell.BackgroundColor = isAlternate ? LightBlue : new BaseColor(255, 255, 255);
                        dataCell.BorderColor = BorderGray;
                        dataCell.BorderWidth = 0.5f;
                        dataCell.Padding = 8;
                        dataCell.HorizontalAlignment = Element.ALIGN_LEFT;
                        dataCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                        
                        Font cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, TextDark);
                        dataCell.Phrase = new Phrase(cellText ?? "", cellFont);
                        
                        table.AddCell(dataCell);
                    }
                    isAlternate = !isAlternate;
                }

                doc.Add(table);

                // === STATISTIQUES ===
                Paragraph stats = new Paragraph($"Total d'enregistrements : {rows.Count}");
                stats.Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, TextDark);
                stats.SpacingBefore = 10;
                doc.Add(stats);

                // === PIED DE PAGE ===
                // Ligne de séparation
                PdfPTable footerLine = new PdfPTable(1);
                footerLine.WidthPercentage = 100;
                footerLine.SpacingBefore = 30;
                PdfPCell footerLineCell = new PdfPCell();
                footerLineCell.BackgroundColor = BorderGray;
                footerLineCell.FixedHeight = 1f;
                footerLineCell.Border = Rectangle.NO_BORDER;
                footerLine.AddCell(footerLineCell);
                doc.Add(footerLine);

                // Informations du pied de page
                Paragraph footer = new Paragraph("Ghotel - Système de Gestion Hôtelière | www.ghotel.com");
                footer.Font = FontFactory.GetFont(FontFactory.HELVETICA, 9, TextGray);
                footer.Alignment = Element.ALIGN_CENTER;
                footer.SpacingBefore = 10;
                doc.Add(footer);

                Paragraph pageNumber = new Paragraph($"Page 1 | Document confidentiel");
                pageNumber.Font = FontFactory.GetFont(FontFactory.HELVETICA, 8, TextGray);
                pageNumber.Alignment = Element.ALIGN_CENTER;
                doc.Add(pageNumber);

                doc.Close();
                return ms.ToArray();
            }
        }

        // Export en Excel (CSV) amélioré
        public static byte[] ExportToExcel(string title, List<string> headers, List<List<string>> rows)
        {
            StringBuilder sb = new StringBuilder();

            // En-tête stylisé
            sb.AppendLine("=== GHOTEL - SYSTÈME DE GESTION HÔTELIÈRE ===");
            sb.AppendLine();
            sb.AppendLine(title);
            sb.AppendLine($"Généré le : {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            sb.AppendLine($"Total d'enregistrements : {rows.Count}");
            sb.AppendLine();
            sb.AppendLine("".PadRight(80, '='));
            sb.AppendLine();

            // En-têtes
            sb.AppendLine(string.Join(",", headers.Select(h => $"\"{h ?? ""}\"")));

            // Lignes
            foreach (var row in rows)
            {
                sb.AppendLine(string.Join(",", row.Select(cell => $"\"{cell ?? ""}\"")));
            }

            // Pied de page
            sb.AppendLine();
            sb.AppendLine("".PadRight(80, '='));
            sb.AppendLine("Ghotel - www.ghotel.com");
            sb.AppendLine("Document confidentiel");

            return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        }
    }
}
