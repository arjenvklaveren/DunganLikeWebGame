using DunganLikeWebGame.Entities;

namespace DunganLikeWebGame.Extensions
{
    public static class EntityExtensions
    {
        public static bool IsMatchCurrentTurnOfUser(this Match match, int? userId)
        {
            if (match.Moves.Count == 0) return match.ParticipantOneUserId == userId;
            else return match.Moves.Last().UserId != userId;
        }
    }
}
