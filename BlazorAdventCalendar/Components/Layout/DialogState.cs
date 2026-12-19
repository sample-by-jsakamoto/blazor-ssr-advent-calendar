namespace BlazorAdventCalendar.Components.Layout;

/// <summary>ページがダイアログを表示するかどうかをレイアウトに伝えます。リクエストごとに状態を分けるため、scoped で登録します。</summary>
public class DialogState
{
    private bool _isOpen;

    /// <summary><see cref="IsOpen"/> が変化したときに発生します。</summary>
    public event Action? Changed;

    /// <summary>ページがダイアログを表示するかどうかを取得または設定します。ダイアログを表示するページは OnInitialized で設定します。</summary>
    public bool IsOpen
    {
        get => this._isOpen;
        set
        {
            if (this._isOpen == value) return;
            this._isOpen = value;
            this.Changed?.Invoke();
        }
    }
}
