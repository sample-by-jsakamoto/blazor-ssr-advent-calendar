using System.Security.Claims;

namespace BlazorAdventCalendar.Models;

/// <summary>サインイン中のユーザーから GitHub アカウントの情報を読み取ります。</summary>
public static class ClaimsPrincipalExtensions
{
    /// <summary>数値の GitHub ユーザー ID を取得します。サインインしていない場合は null です。</summary>
    /// <param name="user">現在のユーザーです。</param>
    public static string? GetUserId(this ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier);
}
