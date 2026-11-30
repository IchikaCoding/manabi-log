# ManabiLogで学ぶSQLite入門

練習用のデータベースでSQLを4つ試し、そのあとManabiLogの保存先をSQL Server LocalDBからSQLiteに切り替えます。ゴールは、学習記録とタグを登録し、アプリを再起動しても表示できることを、画面とSQLの両方で確かめることです。

この手順はWindowsのPowerShellで、リポジトリのルート `D:\Dev\manabi-log` から始めます。SQLiteに新しいDBを作るところから進めます。LocalDBに残したい記録がある場合は、先に「既存の学習記録を引き継ぐ場合」を読んでください。

## 1. SQLiteとEF Coreの役割を知る

SQLiteは、アプリのプロセス内で動くリレーショナルデータベースです。アプリがサーバーに接続するSQL Server LocalDBの構成から、アプリがSQLiteライブラリを通じてディスク上のDBファイルを読み書きする構成に変わります。ManabiLogのように、1台のホストで動き、同時に書き込む処理が少ないアプリなら、学習記録・タグ・その紐づけを1つのDBにまとめられます。SQLiteで同時に書き込めるのは1トランザクションまでです。 [SQLiteの適した用途](https://sqlite.org/whentouse.html)

| 用語             | ManabiLogでの意味                                                                                                      |
| ---------------- | ---------------------------------------------------------------------------------------------------------------------- |
| テーブル・行・列 | `StudyRecord` がテーブル、学習記録1件が1行、`Title` や `StudyDate` が列                                                |
| 主キー           | `StudyRecord.Id` や `Tag.Id`。テーブル内で1行を特定する値                                                              |
| 外部キー         | 中間テーブル `StudyRecordTag` の `StudyRecordsId` と `TagsId`。どの記録とタグを結ぶかを表す                            |
| 多対多           | 1件の記録に複数のタグを付けられ、同じタグを複数の記録に付けられる。1つの紐づけが中間テーブルの1行になる                |
| EF Core          | C#のモデルとDBをつなぐライブラリ。`Include(record => record.Tags)` で関連を読み、`SaveChangesAsync()` で変更を保存する |
| プロバイダー     | EF Coreが特定のDBとやり取りするための部品。今回は `SqlServer` から `Sqlite` に差し替える                               |

現在の [`ManabiLogContext.cs`](../ManabiLog/ManabiLogContext.cs) は `DbSet<StudyRecord>` を公開しています。EF Coreは `StudyRecord.Tags` と `Tag.StudyRecords` の両方向の関連から、中間テーブルも管理します。現在の構成では、`JunctionTableModel` を追加設定しなくてもタグの紐づけを保存できます。 [EF Coreの多対多の関連](https://learn.microsoft.com/ja-jp/ef/core/modeling/relationships/many-to-many)

## 2. 練習用DBでSQLを試す

SQLite公式ダウンロードのWindows向け `sqlite-tools` を自分のPCのアーキテクチャに合わせて選び、展開します。PowerShellで `sqlite3` が使えるよう展開先を `PATH` に追加するか、以下の `sqlite3` を `& 'C:\展開先\sqlite3.exe'` に置き換えてください。このCLIはSQLの練習と確認に使います。ManabiLogからの接続には手順3のNuGetパッケージが必要です。 [SQLite公式ダウンロード](https://sqlite.org/download.html) · [SQLite CLIの使い方](https://sqlite.org/cli.html)

```powershell
sqlite3 :memory:
```

`sqlite>` が表示されたら、次を1文ずつ入力します。`:memory:` のDBはこのセッションを閉じると消えるので、繰り返し練習できます。

```sql
CREATE TABLE StudyRecord (
    Id INTEGER PRIMARY KEY,
    StudyDate TEXT NOT NULL,
    Title TEXT NOT NULL
);

INSERT INTO StudyRecord (StudyDate, Title)
VALUES ('2026-11-30', 'SQLite入門');

SELECT Id, StudyDate, Title FROM StudyRecord;

UPDATE StudyRecord SET Title = 'SQLiteのCRUDを練習' WHERE Id = 1;
SELECT Id, StudyDate, Title FROM StudyRecord WHERE Id = 1;

DELETE FROM StudyRecord WHERE Id = 1;
SELECT COUNT(*) FROM StudyRecord;
```

最初の `SELECT` で1行、次の `SELECT` で更新後のタイトル、最後に `0` が出れば成功です。`INSERT`・`SELECT`・`UPDATE`・`DELETE` が、アプリ画面でいう作成・閲覧・編集・削除（CRUD）です。`WHERE Id = 1` で対象を1件に絞っています。`.quit` でPowerShellに戻ります。

SQLiteでは整数は `INTEGER`、文字列は `TEXT` として保存できます。MicrosoftのSQLiteプロバイダーでは、ManabiLogの `DateOnly`（学習日）と `DateTime`（作成・更新日時）も既定で `TEXT` に対応します。C#側では引き続き日付型を使えます。 [Microsoft.Data.Sqliteの型対応表](https://learn.microsoft.com/ja-jp/dotnet/standard/data/sqlite/types)

## 3. ManabiLogの接続先をSQLiteにする

### 3.1 パッケージとCLIを準備する

ManabiLogは `net10.0` を対象にしており、現在のEF Coreは `10.0.14` です。以下ではプロバイダー、設計時パッケージ、CLIをこのバージョンにそろえます。アプリを起動していたら停止し、ルートのPowerShellで実行します。 [EF Core SQLiteプロバイダー](https://learn.microsoft.com/ja-jp/ef/core/providers/sqlite/) · [EF Core CLIのセットアップ](https://learn.microsoft.com/ja-jp/ef/core/cli/dotnet)

```powershell
dotnet --list-sdks
dotnet --list-runtimes
Set-Location .\ManabiLog
dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version 10.0.14
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.14
dotnet ef --version
```

`dotnet ef` が見つからなければ `dotnet tool install --global dotnet-ef --version 10.0.14` を実行します。グローバル版がインストール済みでバージョンをそろえる場合は `dotnet tool update --global dotnet-ef --version 10.0.14` を使います。実行環境に `Microsoft.NETCore.App` と `Microsoft.AspNetCore.App` の10.0系があることも確認します。

### 3.2 接続文字列と `Program.cs` を変更する

[`appsettings.json`](../ManabiLog/appsettings.json) の `ConnectionStrings.ManabiLogContext` の値を次に変更します。ほかの設定項目はそのまま使います。

```json
"ConnectionStrings": {
  "ManabiLogContext": "Data Source=App_Data/manabi-log.db;Foreign Keys=True"
}
```

`Data Source` はDBファイルのパスです。`Foreign Keys=True` により、アプリの接続で外部キー制約を有効にします。たとえば存在しない学習記録にタグを紐づけようとすると、DBが拒否します。 [Microsoft.Data.Sqliteの接続文字列](https://learn.microsoft.com/ja-jp/dotnet/standard/data/sqlite/connection-strings)

[`Program.cs`](../ManabiLog/Program.cs) の冒頭から `AddDbContext` までを次に置き換えます。プロジェクトフォルダーからEF CLIとアプリを実行し、どちらもコンテンツルートを基準に同じファイルへ接続する構成です。

```csharp
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var configuredConnectionString = builder.Configuration.GetConnectionString("ManabiLogContext")
    ?? throw new InvalidOperationException("Connection string 'ManabiLogContext' not found.");

var sqlite = new SqliteConnectionStringBuilder(configuredConnectionString);
sqlite.DataSource = Path.GetFullPath(sqlite.DataSource, builder.Environment.ContentRootPath);
Directory.CreateDirectory(Path.GetDirectoryName(sqlite.DataSource)!);

builder.Services.AddDbContext<ManabiLogContext>(
    options => options.UseSqlite(sqlite.ConnectionString));
```

`Directory.CreateDirectory` はDBを置くフォルダーを用意します。テーブルを作るのは次のマイグレーションです。リポジトリ直下の `.gitignore` に `/ManabiLog/App_Data/` を追加して、学習データとSQLiteが使う補助ファイルをまとめてGitの対象外にします。

## 4. SQLite用のテーブルを作る

**マイグレーション**は、テーブルや列などの構造を変更する手順を記録したC#コードです。`migrations add` は手順とモデルのスナップショットを生成し、`database update` が未適用の手順を実際のDBに適用します。適用済みの一覧は `__EFMigrationsHistory` テーブルに入ります。 [EF Coreマイグレーションの概要](https://learn.microsoft.com/ja-jp/ef/core/managing-schemas/migrations/)

現在の `ManabiLog/Migrations` はSQL Server用で、スナップショットにもSQL Server固有のID列設定があります。以下ではフォルダーごとプロジェクトの外（リポジトリのルート）に退避し、SQLite用の初期マイグレーションを生成します。出力先を指定するだけでは、旧スナップショットはプロジェクトから外れません。退避したコードはGitの履歴からも参照できます。SQL Serverも継続して使う場合は、プロバイダーごとにマイグレーションを管理する構成が必要です。 [複数プロバイダーのマイグレーション](https://learn.microsoft.com/ja-jp/ef/core/managing-schemas/migrations/providers) · [SQLiteプロバイダーの制約](https://learn.microsoft.com/ja-jp/ef/core/providers/sqlite/limitations)

`ManabiLog.csproj` があるフォルダーで実行します。`..\SqlServerMigrationsBackup` がすでに存在する場合は、退避先を別名にしてください。

```powershell
Move-Item -LiteralPath .\Migrations -Destination ..\SqlServerMigrationsBackup
dotnet remove package Microsoft.EntityFrameworkCore.SqlServer
dotnet build
dotnet ef migrations add InitialSqlite --context ManabiLogContext --output-dir Migrations
dotnet ef migrations list --context ManabiLogContext
```

一覧に `InitialSqlite` だけが出ることを確認します。`Migrations` に生成された `*_InitialSqlite.cs` の `Up()` を開き、`StudyRecord`、`Tag`、`StudyRecordTag` が作成され、中間テーブルが両方の主キーを参照していることを確認します。

```powershell
dotnet ef database update --context ManabiLogContext
Get-Item .\App_Data\manabi-log.db
```

ファイルが表示されればDBが作成されています。GitにはSQLite用の `Migrations` と接続設定の変更を含めます。ルートに退避した `SqlServerMigrationsBackup` は作業用です。

## 5. 画面で登録し、SQLで確かめる

1. `dotnet run --launch-profile http` で起動し、`http://localhost:5172/StudyRecord` を開きます。
2. 学習記録を1件作成し、タイトルを「SQLite入門」、タグを「SQLite」にします。一覧に記録とタグが表示されることを確認します。
3. `Ctrl+C` で停止し、同じコマンドで起動します。再起動後も記録とタグが表示されれば、ファイルに永続化されています。
4. タイトルを編集し、タグの表示を確認します。次のSQLで同じデータを確認してから、画面で練習用の記録を削除し、一覧から消えるところまで試します。

別のPowerShellをプロジェクトフォルダーで開き、ファイルを読み取り専用で開きます。

```powershell
sqlite3 -readonly .\App_Data\manabi-log.db
```

```sql
.tables
.schema StudyRecordTag
.headers on
.mode column

SELECT r.Id, r.StudyDate, r.Title, t.Name AS TagName
FROM StudyRecord AS r
LEFT JOIN StudyRecordTag AS rt ON rt.StudyRecordsId = r.Id
LEFT JOIN Tag AS t ON t.Id = rt.TagsId
ORDER BY r.Id, t.Id;

SELECT MigrationId FROM __EFMigrationsHistory;
PRAGMA foreign_key_check;
```

`JOIN` は別テーブルの行をIDで結びます。記録にタグが2つあれば、その記録は結果に2行出ます。`LEFT JOIN` によりタグがない記録も一覧に残ります。`__EFMigrationsHistory` には `InitialSqlite` のIDが1行出ます。`foreign_key_check` は外部キー違反がなければ結果を返しません。終わったら `.quit` で閉じます。 [SQLiteのCLI](https://sqlite.org/cli.html) · [SQLiteの外部キー検査](https://sqlite.org/pragma.html#pragma_foreign_key_check)

| 症状                                           | 確認すること                                                                                                                                   |
| ---------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------- |
| `UseSqlite` が見つからない                     | `Sqlite` パッケージを `ManabiLog.csproj` に追加したか、`using Microsoft.EntityFrameworkCore;` があるか                                         |
| `no such table: StudyRecord`                   | 同じプロジェクトフォルダーで `database update` を実行したか。環境変数 `ConnectionStrings__ManabiLogContext` などで接続先が上書きされていないか |
| `unable to open database file`                 | `App_Data` が存在し、実行ユーザーにDBフォルダーの読み書き権限があるか                                                                          |
| マイグレーション一覧にSQL Server用の名前が出る | 旧 `Migrations` フォルダーを `ManabiLog.csproj` のあるフォルダーの外へ移したか                                                                 |

## 6. 既存の学習記録を引き継ぐ場合

`database update` はSQLiteにテーブルを作ります。LocalDBの行の移行は別作業です。保存したい記録があるなら、切り替え前にLocalDBをバックアップし、以下の順でコピーを検証します。

1. LocalDBから `StudyRecord`、`Tag`、`StudyRecordTag` の内容を取り出します。ID、日時、日本語の本文、空文字と `NULL` の区別を保てる方法を使います。
2. 空のSQLite DBに `InitialSqlite` を適用します。アプリを止めた状態で、`StudyRecord` と `Tag` を先に、`StudyRecordTag` を最後に、外部キーを有効にした1トランザクションで取り込みます。元のIDを使うと紐づけを維持できます。
3. 3テーブルの件数、タグとの紐づけ、日時や本文のサンプルを元DBと照合します。`PRAGMA foreign_key_check;` の結果が空であることと、画面から新規登録もできることを確認してから、SQLiteを普段の保存先にします。

## 7. 運用を始めたら

- モデルに列を追加したときは、`dotnet ef migrations add 変更名` で差分を作り、生成コードを確認してから `dotnet ef database update` で適用します。SQLiteでは変更の種類によってテーブルの再構築が発生します。 [EF CoreのSQLite制約](https://learn.microsoft.com/ja-jp/ef/core/providers/sqlite/limitations)
- デプロイする場合は、アプリの更新後もDBファイルが残る永続ストレージに保存し、接続文字列の `Data Source` をその絶対パスに設定します。アプリ稼働中のバックアップにはSQLite CLIの `.backup` が使えます。WALモードでは、コミット済みの変更が `-wal` ファイルに残っている場合があります。 [SQLiteのバックアップ](https://sqlite.org/backup.html) · [WALの仕組み](https://sqlite.org/wal.html)
