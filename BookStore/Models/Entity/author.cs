namespace BookStore.Models.Entity
{
    public class author
    {

        public int Id { get; set; }
        public string AuthorName { get; set; }
        public ICollection<Books>? Author { get; set; }

    }
}
