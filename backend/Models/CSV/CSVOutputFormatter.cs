namespace RUG.WebEng.Group30.Backend.Models.CSV;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Formatters;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class CSVOutputFormatter : TextOutputFormatter
{
    public CSVOutputFormatter()
    {
        SupportedMediaTypes.Add(Microsoft.Net.Http.Headers.MediaTypeHeaderValue.Parse("text/csv"));
        SupportedEncodings.Add(Encoding.UTF8);
        SupportedEncodings.Add(Encoding.Unicode);
    }

    protected override bool CanWriteType(Type type)
    {
        return typeof(IEnumerable).IsAssignableFrom(type) && type != typeof(string);
    }

    public override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding)
    {
        StringBuilder csv = new StringBuilder();
        Type type = GetTypeOf(context.Object);

        csv.AppendLine(
            string.Join<string>(
                ",", type.GetProperties().Select(x => x.Name)
            )
        );

        foreach (var obj in (IEnumerable)context.Object)
        {
            var vals = obj.GetType().GetProperties().Select(
                temp => new
                {
                    Value = temp.GetValue(obj, null)
                }
            );

            List<string> values = new List<string>();
            foreach(var val in vals)
            {
                if(val.Value != null)
                {
                    var tmpVal = val.Value.ToString();

                    if(tmpVal.Contains(","))
                        tmpVal = string.Concat("\"", tmpVal, "\"");

                    tmpVal = tmpVal.Replace("\r", " ", StringComparison.InvariantCultureIgnoreCase);
                    tmpVal = tmpVal.Replace("\n", " ", StringComparison.InvariantCultureIgnoreCase);

                    values.Add(tmpVal);
                }
                else
                {
                    values.Add(string.Empty);
                }
            }
            csv.AppendLine(string.Join(",", values));
        }
        return context.HttpContext.Response.WriteAsync(csv.ToString(), selectedEncoding);
    }

    private static Type GetTypeOf(object obj)
    {
        Type type = obj.GetType();
        Type itemType;
        if(type.GetGenericArguments().Length > 0)
        {
            itemType = type.GetGenericArguments()[0];
        }
        else
        {
            itemType = type.GetElementType();
        }
        return itemType;
    }
}