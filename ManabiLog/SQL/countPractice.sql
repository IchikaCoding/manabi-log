-- データ更新用
UPDATE StudyRecord SET StudyDate = '2026-12-09',
CreatedAt = '2026-12-09 00:06:21.9704748',
UpdatedAt = '2026-12-09 00:06:21.9704748'
WHERE Id = 3;




-- 問題９（自分版）
SELECT sr.StudyDate, COUNT(*) AS Count FROM StudyRecord AS sr GROUP BY StudyDate;

-- 問題９（教えてもらったバージョン）
-- DATE()は、引数に日時を入れると YYYY-MM-DD 形式の文字列で返してくれる関数らしい！
select DATE(s.StudyDate) as sd, count(*) from StudyRecord as s group by sd order by sd asc;

-- 問題10
SELECT sr.StudyDate, COUNT(t.Name) AS TagNum FROM StudyRecord AS sr 
-- 左外部結合をやって、Tagのテーブルとくっつける
LEFT JOIN StudyRecordTag AS srt ON srt.StudyRecordsId = sr.Id
LEFT JOIN Tag AS t ON t.Id = srt.StudyRecordsId
GROUP BY StudyDate;


-- 問題１０の学習記録タイトルごとに表示
SELECT sr.Id, sr.Title, COUNT(t.Name) AS TagNum FROM StudyRecord AS sr 
-- 左外部結合をやって、Tagのテーブルとくっつける
LEFT JOIN StudyRecordTag AS srt ON srt.StudyRecordsId = sr.Id
LEFT JOIN Tag AS t ON t.Id = srt.StudyRecordsId
GROUP BY sr.Id;
