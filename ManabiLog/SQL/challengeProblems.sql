
-- 問題13
-- TagにSQL練習を追加
INSERT INTO Tag (Name)
VALUES ('SQL練習');
-- 追加したTagのIDを表示
SELECT t.Id, t.Name FROM Tag AS t
WHERE t.Name = 'SQL練習';

-- 問題14
-- タグ(4番)を学習記録（3番）とつなげる（中間テーブルを超えていけ！）
INSERT INTO StudyRecordTag (StudyRecordsId, TagsId)
VALUES ('3', '4');
-- 学習記録とタグ名を表示（問題6を参考にしてね）
SELECT s.id AS RecordId , s.Title, t.Id AS TagId, t.Name AS TagName FROM StudyRecord AS s
LEFT JOIN StudyRecordTag AS srt ON s.Id = srt.StudyRecordsId
LEFT JOIN Tag AS t ON t.Id = srt.TagsId;

-- 問題15
-- IDを指定してTagの名前を変える
-- 問題14の表示のSQLiteを使って更新確認
UPDATE Tag AS t SET Name = 'SQLite練習'
WHERE t.Id = 4;

-- 問題16
-- トランザクションを開始
BEGIN TRANSACTION;
-- タグ(4番)を学習記録（3番）のつながりをDELETEをする
DELETE FROM StudyRecordTag AS srt WHERE srt.StudyRecordsId = 3;
-- 表示を確認
-- ROLLBACKして、紐づけを戻す
ROLLBACK;
-- 表示確認

