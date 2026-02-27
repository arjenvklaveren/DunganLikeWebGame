using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Helpers;
using DunganLikeWebGame.Interfaces;
using DunganLikeWebGame.Objects.DTOs;
using DunganLikeWebGame.Objects.Enums;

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
                    MatchType = Objects.Enums.MatchType.FirstToThree,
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

        public async Task<MatchDTO?> GetMatchById(int id)
        {
            Match? match = await matchRepository.GetById(id);
            if (match == null) throw new Exception("Match not found");
            return DTOConverterHelper.ToMatchDTO(match);
        }

        public async Task<IReadOnlyList<Move>> GetMatchMoves(int matchId, int? userId = null)
        {
            MatchDTO? relevantMatch = await GetMatchById(matchId);
            return relevantMatch!.Moves.ToList();
        }

        public async Task<Move> MakeMove(Move move)
        {
            Match? match = await matchRepository.GetById(move.MatchId);
            if (match == null) throw new Exception("Match not found");
                   
            Move? mostRecentMove = match!.Moves.LastOrDefault();

            if (match.Concluded) throw new Exception("Match is concluded!");
            if (mostRecentMove != null && mostRecentMove.UserId == move.UserId) throw new Exception("Not your turn!");

            await moveRepository.Add(move);

            var matchScore = MatchHelper.GetMatchScore(DTOConverterHelper.ToMatchDTO(match));

            int targetScore = match.MatchType switch
            {
                Objects.Enums.MatchType.FirstToThree => 3,
                Objects.Enums.MatchType.FirstToFive => 5,
                Objects.Enums.MatchType.FirstToSeven => 7,
                _ => int.MaxValue
            };

            if (matchScore.Item1 >= targetScore || matchScore.Item2 >= targetScore)
            {
                match.Concluded = true;
                await matchRepository.Update(match);
            }

            return move;
        }
    }
}