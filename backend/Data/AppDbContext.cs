using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users", t =>
                t.HasCheckConstraint("users_role_check", "role IN ('Диспетчер', 'Электромонтёр')"));

            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            e.Property(x => x.Login).HasColumnName("login").IsRequired();
            e.HasIndex(x => x.Login).IsUnique();
            e.Property(x => x.Role).HasColumnName("role").IsRequired();
            e.Property(x => x.PasswordHash).HasColumnName("password_hash");
        });

        modelBuilder.Entity<Site>(e =>
        {
            e.ToTable("sites");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
            e.Property(x => x.Name).HasColumnName("name").IsRequired();
            e.Property(x => x.Address).HasColumnName("address");
        });

        modelBuilder.Entity<Ticket>(e =>
        {
            e.ToTable("tickets", t =>
            {
                t.HasCheckConstraint("tickets_status_check",
                    "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                t.HasCheckConstraint("tickets_title_check",
                    "char_length(title) BETWEEN 5 AND 80");
                t.HasCheckConstraint("tickets_description_check",
                    "char_length(description) BETWEEN 10 AND 500");
            });

            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            e.Property(x => x.Number).HasColumnName("number").IsRequired();
            e.HasIndex(x => x.Number).IsUnique();
            e.Property(x => x.Title).HasColumnName("title").IsRequired();
            e.Property(x => x.Description).HasColumnName("description").IsRequired();
            e.Property(x => x.SiteId).HasColumnName("site_id").IsRequired();
            e.Property(x => x.Status).HasColumnName("status").IsRequired();
            e.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
            e.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id").IsRequired();
            e.Property(x => x.AssigneeUserId).HasColumnName("assignee_user_id");

            e.HasOne<Site>().WithMany().HasForeignKey(x => x.SiteId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.AssigneeUserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(x => x.Status).HasDatabaseName("tickets_status_idx");
            e.HasIndex(x => x.SiteId).HasDatabaseName("tickets_site_id_idx");
        });
    }
}