namespace DunganLikeWebGame.Entities
{
    public class User
    {
        //Entity properties
        public int Id { get; set; }
        public int Rating { get; set; }
        public int Currency { get; set; }

        //Foreign keys
        public int AccountId { get; set; }

        //Navigation properties
        public Account? Account { get; set; }

        //Collection properties
        public ICollection<Puck> Pucks { get; set; } = [];
    }
}