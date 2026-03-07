using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Diploma1.Application.StoreModels;
using OfficeOpenXml;

namespace Diploma1.Web.Services;

public class ReportService
{
    private static bool _epplusInitialized;

    private static void EnsureEpplusLicense()
    {
        if (_epplusInitialized)
            return;

        ExcelPackage.License.SetNonCommercialPersonal("Diploma1");
        _epplusInitialized = true;
    }

    public byte[] GenerateWordReport(List<AttestationReportData> data)
    {
        using var ms = new MemoryStream();
        using (var doc = WordprocessingDocument.Create(ms, WordprocessingDocumentType.Document))
        {
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new Document();
            var body = mainPart.Document.AppendChild(new Body());

            body.Append(CreateParagraph("РЕСПУБЛИКА БЕЛАРУСЬ", JustificationValues.Center, true));
            body.Append(CreateParagraph("Система охраны труда", JustificationValues.Center, true));
            body.Append(CreateParagraph("ОТЧЕТ ПО АТТЕСТАЦИЯМ", JustificationValues.Center, true));
            body.Append(CreateParagraph($"Дата формирования: {DateTime.Now:dd.MM.yyyy}", JustificationValues.Center));
            body.Append(CreateParagraph("Форма документа оформлена в стиле требований ГОСТ РБ (служебный отчет).", JustificationValues.Both));

            // Таблица
            var table = new Table();
            ApplyGostTableStyle(table);
            var headerRow = new TableRow();
            headerRow.Append(new TableCell(CreateParagraph("ФИО", JustificationValues.Center, true)));
            headerRow.Append(new TableCell(CreateParagraph("Дата", JustificationValues.Center, true)));
            headerRow.Append(new TableCell(CreateParagraph("Статус", JustificationValues.Center, true)));
            table.Append(headerRow);

            foreach (var item in data)
            {
                var row = new TableRow();
                row.Append(new TableCell(CreateParagraph(item.EmployeeName, JustificationValues.Center)));
                row.Append(new TableCell(CreateParagraph(item.Date.ToString("dd.MM.yyyy"), JustificationValues.Center)));
                row.Append(new TableCell(CreateParagraph(item.Status, JustificationValues.Center)));
                table.Append(row);
            }

            body.Append(table);
            AddGostSignatureFooter(mainPart, "Подпись ответственного: __________________");
        }
        return ms.ToArray();
    }

    public byte[] GenerateExcelReport(List<AttestationReportData> data)
    {
        EnsureEpplusLicense();
        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Аттестации");

        worksheet.Cells[1, 1].Value = "РЕСПУБЛИКА БЕЛАРУСЬ";
        worksheet.Cells[2, 1].Value = "Система охраны труда";
        worksheet.Cells[3, 1].Value = "ОТЧЕТ ПО АТТЕСТАЦИЯМ";
        worksheet.Cells[4, 1].Value = $"Дата формирования: {DateTime.Now:dd.MM.yyyy}";

        worksheet.Cells[6, 1].Value = "ФИО";
        worksheet.Cells[6, 2].Value = "Дата";
        worksheet.Cells[6, 3].Value = "Статус";

        using (var range = worksheet.Cells[1, 1, 1, 3]) range.Merge = true;
        using (var range = worksheet.Cells[2, 1, 2, 3]) range.Merge = true;
        using (var range = worksheet.Cells[3, 1, 3, 3]) range.Merge = true;
        using (var range = worksheet.Cells[4, 1, 4, 3]) range.Merge = true;

        worksheet.Cells[1, 1, 4, 3].Style.Font.Bold = true;
        worksheet.Cells[1, 1, 4, 3].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
        worksheet.Cells[6, 1, 6, 3].Style.Font.Bold = true;

        for (int i = 0; i < data.Count; i++)
        {
            worksheet.Cells[i + 7, 1].Value = data[i].EmployeeName;
            worksheet.Cells[i + 7, 2].Value = data[i].Date.ToString("dd.MM.yyyy");
            worksheet.Cells[i + 7, 3].Value = data[i].Status;
        }

        worksheet.Cells.AutoFitColumns();

        return package.GetAsByteArray();
    }

