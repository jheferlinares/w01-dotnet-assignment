using System.Text;

Console.WriteLine("File processor: read sales CSV files and generate a sales summary report.");

string currentFolder = Directory.GetCurrentDirectory();
string dataFolder = Path.Combine(currentFolder, "data");
Directory.CreateDirectory(dataFolder);

CreateSampleSalesFile(Path.Combine(dataFolder, "online-sales.csv"), new[]
{
    "Product,Quantity,UnitPrice",
    "Coffee,120,3.50",
    "Sandwich,45,7.25",
    "Salad,20,6.50"
});

CreateSampleSalesFile(Path.Combine(dataFolder, "in-store-sales.csv"), new[]
{
    "Product,Quantity,UnitPrice",
    "Pizza,80,12.99",
    "Soda,150,2.15",
    "Breadsticks,40,4.25"
});

string reportPath = Path.Combine(currentFolder, "SalesSummaryReport.txt");
GenerateSalesSummaryReport(dataFolder, reportPath);

Console.WriteLine($"Report generated at: {reportPath}");
Console.WriteLine(File.ReadAllText(reportPath));

static void CreateSampleSalesFile(string path, string[] lines)
{
    if (!File.Exists(path))
    {
        File.WriteAllLines(path, lines);
    }
}

static void GenerateSalesSummaryReport(string inputFolder, string outputPath)
{
    var fileTotals = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
    decimal totalSales = 0m;

    foreach (string filePath in Directory.EnumerateFiles(inputFolder, "*.csv"))
    {
        decimal fileTotal = 0m;
        foreach (string line in File.ReadLines(filePath).Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] parts = line.Split(',', StringSplitOptions.TrimEntries);
            if (parts.Length != 3)
            {
                continue;
            }

            if (decimal.TryParse(parts[1], out decimal quantity) &&
                decimal.TryParse(parts[2], out decimal unitPrice))
            {
                fileTotal += quantity * unitPrice;
            }
        }

        fileTotals[Path.GetFileName(filePath)!] = fileTotal;
        totalSales += fileTotal;
    }

    var builder = new StringBuilder();
    builder.AppendLine("Sales Summary");
    builder.AppendLine("----------------------------");
    builder.AppendLine($" Total Sales: {totalSales:C}");
    builder.AppendLine();
    builder.AppendLine(" Details:");
    foreach (var item in fileTotals)
    {
        builder.AppendLine($"  {item.Key}: {item.Value:C}");
    }

    File.WriteAllText(outputPath, builder.ToString());
}
