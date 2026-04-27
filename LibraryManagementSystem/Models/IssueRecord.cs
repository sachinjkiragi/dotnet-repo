namespace LibraryManagementSystem.Models
{
    public class IssueRecord
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int StudentId { get; set; }
        public DateTime IssuedDate { get; set; }
        public DateTime? ReturnedDate { get; set; }
        public Book Book { get; set; }
        public Student Student { get; set; }

    }
}
