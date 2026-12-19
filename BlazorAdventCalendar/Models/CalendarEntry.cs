using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorAdventCalendar.Models;

/// <summary>1 日分として登録された記事です。フォームのモデルとデータベースのテーブルを兼ねます。</summary>
public class CalendarEntry
{
    /// <summary>12 月の日付です。主キーなので、1 日に登録できるのは 1 件だけです。</summary>
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int Day { get; set; }

    /// <summary>数値の GitHub ユーザー ID です。ユーザー名と違って変わることがありません。</summary>
    [Required, MaxLength(20)]
    public string UserId { get; set; } = "";

    /// <summary>カレンダーに表示する GitHub のユーザー名です。</summary>
    [Required, MaxLength(100)]
    public string UserName { get; set; } = "";

    /// <summary>記事のタイトルです。</summary>
    [Display(Name = "記事タイトル")]
    [Required(ErrorMessage = "{0}を入力してください。")]
    [MaxLength(100, ErrorMessage = "{0}は {1} 文字以内で入力してください。")]
    public string Title { get; set; } = "";

    /// <summary>記事の URL です。</summary>
    [Display(Name = "記事 URL")]
    [Required(ErrorMessage = "{0}を入力してください。")]
    [MaxLength(400, ErrorMessage = "{0}は {1} 文字以内で入力してください。")]
    // Links are public at once, so accept only articles on these two sites to keep phishing sites out.
    [RegularExpression(@"https://(qiita\.com/[^/?#]+/items|zenn\.dev/(p/)?[^/?#]+/articles)/[0-9a-z_-]+",
        ErrorMessage = "{0}は Qiita か Zenn の記事の URL を入力してください。")]
    public string Url { get; set; } = "";
}
