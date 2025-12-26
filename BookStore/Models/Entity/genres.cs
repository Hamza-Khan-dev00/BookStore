namespace BookStore.Models.Entity
{
    public class genres
    {

        public int Id { get; set; }
        public string Genre { get; set; }
        public ICollection<Books>? Genres { get; set; }

    }
}
