using ModelContextProtocol.Server;
using System.ComponentModel;

namespace BikeMCP;

[McpServerToolType]
public static class ProductTools
{
    [McpServerTool]
    [Description("Fetch a single product by its SKU.")]
    public static async Task<object> GetProductBySku(
        ProductRepository repo,
        [Description("SKU of the product to retrieve.")] string sku)
    {
        try
        {
            var product = await repo.GetBySkuAsync(sku);

            if (product is null)
            {
                return new
                {
                    found = false,
                    sku,
                    message = "No product found with this SKU."
                };
            }

            return new
            {
                found = true,
                product
            };
        }
        catch (Exception ex)
        {
            // Log full details to stderr
            Console.Error.WriteLine("[MCP-ERROR] Exception in GetProductBySku");
            Console.Error.WriteLine(ex.ToString());

            // Return a structured error back to Claude
            return new
            {
                error = true,
                message = "Exception in GetProductBySku.",
                exceptionType = ex.GetType().FullName,
                exceptionMessage = ex.Message
            };
        }
    }
}
