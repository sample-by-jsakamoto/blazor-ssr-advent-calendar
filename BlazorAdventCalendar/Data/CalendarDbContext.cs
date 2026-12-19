using BlazorAdventCalendar.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorAdventCalendar.Data;

/// <summary>Advent Calendar のデータベースコンテキストです。</summary>
/// <param name="options">このコンテキストのオプションです。</param>
public class CalendarDbContext(DbContextOptions<CalendarDbContext> options) : DbContext(options)
{
    /// <summary>登録されている記事です。</summary>
    public DbSet<CalendarEntry> Entries => this.Set<CalendarEntry>();
}
