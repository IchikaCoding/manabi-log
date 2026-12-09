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
