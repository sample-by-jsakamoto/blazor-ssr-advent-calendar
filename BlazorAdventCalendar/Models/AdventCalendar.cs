namespace BlazorAdventCalendar.Models;

/// <summary>Advent Calendar の期間を定義します。</summary>
public static class AdventCalendar
{
    /// <summary>カレンダーの年です。</summary>
    public const int Year = 2026;

    /// <summary>記事を受け付ける最後の日です。</summary>
    public const int LastDay = 25;

    /// <summary>日曜始まりの週で、12 月 1 日より前に置く空白のマスの数です。</summary>
    public static int LeadingBlanks => (int)new DateOnly(Year, 12, 1).DayOfWeek;

    /// <summary>指定の日付がカレンダーに含まれるかどうかを判定します。</summary>
    /// <param name="day">12 月の日付です。</param>
    public static bool Contains(int day) => day is >= 1 and <= LastDay;
}
