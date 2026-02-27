using DunganLikeWebGame.Entities;

namespace DunganLikeWebGame.Objects.DTOs
{
    public class MatchDTO
    {
        public int Id { get; set; }
        public bool Concluded { get; set; }
        public Enums.MatchType MatchType { get; set; }
        public ICollection<Move> Moves { get; set; } = [];
        public int ParticipantOneUserId { get; set; }
        public int? ParticipantTwoUserId { get; set; }
        public string? ParticipantOneUserName { get; set; }
        public string? ParticipantTwoUserName { get; set; }
    }
}