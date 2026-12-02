using Microsoft.EntityFrameworkCore;

namespace TeploobmenWeb.Data;

public class TeploobmenContext : DbContext
{
    public TeploobmenContext(DbContextOptions<TeploobmenContext> options)
        : base(options)
    {
    }

    public DbSet<InputData> InputDatas { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<InputData>()
            .HasOne(x => x.User)
            .WithMany(x => x.InputDatas)
            .HasForeignKey(x => x.UserId);
    }
}
