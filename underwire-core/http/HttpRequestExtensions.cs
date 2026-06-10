// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Core.Http;

using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Underwire.Core.Extensions;


public static class HttpExtensions
{
    public static async Task<string> Dump(this HttpRequestMessage response)
    {
        StringBuilder sb = new StringBuilder();

        foreach (var header in response.Headers)
        {
            sb.Append(header.Key).Append(": ").Append(header.Value.StringJoin(",")).AppendLine();
        }

        Stream contentStream = await response.Content.ReadAsStreamAsync();
        contentStream.TryDump(sb);

        return sb.ToString();
    }


    public static async Task<string> Dump(this HttpResponseMessage response)
    {
        StringBuilder sb = new StringBuilder();

        foreach (var header in response.Headers)
        {
            sb.Append(header.Key).Append(": ").Append(header.Value.StringJoin(",")).AppendLine();
        }

        Stream contentStream = await response.Content.ReadAsStreamAsync();
        contentStream.TryDump(sb);

        return sb.ToString();
    }

    public static string Dump(this HttpResponseHeaders headers)
    {
        return string.Join(",", headers.Select(kv => $"{kv.Key}:{string.Join(",", kv.Value)}"));
    }
}
