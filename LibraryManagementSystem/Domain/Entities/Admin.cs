namespace LibraryManagementSystem.Domain.Entities
{
    public class Admin
    {
        public int Id { get; set; }
        public int LibraryId { get; set; }

        public string AdminName { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }
    }
}
