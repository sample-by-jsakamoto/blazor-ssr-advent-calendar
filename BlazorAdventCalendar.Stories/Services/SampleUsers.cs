using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorAdventCalendar.Stories.Services;

/// <summary>ストーリー用のサンプルのサインイン状態です。</summary>
public static class SampleUsers
{
    /// <summary>サインイン済みのサンプルユーザー "octocat" の認証状態を取得します。</summary>
    public static Task<AuthenticationState> SignedIn() => Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity(
        [new Claim(ClaimTypes.NameIdentifier, "583231"), new Claim(ClaimTypes.Name, "octocat")],
        authenticationType: "Sample"))));
}
