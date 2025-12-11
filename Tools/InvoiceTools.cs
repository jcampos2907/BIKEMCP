using ModelContextProtocol.Server;
using System.ComponentModel;

namespace BikeMCP;

[McpServerToolType]
public static class InvoiceTools
{
    [McpServerTool]
    [Description("Fetch all invoice line items for a specific product SKU.")]
    public static async Task<object> GetInvoicesBySku(
        CCMRepository repo,
        [Description("SKU of the product to search for in invoices.")] string sku)
    {
        try
        {
            var invoices = await repo.GetInvoicesBySkuAsync(sku);

            return new
            {
                found = invoices.Count > 0,
                count = invoices.Count,
                sku,
                invoices
            };
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("[MCP-ERROR] Exception in GetInvoicesBySku");
            Console.Error.WriteLine(ex.ToString());

            return new
            {
                error = true,
                message = "Exception in GetInvoicesBySku.",
                exceptionType = ex.GetType().FullName,
                exceptionMessage = ex.Message
            };
        }
    }

    [McpServerTool]
    [Description("Fetch all unique invoices for a specific client. Returns invoice summaries with totals.")]
    public static async Task<object> GetInvoicesByClient(
        CCMRepository repo,
        [Description("Client ID to search for.")] string clientId)
    {
        try
        {
            var invoices = await repo.GetInvoicesByClientAsync(clientId);

            return new
            {
                found = invoices.Count > 0,
                count = invoices.Count,
                clientId,
                invoices
            };
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("[MCP-ERROR] Exception in GetInvoicesByClient");
            Console.Error.WriteLine(ex.ToString());

            return new
            {
                error = true,
                message = "Exception in GetInvoicesByClient.",
                exceptionType = ex.GetType().FullName,
                exceptionMessage = ex.Message
            };
        }
    }

    [McpServerTool]
    [Description("Fetch all line items for a specific invoice by its FacturaFinal.")]
    public static async Task<object> GetInvoiceLines(
        CCMRepository repo,
        [Description("FacturaFinal of the invoice.")] string facturaFinal)
    {
        try
        {
            var lines = await repo.GetInvoiceLinesAsync(facturaFinal);

            return new
            {
                found = lines.Count > 0,
                count = lines.Count,
                facturaFinal,
                lines
            };
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("[MCP-ERROR] Exception in GetInvoiceLines");
            Console.Error.WriteLine(ex.ToString());

            return new
            {
                error = true,
                message = "Exception in GetInvoiceLines.",
                exceptionType = ex.GetType().FullName,
                exceptionMessage = ex.Message
            };
        }
    }

    [McpServerTool]
    [Description("Fetch all unique invoices for a specific date. Returns invoice summaries with totals.")]
    public static async Task<object> GetInvoicesByDate(
        CCMRepository repo,
        [Description("Date to search for (format: YYYY-MM-DD, e.g., 2024-03-15).")] string date)
    {
        try
        {
            if (!DateOnly.TryParse(date, out var fecha))
            {
                return new
                {
                    found = false,
                    error = "Invalid date format. Use YYYY-MM-DD (e.g., 2024-03-15)"
                };
            }

            var invoices = await repo.GetInvoicesByDateAsync(fecha);

            return new
            {
                found = invoices.Count > 0,
                count = invoices.Count,
                date = fecha.ToString("yyyy-MM-dd"),
                invoices
            };
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("[MCP-ERROR] Exception in GetInvoicesByDate");
            Console.Error.WriteLine(ex.ToString());

            return new
            {
                error = true,
                message = "Exception in GetInvoicesByDate.",
                exceptionType = ex.GetType().FullName,
                exceptionMessage = ex.Message
            };
        }
    }

    [McpServerTool]
    [Description("Fetch all unique invoices within a date range. Returns invoice summaries with totals.")]
    public static async Task<object> GetInvoicesByDateRange(
        CCMRepository repo,
        [Description("Start date (format: YYYY-MM-DD, e.g., 2024-03-01).")] string startDate,
        [Description("End date (format: YYYY-MM-DD, e.g., 2024-03-31).")] string endDate)
    {
        try
        {
            if (!DateOnly.TryParse(startDate, out var start))
            {
                return new
                {
                    found = false,
                    error = "Invalid start date format. Use YYYY-MM-DD (e.g., 2024-03-01)"
                };
            }

            if (!DateOnly.TryParse(endDate, out var end))
            {
                return new
                {
                    found = false,
                    error = "Invalid end date format. Use YYYY-MM-DD (e.g., 2024-03-31)"
                };
            }

            if (start > end)
            {
                return new
                {
                    found = false,
                    error = "Start date must be before or equal to end date"
                };
            }

            var invoices = await repo.GetInvoicesByDateRangeAsync(start, end);

            return new
            {
                found = invoices.Count > 0,
                count = invoices.Count,
                startDate = start.ToString("yyyy-MM-dd"),
                endDate = end.ToString("yyyy-MM-dd"),
                invoices
            };
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("[MCP-ERROR] Exception in GetInvoicesByDateRange");
            Console.Error.WriteLine(ex.ToString());

            return new
            {
                error = true,
                message = "Exception in GetInvoicesByDateRange.",
                exceptionType = ex.GetType().FullName,
                exceptionMessage = ex.Message
            };
        }
    }
}