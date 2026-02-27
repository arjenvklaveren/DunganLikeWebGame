namespace DunganLikeWebGame.Entities
{
    public class Move
    {
        //Entity properties
        public int Id { get; set; }

        //Foreign keys
        public int MatchId { get; set; }
        public int UserId { get; set; }
        public int UsedPuckId { get; set; }

        //Navigation properties
        public Match? Match { get; set; }
        public User? User { get; set; }
        public PuckOwned? UsedPuck { get; set; }
    }
}