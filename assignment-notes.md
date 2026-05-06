# W01 Assignment Notes

## Evidence from Create a web API with ASP.NET Core controllers

- The `PizzaApi` project uses an ASP.NET Core controller implementation in `PizzaApi/Controllers/PizzaController.cs`.
- The controller implements all CRUD operations: GET, POST, PUT, DELETE.
- The pizza list includes the module records plus an additional record:
  - `Pizza { Id = 4, Name = "BBQ Chicken", Description = "BBQ sauce, chicken, onions", Price = 12.75m }`

### Web API request/response examples

1. GET all pizzas
   - Request: GET `/api/pizza`
   - Response status: `200 OK`
   - Example response body:
     ```json
     [
       {"id":1,"name":"Margherita","description":"Tomato sauce, mozzarella, basil","price":8.99},
       {"id":2,"name":"Pepperoni","description":"Tomato sauce, mozzarella, pepperoni","price":10.49},
       {"id":3,"name":"Veggie Supreme","description":"Tomato sauce, veggies, cheese","price":11.25},
       {"id":4,"name":"BBQ Chicken","description":"BBQ sauce, chicken, onions","price":12.75}
     ]
     ```

2. POST a new pizza
   - Request: POST `/api/pizza`
   - Response status: `201 Created`
   - Example response body:
     ```json
     {"id":5,"name":"Hawaiian","description":"Ham, pineapple, cheese","price":13.50}
     ```

3. PUT update an existing pizza
   - Request: PUT `/api/pizza/2`
   - Response status: `204 No Content`
   - No response body is returned for successful update.

4. DELETE an existing pizza
   - Request: DELETE `/api/pizza/3`
   - Response status: `204 No Content`
   - No response body is returned for successful delete.

## Sales summary function

The `GenerateSalesSummaryReport` function in `FileProcessor/Program.cs` builds a text report using a `StringBuilder` object. It reads every `.csv` file in the `data` folder, calculates the total sales per file, and writes a summary file with the total across all files.

```csharp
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
```