    public byte[] GenerateBriefingWordReport(BriefingReportData data)
    {
        using var ms = new MemoryStream();
        using (var doc = WordprocessingDocument.Create(ms, WordprocessingDocumentType.Document))
        {
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new Document();
            var body = mainPart.Document.AppendChild(new Body());

            body.Append(CreateParagraph("РЕСПУБЛИКА БЕЛАРУСЬ", JustificationValues.Center, true));
            body.Append(CreateParagraph("Система охраны труда", JustificationValues.Center, true));
            body.Append(CreateParagraph("ОТЧЕТ О ПРОВЕДЕНИИ ИНСТРУКТАЖА", JustificationValues.Center, true));

            var infoTable = new Table();
            ApplyGostTableStyle(infoTable);
            infoTable.Append(CreatePairRow("Тема", data.Title));
            infoTable.Append(CreatePairRow("Отдел", data.Department));
            infoTable.Append(CreatePairRow("Дата", data.Date.ToString("dd.MM.yyyy")));
            infoTable.Append(CreatePairRow("Ответственный", data.Instructor));
            if (data.CompletedAt.HasValue)
            {
                infoTable.Append(CreatePairRow("Завершен", data.CompletedAt.Value.ToString("dd.MM.yyyy HH:mm")));
            }
            if (!string.IsNullOrWhiteSpace(data.CompletedBy))
            {
                infoTable.Append(CreatePairRow("Отметил завершение", data.CompletedBy));
            }
            body.Append(infoTable);
            body.Append(CreateParagraph($"Сформирован: {DateTime.Now:dd.MM.yyyy HH:mm}", JustificationValues.Both));
            AddGostSignatureFooter(mainPart, "Подпись ответственного: __________________");
        }

        return ms.ToArray();
    }

    private static Paragraph CreateParagraph(string text, JustificationValues align, bool bold = false)
    {
        var p = new Paragraph();
        p.Append(new ParagraphProperties(new Justification { Val = align }));

        var run = new Run();
        var runProperties = new RunProperties(
            new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman" },
            new DocumentFormat.OpenXml.Wordprocessing.FontSize { Val = "28" },
            new Color { Val = "000000" });

        if (bold)
            runProperties.Append(new Bold());

        run.Append(runProperties);
        run.Append(new Text(text));
        p.Append(run);
        return p;
    }

    private static TableRow CreatePairRow(string title, string value)
    {
        var row = new TableRow();
        row.Append(new TableCell(CreateParagraph(title, JustificationValues.Center, true)));
        row.Append(new TableCell(CreateParagraph(value, JustificationValues.Center)));
        return row;
    }

    public byte[] GenerateBriefingsExcelReport(List<BriefingItem> data)
    {
        EnsureEpplusLicense();
        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Проведенные инструктажи");

        ws.Cells[1, 1].Value = "РЕСПУБЛИКА БЕЛАРУСЬ";
        ws.Cells[2, 1].Value = "Система охраны труда";
        ws.Cells[3, 1].Value = "ОТЧЕТ О ПРОВЕДЕННЫХ ИНСТРУКТАЖАХ";
        ws.Cells[4, 1].Value = $"Дата формирования: {DateTime.Now:dd.MM.yyyy}";

        ws.Cells[6, 1].Value = "Тема";
        ws.Cells[6, 2].Value = "Отдел";
        ws.Cells[6, 3].Value = "Дата";
        ws.Cells[6, 4].Value = "Ответственный";
        ws.Cells[6, 5].Value = "Завершен";
        ws.Cells[6, 6].Value = "Кем завершен";

        using (var range = ws.Cells[1, 1, 1, 6]) range.Merge = true;
        using (var range = ws.Cells[2, 1, 2, 6]) range.Merge = true;
        using (var range = ws.Cells[3, 1, 3, 6]) range.Merge = true;
        using (var range = ws.Cells[4, 1, 4, 6]) range.Merge = true;

        ws.Cells[1, 1, 4, 6].Style.Font.Bold = true;
        ws.Cells[1, 1, 4, 6].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
        ws.Cells[6, 1, 6, 6].Style.Font.Bold = true;

        for (var i = 0; i < data.Count; i++)
        {
            var row = i + 7;
            ws.Cells[row, 1].Value = data[i].Title;
            ws.Cells[row, 2].Value = data[i].Department;
            ws.Cells[row, 3].Value = data[i].Date.ToString("dd.MM.yyyy");
            ws.Cells[row, 4].Value = data[i].Instructor;
            ws.Cells[row, 5].Value = data[i].CompletedAt?.ToString("dd.MM.yyyy HH:mm");
            ws.Cells[row, 6].Value = data[i].CompletedBy;
        }

        ws.Cells.AutoFitColumns();
        return package.GetAsByteArray();
    }

