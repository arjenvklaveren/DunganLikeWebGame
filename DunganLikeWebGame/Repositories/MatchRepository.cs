using DunganLikeWebGame.Contexts;
using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DunganLikeWebGame.Repositories
{
    public class MatchRepository(MainDbContext context) : IMatchRepository
    {
        public async Task<Match?> Create(Match match)
        {
            await context.Matches.AddAsync(match);
            await context.SaveChangesAsync();
            return match;
        }

        public async Task<IReadOnlyList<Match>?> GetAllByUserId(int id, bool includeConcluded = false)
        {
            var matches = await context.Matches
                .Where(x =>
                    (x.ParticipantOneUserId == id || x.ParticipantTwoUserId == id) &&
                    (includeConcluded || x.Concluded != true)
                )
                .Include(m => m.Moves.OrderBy(m => m.Id))
                .ToListAsync();

            return matches;
        }

        public async Task<Match?> FindInRange(User user)
        {
            List<Match> eligableMatches = await context.Matches.Where(x =>
                x.ParticipantTwoUserId == null
                && x.ParticipantUserOne != null
                && x.ParticipantOneUserId != user.Id
                && Math.Abs(x.ParticipantUserOne.Rating - user.Rating) < AppConstants.MatchRatingRange
                )
                .Include(u => u.ParticipantUserOne)
                .ToListAsync();

            //TODO MAKE RANDOM
            return eligableMatches.FirstOrDefault();
        }

        public async Task<Match> Update(Match match)
        {
            Match? storedMatch = await context.Matches.SingleOrDefaultAsync(x => x.Id == match.Id);
            if (storedMatch != null)
            {
                storedMatch = match;
                await context.SaveChangesAsync();
            }
            else
            {
                throw new Exception("Match not found!");
            }
            return match;
        }

        public Task<Match?> GetById(int id)
        {
            return context.Matches
                .Include(m => m.Moves.OrderBy(m => m.Id))
                .ThenInclude(m => m.UsedPuck!)
                .ThenInclude(p => p.PuckDefinition)
                .Include(m => m.ParticipantUserOne)
                .ThenInclude(p => p.Account)
                .Include(m => m.ParticipantUserTwo)
                .ThenInclude(p => p.Account)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}