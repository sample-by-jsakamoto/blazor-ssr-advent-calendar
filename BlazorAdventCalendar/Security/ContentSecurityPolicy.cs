using System.Security.Cryptography;

namespace BlazorAdventCalendar.Security;

/// <summary>すべてのレスポンスに Content Security Policy などのセキュリティヘッダーを追加します。</summary>
public static class ContentSecurityPolicy
{
    private static readonly object NonceKey = new();

    /// <summary>セキュリティヘッダーを設定するミドルウェアを追加します。</summary>
    /// <param name="app">アプリケーションビルダーです。</param>
    public static IApplicationBuilder UseContentSecurityPolicy(this IApplicationBuilder app) => app.Use(async (context, next) =>
    {
        var nonce = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
        context.Items[NonceKey] = nonce;

        var headers = context.Response.Headers;
        headers.ContentSecurityPolicy = string.Join("; ",
            "default-src 'self'",
            // The nonce allows the inline import map that Blazor renders.
            $"script-src 'self' 'nonce-{nonce}'",
            "img-src 'self' https://avatars.githubusercontent.com",
            "object-src 'none'",
            "base-uri 'self'",
            "form-action 'self'",
            "frame-ancestors 'none'");
        headers.XContentTypeOptions = "nosniff";
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";

        await next();
    });

    /// <summary>ポリシーで許可する必要があるインラインスクリプトのために、現在のリクエストの nonce を取得します。</summary>
    /// <param name="context">現在の HTTP コンテキストです。</param>
    public static string? GetCspNonce(this HttpContext context) => context.Items[NonceKey] as string;
}
