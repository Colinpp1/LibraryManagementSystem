namespace LibraryManagementSystem.Domain.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; private set; }
        public string Author { get; private set; }
        public string ISBN { get; private set; }
        public int PublicationYear { get; private set; }

        public Book(string title, string author, string isbn, int publicationYear)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title cannot be empty.", nameof(title));
            if (string.IsNullOrWhiteSpace(author)) throw new ArgumentException("Author cannot be empty.", nameof(author));
            if (string.IsNullOrWhiteSpace(isbn)) throw new ArgumentException("ISBN cannot be empty.", nameof(isbn));
            if (publicationYear < 0 || publicationYear > DateTime.Now.Year) throw new ArgumentException("Invalid publication year.", nameof(publicationYear));

            Title = title;
            Author = author;
            ISBN = isbn;
            PublicationYear = publicationYear;
        }

        // For EF or updates
        private Book() 
        {
            Title = string.Empty;
            Author = string.Empty;
            ISBN = string.Empty;
        }

        public void Update(string title, string author, string isbn, int publicationYear)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title cannot be empty.", nameof(title));
            if (string.IsNullOrWhiteSpace(author)) throw new ArgumentException("Author cannot be empty.", nameof(author));
            if (string.IsNullOrWhiteSpace(isbn)) throw new ArgumentException("ISBN cannot be empty.", nameof(isbn));
            if (publicationYear < 0 || publicationYear > DateTime.Now.Year) throw new ArgumentException("Invalid publication year.", nameof(publicationYear));

            Title = title;
            Author = author;
            ISBN = isbn;
            PublicationYear = publicationYear;
        }
    }
}
