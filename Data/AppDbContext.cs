using Microsoft.EntityFrameworkCore;
using VideoGameCharacterAPI.Model;

namespace VideoGameCharacterAPI.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options):DbContext(options)
{
    public DbSet<Character> Characters => Set<Character>();
    
    
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    
        modelBuilder.Entity<Character>().HasData(
            new Character
            {
                Id = 1,
                Name = "Aria Stormwind",
                Description = "A nimble rogue with a mysterious past and unmatched lockpicking skills.",
                DateCreated = new DateTime(2024, 3, 15, 0, 0, 0, DateTimeKind.Utc)
            },
            new Character
            {
                Id = 2,
                Name = "Thorne Ironhart",
                Description = "A stoic paladin sworn to protect the realm, wielding a flaming greatsword.",
                DateCreated = new DateTime(2024, 4, 2, 0, 0, 0, DateTimeKind.Utc)
            },
            new Character
            {
                Id = 3,
                Name = "Zyla Moonshadow",
                Description = "An elven archmage specializing in illusion and time-bending spells.",
                DateCreated = new DateTime(2024, 5, 20, 0, 0, 0, DateTimeKind.Utc)
            },
            new Character
            {
                Id = 4,
                Name = "Grok the Unbroken",
                Description = "A hulking orc berserker with a heart of gold and a love for poetry.",
                DateCreated = new DateTime(2024, 6, 10, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}