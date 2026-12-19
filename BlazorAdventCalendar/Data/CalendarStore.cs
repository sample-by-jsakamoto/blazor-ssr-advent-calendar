using BlazorAdventCalendar.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BlazorAdventCalendar.Data;

/// <summary>カレンダーの登録内容を読み書きします。データベースが一時停止したままでいられるように、登録内容をメモリに保持します。</summary>
/// <param name="dbFactory">データベースコンテキストを生成するファクトリです。</param>
public class CalendarStore(IDbContextFactory<CalendarDbContext> dbFactory)
{
    private readonly SemaphoreSlim _gate = new(1, 1);

    // This cache is valid only while the app runs on a single instance.
    private IReadOnlyDictionary<int, CalendarEntry>? _cache;

    /// <summary>日付をキーとして、すべての登録内容を取得します。</summary>
    public async Task<IReadOnlyDictionary<int, CalendarEntry>> GetEntriesAsync()
    {
        if (this._cache is { } cached) return cached;

        await this._gate.WaitAsync();
        try
        {
            if (this._cache is null)
            {
                await using var db = await dbFactory.CreateDbContextAsync();
                this._cache = await db.Entries.AsNoTracking().ToDictionaryAsync(entry => entry.Day);
            }
            return this._cache;
        }
        finally { this._gate.Release(); }
    }

    /// <summary>登録内容を追加します。その日がすでに埋まっている場合、結果は false です。</summary>
    /// <param name="entry">追加する登録内容です。</param>
    public Task<bool> TryAddAsync(CalendarEntry entry) => this.WriteAsync(async db =>
    {
        db.Entries.Add(entry);
        try
        {
            return await db.SaveChangesAsync() > 0;
        }
        // 2627 is the SQL Server error for a duplicate primary key.
        catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2627 })
        {
            return false;
        }
    });

    /// <summary>タイトルと URL を更新します。登録した本人でない場合、結果は false です。</summary>
    /// <param name="entry">新しい値を持つ登録内容です。</param>
    public Task<bool> TryUpdateAsync(CalendarEntry entry) => this.WriteAsync(async db =>
        await db.Entries
            .Where(e => e.Day == entry.Day && e.UserId == entry.UserId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(e => e.Title, entry.Title)
                .SetProperty(e => e.Url, entry.Url)) > 0);

    /// <summary>登録内容を削除します。登録した本人でない場合、結果は false です。</summary>
    /// <param name="day">空ける日付です。</param>
    /// <param name="userId">現在のユーザーの ID です。</param>
    public Task<bool> TryRemoveAsync(int day, string userId) => this.WriteAsync(async db =>
        await db.Entries
            .Where(e => e.Day == day && e.UserId == userId)
            .ExecuteDeleteAsync() > 0);

    private async Task<bool> WriteAsync(Func<CalendarDbContext, Task<bool>> write)
    {
        await this._gate.WaitAsync();
        try
        {
            await using var db = await dbFactory.CreateDbContextAsync();
            return await write(db);
        }
        finally
        {
            this._cache = null;
            this._gate.Release();
        }
    }
}
