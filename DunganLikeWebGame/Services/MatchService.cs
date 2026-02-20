using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Interfaces;

namespace DunganLikeWebGame.Services
{
    public class MatchService(IMatchRepository matchRepository, IMoveRepository moveRepository) : IMatchService
    {
        public async Task<Match> EstablishMatch(User user)
        {
            Match? existingEligableMatch = await matchRepository.FindInRange(user);

            //Join existing match
            if (existingEligableMatch != null)
            {
                existingEligableMatch.ParticipantTwoUserId = user.Id;
                return await matchRepository.Update(existingEligableMatch);
            }

            //Create new match
            else
            {
                Match newMatch = new Match
                {
                    ParticipantOneScore = 0,
                    ParticipantTwoScore = 0,
                    MatchType = Objects.Enums.MatchType.FirstToFive,
                    ParticipantOneUserId = user.Id,
                    ParticipantTwoUserId = null,
                };

                return await matchRepository.Create(newMatch) ?? throw new Exception("Could not create match");
            }
        }

        public async Task<List<Match>> GetAllMatchesByUserId(int id)
        {
            return (await matchRepository.GetAllByUserId(id) ?? new List<Match>()).ToList();
        }

        public async Task<Match?> GetMatchById(int id)
        {
            Match? match = await matchRepository.GetById(id);
            if (match == null) throw new Exception("Match not found");
            return match;
        }

        public async Task<IReadOnlyList<Move>> GetMatchMoves(int matchId, int? userId = null)
        {
            Match? relevantMatch = await GetMatchById(matchId);
            return relevantMatch!.Moves.ToList();
        }

        public async Task<Move> MakeMove(Move move)
        {
            Match? match = await GetMatchById(move.MatchId);
            Move? mostRecentMove = match!.Moves.LastOrDefault();

            if (mostRecentMove != null && mostRecentMove.UserId == move.UserId)
            {
                throw new Exception("Not your turn!");
            }

            await moveRepository.Add(move);
            return move;
        }
    }
}