namespace DunganLikeWebGame.Entities
{
    public class Account
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string Password { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}