    public byte[] GenerateMedicalCommissionsWordReport(List<MedicalCommissionItem> data)
    {
        using var ms = new MemoryStream();
        using (var doc = WordprocessingDocument.Create(ms, WordprocessingDocumentType.Document))
        {
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new Document(new Body());
            var body = mainPart.Document.Body!;

            body.Append(CreateParagraph("РЕСПУБЛИКА БЕЛАРУСЬ", JustificationValues.Center, true));
            body.Append(CreateParagraph("ОТЧЕТ ПО МЕДИЦИНСКИМ КОМИССИЯМ", JustificationValues.Center, true));

            var table = new Table();
            ApplyGostTableStyle(table);
            var header = new TableRow();
            header.Append(new TableCell(CreateParagraph("Сотрудник", JustificationValues.Center, true)));
            header.Append(new TableCell(CreateParagraph("Рабочее место", JustificationValues.Center, true)));
            header.Append(new TableCell(CreateParagraph("Врач", JustificationValues.Center, true)));
            header.Append(new TableCell(CreateParagraph("Дата", JustificationValues.Center, true)));
            header.Append(new TableCell(CreateParagraph("Срок до", JustificationValues.Center, true)));
            header.Append(new TableCell(CreateParagraph("Результат", JustificationValues.Center, true)));
            table.Append(header);

            foreach (var m in data)
            {
                var row = new TableRow();
                row.Append(new TableCell(CreateParagraph(m.EmployeeName, JustificationValues.Center)));
                row.Append(new TableCell(CreateParagraph(m.WorkplaceName, JustificationValues.Center)));
                row.Append(new TableCell(CreateParagraph(m.DoctorName, JustificationValues.Center)));
                row.Append(new TableCell(CreateParagraph(m.CommissionDate.ToString("dd.MM.yyyy"), JustificationValues.Center)));
                row.Append(new TableCell(CreateParagraph(m.NextDueDate.ToString("dd.MM.yyyy"), JustificationValues.Center)));
                row.Append(new TableCell(CreateParagraph(m.Result, JustificationValues.Center)));
                table.Append(row);
            }

            body.Append(table);
            AddGostSignatureFooter(mainPart, "Подпись ответственного: __________________");
        }

        return ms.ToArray();
    }

    public byte[] GenerateMedicalCommissionsExcelReport(List<MedicalCommissionItem> data)
    {
        EnsureEpplusLicense();
        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Медкомиссии");
        ws.Cells[1, 1].Value = "ОТЧЕТ ПО МЕДИЦИНСКИМ КОМИССИЯМ";
        ws.Cells[2, 1].Value = "Сотрудник";
        ws.Cells[2, 2].Value = "Рабочее место";
        ws.Cells[2, 3].Value = "Врач";
        ws.Cells[2, 4].Value = "Дата";
        ws.Cells[2, 5].Value = "Срок до";
        ws.Cells[2, 6].Value = "Результат";
        ws.Cells[1, 1, 1, 6].Merge = true;
        ws.Cells[1, 1, 2, 6].Style.Font.Bold = true;
        for (var i = 0; i < data.Count; i++)
        {
            var r = i + 3;
            ws.Cells[r, 1].Value = data[i].EmployeeName;
            ws.Cells[r, 2].Value = data[i].WorkplaceName;
            ws.Cells[r, 3].Value = data[i].DoctorName;
            ws.Cells[r, 4].Value = data[i].CommissionDate.ToString("dd.MM.yyyy");
            ws.Cells[r, 5].Value = data[i].NextDueDate.ToString("dd.MM.yyyy");
            ws.Cells[r, 6].Value = data[i].Result;
        }
        ws.Cells.AutoFitColumns();
        return package.GetAsByteArray();
    }

