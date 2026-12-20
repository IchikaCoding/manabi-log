namespace ManabiLog.Models
{
    public class IndexModel
    {
        public required List<StudyRecord> StudyRecords { get; set; }
        public required List<Tag> Tags { get; set; }
        public string? SearchTerm { get; set; }
    }
}