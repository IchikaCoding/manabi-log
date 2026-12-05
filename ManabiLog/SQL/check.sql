SELECT r.Id, r.StudyDate, r.Title, t.Id AS TagId, t.Name AS TagName
FROM StudyRecord AS r
LEFT JOIN StudyRecordTag AS srt ON srt.StudyRecordsId = r.Id
LEFT JOIN Tag AS t ON srt.TagsId = t.Id
ORDER BY r.Id, t.Id;

SELECT MigrationId FROM __EFMigrationsHistory;

PRAGMA foreign_key_check;