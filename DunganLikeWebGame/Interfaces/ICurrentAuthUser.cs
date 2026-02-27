namespace DunganLikeWebGame.Interfaces
{
    public interface ICurrentAuthUser
    {
        public int? AuthUserId { get; set; }
        public bool IsAuthenticated { get; set; }
    }
}