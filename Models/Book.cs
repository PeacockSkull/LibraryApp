namespace LibraryApp.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int AuthorId { get; set; }
        public int GenreId { get; set; }
        public int Year { get; set; }
        public int Pages { get; set; }
        public BookStatus Status { get; set; }
        public string Notes { get; set; } = string.Empty;
        public virtual Author? Author { get; set; }
        public virtual Genre? Genre { get; set; }
    }
}