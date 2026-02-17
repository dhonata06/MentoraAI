using Microsoft.EntityFrameworkCore;
using MentoraAI.Domain.Entities;

namespace MentoraAI.Infrastructure.Persistence
{
    public class MentoraAIDbContext : DbContext
    {
        public MentoraAIDbContext(DbContextOptions<MentoraAIDbContext> options)
            : base(options)
        {
        }

        // DbSets (tabelas)
        public DbSet<Student> Students { get; set; }
    }
}


