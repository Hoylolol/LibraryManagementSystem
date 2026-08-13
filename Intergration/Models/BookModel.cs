namespace Modules.Model
{
    public class BookRequest : BaseRequest
    {
        public int Id { get; set; }
        public string ISBN { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int AuthorId { get; set; }
        public int PublishedYear { get; set; }
        public int Quantity { get; set; }
    }

    public class Book
    {
        public int Id { get; set; }
        public string ISBN { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int AuthorId { get; set; }
        public int PublishedYear { get; set; }
        public int Quantity { get; set; }
        public int AvailableQuantity { get; set; }
    }
}