    public byte[] GeneratePpeInventoryWordReport(List<PpeInventoryItem> data)
    {
        using var ms = new MemoryStream();
        using (var doc = WordprocessingDocument.Create(ms, WordprocessingDocumentType.Document))
        {
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new Document(new Body());
            var body = mainPart.Document.Body!;

            body.Append(CreateParagraph("РЕСПУБЛИКА БЕЛАРУСЬ", JustificationValues.Center, true));
            body.Append(CreateParagraph("ОТЧЕТ ОБ ИНВЕНТАРИЗАЦИИ СИЗ", JustificationValues.Center, true));

            var table = new Table();
            ApplyGostTableStyle(table);
            var header = new TableRow();
            header.Append(new TableCell(CreateParagraph("Отдел", JustificationValues.Center, true)));
            header.Append(new TableCell(CreateParagraph("Ответственный", JustificationValues.Center, true)));
            header.Append(new TableCell(CreateParagraph("Дата", JustificationValues.Center, true)));
            header.Append(new TableCell(CreateParagraph("Всего", JustificationValues.Center, true)));
            header.Append(new TableCell(CreateParagraph("Негодных", JustificationValues.Center, true)));
            header.Append(new TableCell(CreateParagraph("Заключение", JustificationValues.Center, true)));
            table.Append(header);

            foreach (var p in data)
            {
                var row = new TableRow();
                row.Append(new TableCell(CreateParagraph(p.Department, JustificationValues.Center)));
                row.Append(new TableCell(CreateParagraph(p.ResponsibleName, JustificationValues.Center)));
                row.Append(new TableCell(CreateParagraph(p.InventoryDate.ToString("dd.MM.yyyy"), JustificationValues.Center)));
                row.Append(new TableCell(CreateParagraph(p.TotalItems.ToString(), JustificationValues.Center)));
                row.Append(new TableCell(CreateParagraph(p.DefectiveItems.ToString(), JustificationValues.Center)));
                row.Append(new TableCell(CreateParagraph(p.Conclusion, JustificationValues.Center)));
                table.Append(row);
            }

            body.Append(table);
            AddGostSignatureFooter(mainPart, "Подпись ответственного: __________________");
        }

        return ms.ToArray();
    }

    public byte[] GeneratePpeInventoryExcelReport(List<PpeInventoryItem> data)
    {
        EnsureEpplusLicense();
        using var package = new ExcelPackage();
        var ws = package.Workbook.Worksheets.Add("Инвентаризация СИЗ");
        ws.Cells[1, 1].Value = "ОТЧЕТ ОБ ИНВЕНТАРИЗАЦИИ СИЗ";
        ws.Cells[2, 1].Value = "Отдел";
        ws.Cells[2, 2].Value = "Ответственный";
        ws.Cells[2, 3].Value = "Дата";
        ws.Cells[2, 4].Value = "Всего";
        ws.Cells[2, 5].Value = "Негодных";
        ws.Cells[2, 6].Value = "Заключение";
        ws.Cells[1, 1, 1, 6].Merge = true;
        ws.Cells[1, 1, 2, 6].Style.Font.Bold = true;
        for (var i = 0; i < data.Count; i++)
        {
            var r = i + 3;
            ws.Cells[r, 1].Value = data[i].Department;
            ws.Cells[r, 2].Value = data[i].ResponsibleName;
            ws.Cells[r, 3].Value = data[i].InventoryDate.ToString("dd.MM.yyyy");
            ws.Cells[r, 4].Value = data[i].TotalItems;
            ws.Cells[r, 5].Value = data[i].DefectiveItems;
            ws.Cells[r, 6].Value = data[i].Conclusion;
        }
        ws.Cells.AutoFitColumns();
        return package.GetAsByteArray();
    }

    private static void ApplyGostTableStyle(Table table)
    {
        table.AppendChild(new TableProperties(
            new TableJustification { Val = TableRowAlignmentValues.Center },
            new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct },
            new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 8 },
                new BottomBorder { Val = BorderValues.Single, Size = 8 },
                new LeftBorder { Val = BorderValues.Single, Size = 8 },
                new RightBorder { Val = BorderValues.Single, Size = 8 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 8 },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 8 })));
    }

    private static void AddGostSignatureFooter(MainDocumentPart mainPart, string text)
    {
        var footerPart = mainPart.AddNewPart<FooterPart>();
        var footer = new Footer();
        footer.Append(CreateParagraph(text, JustificationValues.Center));
        footerPart.Footer = footer;

        var sectionProps = mainPart.Document.Body?.Elements<SectionProperties>().LastOrDefault();
        if (sectionProps is null)
        {
            sectionProps = new SectionProperties();
            mainPart.Document.Body?.Append(sectionProps);
        }

        sectionProps.RemoveAllChildren<FooterReference>();
        sectionProps.Append(new FooterReference
        {
            Type = HeaderFooterValues.Default,
            Id = mainPart.GetIdOfPart(footerPart)
        });
    }
}

public class AttestationReportData
{
    public string EmployeeName { get; set; } = "";
    public DateTime Date { get; set; }
    public string Status { get; set; } = "";
}

public class BriefingReportData
{
    public string Title { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Instructor { get; set; } = string.Empty;
    public DateTime? CompletedAt { get; set; }
    public string? CompletedBy { get; set; }
}
