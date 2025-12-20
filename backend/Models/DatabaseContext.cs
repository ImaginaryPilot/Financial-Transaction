namespace RUG.WebEng.Group30.Backend.Models;

using Microsoft.EntityFrameworkCore;
// A "DbContext" implementation represents a connection to the database through
// Entity Framework. You typically define two things here:
// 1. All entities that you want to include in your database - those will
//    be converted into tables and you add them by adding a property of type
//    DbSet<T> to this class.
// 2. Any additional configuration you did not put in attributes in the entity
//    classes themselves. In this case, we configure explicitly the many-to-many
//    relation between movies and actors, and movies and languages.
public class DatabaseContext(DbContextOptions<DatabaseContext> options) : DbContext(options)
{
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Merchant> Merchants { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>()
            .HasOne(t => t.Merchant)
            .WithMany()
            .HasForeignKey(t => t.MerchantId)
            .IsRequired();
    }
}
