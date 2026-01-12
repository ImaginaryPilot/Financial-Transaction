using Microsoft.AspNetCore.Mvc.Formatters;
using System.Collections;
using System.Reflection;
using System.Text;

namespace RUG.WebEng.Group30.Backend.Formatters;

/*
CSV output formatter that uses ToCSV() methods if available for flattening objects
Supports both single objects and collections (IEnumerable/IAsyncEnumerable)
 
Large parts directly adapted from generative AI assistance(ChatGPT) - verified and tested by human me.
*/
public class CSVOutputFormatter : TextOutputFormatter
{
    public CSVOutputFormatter()
    {
        SupportedMediaTypes.Add(Microsoft.Net.Http.Headers.MediaTypeHeaderValue.Parse("text/csv"));
        SupportedEncodings.Add(Encoding.UTF8);
        SupportedEncodings.Add(Encoding.Unicode);
    }

    protected override bool CanWriteType(Type? type)
    {
        if (type == null || type == typeof(string))
            return false;

        return typeof(IEnumerable).IsAssignableFrom(type) || type.IsClass;
    }

    public override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding)
    {
        var csv = new StringBuilder();

        // Handle IAsyncEnumerable by materializing it first
        List<object> items;
        if (context.Object is IAsyncEnumerable<object> asyncEnumerable)
        {
            items = await asyncEnumerable.ToListAsync();
        }
        else
        {
            // Handle both single objects and regular collections
            IEnumerable collection = context.Object as IEnumerable ?? new[] { context.Object };
            items = collection.Cast<object>().ToList();
        }

        if (!items.Any())
        {
            await context.HttpContext.Response.WriteAsync("", selectedEncoding);
            return;
        }

        // Check if the type has a ToCSV() method and use it if available
        var itemType = items.First().GetType();
        var toCsvMethod = itemType.GetMethod("ToCSV", BindingFlags.Public | BindingFlags.Instance);

        if (toCsvMethod != null)
        {
            // Transform items using ToCSV() - returns flat anonymous objects
            items = items.Select(item => toCsvMethod.Invoke(item, null)!).ToList();
            itemType = items.First().GetType();
        }

        // Get all public properties (ToCSV already flattened them)
        var properties = itemType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        // Write header
        csv.AppendLine(string.Join(",", properties.Select(p => p.Name)));

        // Write rows
        foreach (var item in items)
        {
            var values = properties.Select(p => EscapeValue(p.GetValue(item)));
            csv.AppendLine(string.Join(",", values));
        }

        await context.HttpContext.Response.WriteAsync(csv.ToString(), selectedEncoding);
    }

    private static string EscapeValue(object? value)
    {
        if (value == null)
            return "";

        var str = value.ToString() ?? "";

        // Escape values containing commas
        if (str.Contains(",") || str.Contains("\""))
        {
            str = "\"" + str.Replace("\"", "\"\"") + "\"";
        }

        // Remove newlines
        str = str.Replace("\r", " ").Replace("\n", " ");

        return str;
    }
}