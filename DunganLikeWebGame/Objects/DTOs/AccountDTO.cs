namespace DunganLikeWebGame.Objects.DTOs
{
    public class AccountDTO
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string Password { get; set; }
    }
}