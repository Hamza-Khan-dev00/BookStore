namespace BookStore.Models.Entity
{
    public class useraccount
    {

        public int Id { get; set; }
        public string UserName { get; set; }
        public ICollection<Books>? Profile { get; set; }

    }
}
