using DunganLikeWebGame.Entities;
using Microsoft.EntityFrameworkCore;

namespace DunganLikeWebGame.Contexts
{
    public class MainDbContext : DbContext
    {
        public MainDbContext(DbContextOptions<MainDbContext> options) : base(options)
        {

        }

        public DbSet<TestEntity> TestEntities { get; set; }
    }
}