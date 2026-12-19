namespace BlazorAdventCalendar.Security;

/// <summary>認可ポリシーの名前です。</summary>
public static class Policies
{
    /// <summary>他のユーザーの登録を削除できる管理者向けのポリシーです。</summary>
    public const string Admin = "Admin";
}
