using System.Globalization;

namespace ContosoPizza.Services;

public static class SalesService
{
    /// <summary>
    /// Generates a sales summary report by reading sales data from files in a directory.
    /// </summary>
    /// <param name="salesDirectory">The directory containing sales files</param>
    /// <param name="outputFilePath">The path where the summary report will be saved</param>
    /// <returns>True if the report was generated successfully, false otherwise</returns>
    public static bool GenerateSalesSummaryReport(string salesDirectory, string outputFilePath)
    {
        try
        {
            // Check if the sales directory exists
            if (!Directory.Exists(salesDirectory))
            {
                throw new DirectoryNotFoundException($"Sales directory not found: {salesDirectory}");
            }

            // Get all files in the sales directory
            var salesFiles = Directory.GetFiles(salesDirectory);
            var salesData = new Dictionary<string, decimal>();

            // Read sales data from each file
            foreach (var filePath in salesFiles)
            {
                var fileName = Path.GetFileName(filePath);
                decimal fileTotal = 0;

                try
                {
                    // Read all lines from the file
                    var lines = File.ReadAllLines(filePath);
                    
                    foreach (var line in lines)
                    {
                        // Try to parse decimal values from each line
                        // This handles various formats: "1234.56", "$1,234.56", etc.
                        var cleanedLine = line.Trim()
                            .Replace("$", "")
                            .Replace(",", "")
                            .Replace(" ", "");

                        if (decimal.TryParse(cleanedLine, NumberStyles.Currency, CultureInfo.InvariantCulture, out decimal value))
                        {
                            fileTotal += value;
                        }
                    }

                    // Only add files that have valid sales data
                    if (fileTotal > 0)
                    {
                        salesData[fileName] = fileTotal;
                    }
                }
                catch (Exception ex)
                {
                    // Log error but continue processing other files
                    Console.WriteLine($"Error reading file {fileName}: {ex.Message}");
                }
            }

            // Calculate total sales
            decimal totalSales = salesData.Values.Sum();

            // Generate the report content
            var reportContent = GenerateReportContent(totalSales, salesData);

            // Ensure the output directory exists
            var outputDirectory = Path.GetDirectoryName(outputFilePath);
            if (!string.IsNullOrEmpty(outputDirectory) && !Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            // Write the report to file
            File.WriteAllText(outputFilePath, reportContent);

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating sales summary report: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Generates the formatted report content.
    /// </summary>
    private static string GenerateReportContent(decimal totalSales, Dictionary<string, decimal> salesData)
    {
        var report = new System.Text.StringBuilder();
        
        report.AppendLine("Sales Summary");
        report.AppendLine("----------------------------");
        report.AppendLine();
        report.AppendLine($" Total Sales: {FormatCurrency(totalSales)}");
        report.AppendLine();
        report.AppendLine();
        report.AppendLine(" Details:");
        
        foreach (var entry in salesData.OrderBy(x => x.Key))
        {
            report.AppendLine($"  {entry.Key}: {FormatCurrency(entry.Value)}");
        }

        return report.ToString();
    }

    /// <summary>
    /// Formats a decimal value as currency with proper formatting.
    /// </summary>
    private static string FormatCurrency(decimal amount)
    {
        // Format as currency with thousands separator and dollar sign
        return "$" + amount.ToString("#,##0.00", CultureInfo.InvariantCulture);
    }
}

