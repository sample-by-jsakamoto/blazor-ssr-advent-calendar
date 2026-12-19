using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace BlazorAdventCalendar.Stories.Services;

/// <summary>ストーリーアプリにはサインインがないため、サインインしていないユーザーを提供します。</summary>
public class AnonymousAuthenticationStateProvider : AuthenticationStateProvider
{
    private static readonly Task<AuthenticationState> Anonymous = Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));

    /// <summary>サインインしていないユーザーの認証状態を取得します。</summary>
    public override Task<AuthenticationState> GetAuthenticationStateAsync() => Anonymous;
}
