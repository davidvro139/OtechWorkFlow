using System.Globalization;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using OtechFlow.Models;

namespace OtechFlow.Services;

public class ExportService
{
    public byte[] ExportReportToCsv(List<ReportRow> rows)
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            Encoding = Encoding.UTF8
        };

        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, Encoding.UTF8);
        using var csv = new CsvWriter(writer, config);

        csv.Context.RegisterClassMap<ReportRowMap>();
        csv.WriteRecords(rows);
        writer.Flush();

        return stream.ToArray();
    }

    public string GetReportFileName() =>
        $"OtechFlow_Report_{DateTime.Now:yyyy-MM-dd_HHmm}.csv";
}

public class ReportRowMap : ClassMap<ReportRow>
{
    public ReportRowMap()
    {
        Map(r => r.RequestNumber).Name("Request #");
        Map(r => r.Title).Name("Title");
        Map(r => r.RequestType).Name("Request Type");
        Map(r => r.Department).Name("Department");
        Map(r => r.CurrentStatus).Name("Status");
        Map(r => r.Priority).Name("Priority");
        Map(r => r.SubmittedBy).Name("Submitted By");
        Map(r => r.AssignedTo).Name("Assigned To");
        Map(r => r.CreatedAt).Name("Created Date").TypeConverterOption.Format("MM/dd/yyyy");
        Map(r => r.DueDate).Name("Due Date").TypeConverterOption.Format("MM/dd/yyyy");
        Map(r => r.CompletedAt).Name("Completed Date").TypeConverterOption.Format("MM/dd/yyyy");
        Map(r => r.DaysOpen).Name("Days Open");
        Map(r => r.IsOverdue).Name("Overdue");
    }
}
