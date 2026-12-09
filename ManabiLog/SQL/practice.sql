SELECT sr.Id, sr.Title, t.Name AS TagName FROM StudyRecord AS sr
-- 中間テーブルのログIDと通常テーブルのログIDと一致する時は結合
LEFT JOIN StudyRecordTag AS srt ON srt.StudyRecordsId = sr.Id
-- 中間テーブルのTagのIDと通常のTagのテーブルのIDと一致する場合は結合
LEFT JOIN Tag AS t ON srt.TagsId = t.Id
-- 結合結果に対してフィルターを書ける(WHERE句)
-- WHERE TagName IS NULL
-- TODO: 並び替えって必須ですか？
ORDER BY sr.Id ASC, t.Id ASC;


