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

        public async Task<IReadOnlyList<Match>?> GetAllByUserId(int id)
        {
            var matches = await context.Matches.Where(x => x.ParticipantOneUserId == id || x.ParticipantTwoUserId == id)
                .Include(m => m.Moves)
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
            return context.Matches.Include(m => m.Moves).FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}