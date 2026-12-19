using BlazorAdventCalendar.Models;

namespace BlazorAdventCalendar.Stories.Services;

/// <summary>ストーリーに表示するサンプルの登録内容です。</summary>
public static class SampleEntries
{
    // The GitHub user ID of "octocat", so that the stories show a real avatar image.
    private const string OctocatUserId = "583231";

    /// <summary>サンプルの登録内容を取得します。</summary>
    public static CalendarEntry[] Create() =>
    [
        new() { Day = 1, UserId = OctocatUserId, UserName = "octocat", Title = "Blazor 静的 SSR 入門", Url = "https://qiita.com/octocat/items/0000000000000000a001" },
        new() { Day = 8, UserId = OctocatUserId, UserName = "octocat", Title = "拡張ナビゲーションを使いこなす", Url = "https://qiita.com/octocat/items/0000000000000000a008" },
        new() { Day = 17, UserId = OctocatUserId, UserName = "octocat", Title = ".NET 11 のクライアント側バリデーション", Url = "https://zenn.dev/octocat/articles/sample-article-17" },
    ];
}
