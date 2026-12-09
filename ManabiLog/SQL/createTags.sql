-- TODO: Tagを２つつけるデータを用意する。このSQLを利用する

-- ①新しくTagに「さつまいも」を追加
INSERT INTO Tag (Name) VALUES ('さつまいも');
-- ②中間テーブルのIdの対応関係に、さつまいものIDと、つなげたい学習記録のIDをくっつける
INSERT INTO StudyRecordTag (StudyRecordsId, TagsId) VALUES (2,3);
-- ③これでTagとStudyRecordがくっつくはず！→OK
