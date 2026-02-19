namespace DunganLikeWebGame.Entities
{
    public class Match
    {
        //Entity properties
        public int Id { get; set; }
        public int ParticipantOneScore { get; set; }
        public int ParticipantTwoScore { get; set; }

        public Objects.Enums.MatchType MatchType { get; set; }

        //Collection properties
        public ICollection<Move> Moves { get; set; } = [];

        //Foreign keys
        public int ParticipantOneUserId { get; set; }
        public int? ParticipantTwoUserId { get; set; }

        //Navigation properties
        public User? ParticipantUserOne { get; set; } 
        public User? ParticipantUserTwo { get; set; }
    }
}