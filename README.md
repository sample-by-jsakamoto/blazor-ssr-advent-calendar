# Blazor SSR Advent Calendar

Blazor の静的サーバーサイドレンダリング (静的 SSR) だけで作った、12 月 1 日から 25 日までの Advent Calendar サイトのサンプルです。
インタラクティブなレンダーモード (Server / WebAssembly) は使わず、拡張ナビゲーションと拡張フォーム処理で、ダイアログのような画面遷移を実現しています。

## できること

- カレンダーは、サインインしなくても閲覧できます。
- GitHub アカウントでサインインすると、空いている日に記事のタイトルと URL を登録できます。
- 自分の登録は、編集したり、取りやめたりできます。
- 登録できる URL は、Qiita と Zenn の記事の URL のみです。
- 管理者は、他のユーザーの登録を削除できます。

## 構成

| フォルダ | 内容 |
|---|---|
| `BlazorAdventCalendar` | サイト本体 (ASP.NET Core Blazor、.NET 11、Entity Framework Core、SQL Server / Azure SQL Database) |
| `BlazorAdventCalendar.Stories` | サイトの UI コンポーネントを一覧・操作できる [Blazing Story](https://github.com/jsakamoto/BlazingStory) アプリ (Blazor WebAssembly) |

ストーリーアプリは GitHub Pages で公開しています。
https://sample-by-jsakamoto.github.io/blazor-ssr-advent-calendar/

## ローカルで動かす

[.NET 11 SDK](https://dotnet.microsoft.com/download) と [Docker](https://www.docker.com/) が必要です。

1. SQL Server のコンテナを起動します。

   ```shell
   docker compose up -d
   ```

2. [GitHub の OAuth App を作成](https://github.com/settings/applications/new)します。
   - Homepage URL: `http://localhost:5283`
   - Authorization callback URL: `http://localhost:5283/signin-github`

3. OAuth App の Client ID と Client secret を、ユーザーシークレットに設定します。

   ```shell
   cd BlazorAdventCalendar
   dotnet user-secrets set GitHub:ClientId <Client ID>
   dotnet user-secrets set GitHub:ClientSecret <Client secret>
   ```

4. 起動して、ブラウザで http://localhost:5283 を開きます。

   ```shell
   dotnet run
   ```

データベースとテーブルは、アプリの起動時に自動で作成されます。
`compose.yaml` と `appsettings.Development.json` に書かれているパスワードは、ローカル開発用のコンテナ専用です。

ストーリーアプリは、次のコマンドで起動します。データベースも GitHub の OAuth App も不要です。

```shell
dotnet run --project BlazorAdventCalendar.Stories
```

## 管理者を指定する

管理者は、構成 `AdminUserId` に、GitHub の数値のユーザー ID を指定して決めます (ログイン名ではありません)。指定がなければ、管理者はいません。

ユーザー ID は `https://api.github.com/users/<ログイン名>` の `id` で確認できます。

```shell
dotnet user-secrets set AdminUserId <ユーザー ID>
```

## Azure で動かす

Azure Web Apps と Azure SQL Database で動かす場合は、Web App の環境変数に次の値を設定します。

| 名前 | 値 |
|---|---|
| `ConnectionStrings__Calendar` | `Server=tcp:<サーバー名>.database.windows.net;Database=<データベース名>;Authentication=Active Directory Default;Encrypt=True` |
| `GitHub__ClientId` | 公開するサイト用の OAuth App の Client ID |
| `GitHub__ClientSecret` | 公開するサイト用の OAuth App の Client secret |
| `AdminUserId` | 管理者の GitHub ユーザー ID (任意) |

公開するサイト用の OAuth App の Authorization callback URL は、`https://<サイトのホスト名>/signin-github` です。

データベースへの接続には、Web App のマネージド ID を使います。そのマネージド ID に対応するデータベースユーザーを作成し、テーブルの作成と読み書きができる権限を付けてください。

```sql
CREATE USER [<Web App の名前>] FROM EXTERNAL PROVIDER;
ALTER ROLE db_datareader ADD MEMBER [<Web App の名前>];
ALTER ROLE db_datawriter ADD MEMBER [<Web App の名前>];
ALTER ROLE db_ddladmin ADD MEMBER [<Web App の名前>];
```

このアプリは登録内容をメモリに保持するので、インスタンス 1 台で動かすことを前提にしています。

## ライセンス

[The Unlicense](LICENSE)
