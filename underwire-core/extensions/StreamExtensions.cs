// -----------------------------------------------------------------
// Underwire 2026.
// -----------------------------------------------------------------

namespace Underwire.Core.Extensions;

using System;
using System.IO;
using System.Text;

public static class StreamExtensions
{
    public static async void TryDump(this Stream stream, StringBuilder sb)
    {
        if (stream == null)
            return;

        if (stream.CanSeek && stream.Position != 0)
        {
            stream.Position = 0;
        }

        try
        {
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
            {
                string bodyStr = await reader.ReadToEndAsync();
                if (!string.IsNullOrEmpty(bodyStr))
                {
                    sb.AppendLine().AppendLine(bodyStr);
                }
            }
        }
        catch (ObjectDisposedException)
        {
            sb.AppendLine().AppendLine("Disposed stream");
        }
    }
}
