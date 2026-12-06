namespace LibraryManagementSystem.Application.DTOs
{
    public class BookDto
    {
        public int Id { get; set; }

        public string StudentName { get; set; }

        public int StudentId { get; set; }

        public string Department { get; set; }

        public string BookName { get; set; }

        public int BookId { get; set; }

        public string Gender { get; set; }

        public string PhoneNumber { get; set; }

        public DateTime BookIssuedOn { get; set; }

        public DateTime DueDate { get; set; }

        public string IssuedBy { get; set; }

    }
}
