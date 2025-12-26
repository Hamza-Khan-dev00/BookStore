namespace BookStore.Models.Entity
{
    public class Books
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Descrption { get; set; }
        public ICollection<Books> ? Book { get; set; }

    }
}
