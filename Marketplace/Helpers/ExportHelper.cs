using System;
using System.Collections.Generic;
using System.IO;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Xceed.Document.NET;
using Xceed.Words.NET;
using PdfFont = iTextSharp.text.Font;

namespace Marketplace.Helpers
{
    public static class ExportHelper
    {
        public static void ExportToExcel(string filePath, List<Products> products)
        {
            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Отчет Маркетплейса");

                ws.Cell(1, 1).Value = $"Отчет по товарам маркетплейса от {DateTime.Now:dd.MM.yyyy HH:mm}";
                ws.Cell(1, 1).Style.Font.Bold = true;
                ws.Cell(1, 1).Style.Font.FontSize = 14;

                string[] headers = { "Артикул", "Наименование", "Категория", "Продавец", "Цена (₽)", "Скидка (%)", "Цена со скидкой (₽)", "Остаток (шт.)" };
                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = ws.Cell(3, i + 1);
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#5B21B6");
                    cell.Style.Font.FontColor = XLColor.White;
                }

                int row = 4;
                foreach (var p in products)
                {
                    ws.Cell(row, 1).Value = p.Article;
                    ws.Cell(row, 2).Value = p.Title;
                    ws.Cell(row, 3).Value = p.Categories?.CategoryName ?? "-";
                    ws.Cell(row, 4).Value = p.Sellers?.SellerName ?? "-";
                    ws.Cell(row, 5).Value = p.Price;
                    ws.Cell(row, 6).Value = p.Discount;
                    ws.Cell(row, 7).Value = p.FinalPrice;
                    ws.Cell(row, 8).Value = p.StockQuantity;
                    row++;
                }

                ws.Cell(row + 1, 1).Value = $"Всего позиций: {products.Count}";
                ws.Cell(row + 1, 1).Style.Font.Bold = true;

                ws.Columns().AdjustToContents();
                workbook.SaveAs(filePath);
            }
        }

        public static void ExportToDocx(string filePath, List<Products> products)
        {
            using (var doc = DocX.Create(filePath))
            {
                doc.InsertParagraph($"Отчет по товарам маркетплейса ({DateTime.Now:dd.MM.yyyy HH:mm})")
                   .FontSize(16)
                   .Bold()
                   .SpacingAfter(12);

                var table = doc.AddTable(products.Count + 1, 6);
                table.Design = TableDesign.ColorfulList;

                string[] headers = { "Артикул", "Наименование", "Категория", "Цена (₽)", "Скидка", "Остаток" };
                for (int i = 0; i < headers.Length; i++)
                {
                    table.Rows[0].Cells[i].Paragraphs[0].Append(headers[i]).Bold();
                }

                for (int i = 0; i < products.Count; i++)
                {
                    var p = products[i];
                    table.Rows[i + 1].Cells[0].Paragraphs[0].Append(p.Article);
                    table.Rows[i + 1].Cells[1].Paragraphs[0].Append(p.Title);
                    table.Rows[i + 1].Cells[2].Paragraphs[0].Append(p.Categories?.CategoryName ?? "-");
                    table.Rows[i + 1].Cells[3].Paragraphs[0].Append($"{p.FinalPrice:N2}");
                    table.Rows[i + 1].Cells[4].Paragraphs[0].Append($"{p.Discount}%");
                    table.Rows[i + 1].Cells[5].Paragraphs[0].Append($"{p.StockQuantity} шт.");
                }

                doc.InsertTable(table);
                doc.InsertParagraph($"\nИтого наименований в каталоге: {products.Count}").Bold();
                doc.Save();
            }
        }

        public static void ExportToPdf(string filePath, List<Products> products)
        {
            string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
            BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
            PdfFont titleFont = new PdfFont(baseFont, 14, PdfFont.BOLD);
            PdfFont headerFont = new PdfFont(baseFont, 10, PdfFont.BOLD, BaseColor.WHITE);
            PdfFont cellFont = new PdfFont(baseFont, 9, PdfFont.NORMAL);

            using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            {
                var doc = new iTextSharp.text.Document(PageSize.A4.Rotate(), 25, 25, 25, 25);
                PdfWriter.GetInstance(doc, fs);
                doc.Open();

                doc.Add(new iTextSharp.text.Paragraph($"Отчет по товарам маркетплейса от {DateTime.Now:dd.MM.yyyy HH:mm}\n\n", titleFont));

                PdfPTable table = new PdfPTable(6) { WidthPercentage = 100 };
                table.SetWidths(new float[] { 14f, 32f, 18f, 14f, 10f, 12f });

                string[] headers = { "Артикул", "Наименование", "Категория", "Итоговая цена", "Скидка", "Остаток" };
                foreach (var h in headers)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(h, headerFont))
                    {
                        BackgroundColor = new BaseColor(91, 33, 182),
                        Padding = 6
                    };
                    table.AddCell(cell);
                }

                foreach (var p in products)
                {
                    table.AddCell(new PdfPCell(new Phrase(p.Article, cellFont)) { Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase(p.Title, cellFont)) { Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase(p.Categories?.CategoryName ?? "-", cellFont)) { Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase($"{p.FinalPrice:N2} ₽", cellFont)) { Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase($"{p.Discount}%", cellFont)) { Padding = 5 });
                    table.AddCell(new PdfPCell(new Phrase($"{p.StockQuantity} шт.", cellFont)) { Padding = 5 });
                }

                doc.Add(table);
                doc.Add(new iTextSharp.text.Paragraph($"\nВсего товаров в отчете: {products.Count}", cellFont));
                doc.Close();
            }
        }
    }
}
