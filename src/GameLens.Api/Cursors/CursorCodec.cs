using System.Text;
using Microsoft.AspNetCore.WebUtilities;

namespace GameLens.Api.Cursors;

public static class CursorCodec
{
    private static readonly UTF8Encoding s_strictUtf8 = new(
        encoderShouldEmitUTF8Identifier: false,
        throwOnInvalidBytes: true);

    public static string Encode(string token) =>
        WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

    public static bool TryDecode(string? cursor, out string? token)
    {
        token = null;

        if (string.IsNullOrEmpty(cursor))
        {
            return true;
        }

        try
        {
            token = s_strictUtf8.GetString(WebEncoders.Base64UrlDecode(cursor));
            return true;
        }
        catch (Exception ex) when (ex is FormatException or DecoderFallbackException)
        {
            return false;
        }
    }
}
