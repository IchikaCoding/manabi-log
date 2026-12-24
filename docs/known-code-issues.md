# ManabiLogの地雷コード一覧

影響が大きいのは、**タグを編集すると別の記録まで変わる、学習日を編集しても保存されない、編集フォームの入力エラーで画面が落ちる**の3件です。調査時点のSQLiteを読み取り専用で確認したところ、**同名タグの重複が2種類**あり、**複数の記録で共有されているタグも2件**ありました。

| 優先度 | 該当箇所 | 起きること |
| --- | --- | --- |
| 高 | [タグ編集の保存処理（309行）](../ManabiLog/Controllers/StudyRecordController.cs#L309) | 1件の記録を編集する画面で、共有の `Tag.Name` を直接上書きします。同じタグを使っている別の記録でもタグ名が変わります。 |
| 高 | [学習日の入力欄（16行）](../ManabiLog/Views/StudyRecord/Edit.cshtml#L16)・[編集の保存処理（302行）](../ManabiLog/Controllers/StudyRecordController.cs#L302) | 学習日を変更して保存しても、DBのレコードに `StudyDate` を代入していないため、元の日付が残ります。画面は通常どおり一覧へ戻ります。 |
| 高 | [編集の入力エラー処理（291行）](../ManabiLog/Controllers/StudyRecordController.cs#L291)・[タグ入力欄（35行）](../ManabiLog/Views/StudyRecord/Edit.cshtml#L35) | 入力が無効だと `View()` にモデルを渡さず戻ります。ビューが `Model.Tags.Count` を参照するため、入力エラーを表示するところで `NullReferenceException` になります。 |
| 高 | [練習用の CreatSeedData（56行）](../ManabiLog/Controllers/StudyRecordController.cs#L56) | 練習用データを書き込むメソッドがMVCアクションとして公開され、GETでも実行されます。呼ばれるたびに固定の学習記録とタグ2件が追加されます。 |
| 中 | [タグの検索・新規作成（212行）](../ManabiLog/Controllers/StudyRecordController.cs#L212)・[タグのDB定義（33行）](../ManabiLog/Migrations/20261204141938_InitialSqlite.cs#L33) | タグ名に一意制約がありません。新規作成の同時実行や既存タグの改名で同名タグが作られ、検索欄に同じ選択肢が複数並びます。調査時点のDBでも重複を確認しました。 |
| 中 | [新規作成のタグ入力処理（194行）](../ManabiLog/Controllers/StudyRecordController.cs#L194)・[タグの文字数制限（9行）](../ManabiLog/Models/Tag.cs#L9) | 新規作成は `tagInput` の空欄だけを確認し、モデル検証の後にタグを作ります。25文字を超えるタグも保存でき、その記録を編集するとタグの入力検証に引っかかります。 |
| 中 | [検索フォーム（10行）](../ManabiLog/Views/StudyRecord/Index.cshtml#L10)・[タグ絞り込みの条件（88行）](../ManabiLog/Controllers/StudyRecordController.cs#L88) | 検索後にキーワード欄が空になり、タグの選択も「すべてのタグ」に戻ります。また、`all` という名前のタグは登録できますが、「すべてのタグ」と同じ値なので個別に絞り込めません。 |
| 中 | [一覧のスクリプト読み込み（124行）](../ManabiLog/Views/StudyRecord/Index.cshtml#L124)・[行を開閉するJS（22行）](../ManabiLog/wwwroot/js/study-record-index.js#L22) | 一覧行をクリックして詳細を開閉するJSの読み込みがコメントアウトされています。現在読み込まれる `practice.js` は、クリックしたセルの内容をコンソールに出すだけです。 |
| 中 | [一覧のデータ取得（85行）](../ManabiLog/Controllers/StudyRecordController.cs#L85)・[一覧の詳細行（89行）](../ManabiLog/Views/StudyRecord/Index.cshtml#L89) | ページ分割も明示的な並び順もなく、該当する全件を取得します。非表示の詳細行にも本文などを重複して出力するので、記録が増えるほど取得量とHTMLが膨らみます。 |
| 中 | [Git管理下のSQLiteファイル](../ManabiLog/App_Data/manabi-log.db)・[接続設定（9行）](../ManabiLog/appsettings.json#L9) | 既定の保存先がGit追跡済みのDBです。通常の記録追加や編集で作業ツリーにバイナリ差分が出るため、学習データをコード変更と一緒にコミットしやすい状態です。 |
| 低 | [一覧の列見出し（32行）](../ManabiLog/Views/StudyRecord/Index.cshtml#L32)・[一覧のデータ行（74行）](../ManabiLog/Views/StudyRecord/Index.cshtml#L74) | 見出しは6列、データ行は7列です。「Button」の下に学んだことが表示され、操作リンクの列には見出しがありません。 |

ビルドは警告・エラーともに0件でした。SQLiteの集計は実データで確認済みです。画面のHTTP検証はローカル起動後に応答を取得できなかったため、画面操作に関する指摘はコードを読んだ結果です。調査時にソースと既存DBは変更していません。
