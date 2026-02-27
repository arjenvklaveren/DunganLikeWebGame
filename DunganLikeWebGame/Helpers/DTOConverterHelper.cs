using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Objects.DTOs;

namespace DunganLikeWebGame.Helpers
{
    public static class DTOConverterHelper
    {
        public static MatchDTO ToMatchDTO(Match match)
        {
            return new MatchDTO
            {
                Id = match.Id,
                Concluded = match.Concluded,
                MatchType = match.MatchType,
                Moves = match.Moves.Select(m => ToUserlessMove(m)).ToList(),
                ParticipantOneUserId = match.ParticipantOneUserId,
                ParticipantTwoUserId = match.ParticipantTwoUserId,
                ParticipantOneUserName = match.ParticipantUserOne?.Account?.Username,
                ParticipantTwoUserName = match.ParticipantUserTwo?.Account?.Username
            };
        }
        
        public static Move ToUserlessMove(Move move) 
        {
            return new Move
            {
                Id = move.Id,
                MatchId = move.MatchId,
                UserId = move.UserId,
                UsedPuckId = move.UsedPuckId,
                Match = move.Match,
                User = null,
                UsedPuck = move.UsedPuck
            };
        }
    }
}