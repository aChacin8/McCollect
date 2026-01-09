using Microsoft.EntityFrameworkCore;

using McCollect.Domain.Entities.Users;

namespace McCollect.Infrastructure.Data
{
    public class McCollectDb : DbContext
    {
        public McCollectDb(DbContextOptions<McCollectDb> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User> (entity =>
            {
                entity.ToTable("Users", "dbo");
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Id).HasColumnName("id").ValueGeneratedNever();
                entity.Property(u => u.FirstName).IsRequired().HasMaxLength(150).HasColumnName("FirstName");
                entity.Property(u => u.LastName).IsRequired().HasMaxLength(150).HasColumnName("LastName");
                entity.Property(u => u.Email).IsRequired().HasMaxLength(150).HasColumnName("Email");
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(250).HasColumnName("PasswordHash");
                entity.Property(u => u.PhoneNumber).HasMaxLength(20).HasColumnName("PhoneNumber");
                entity.Property(u => u.Address).HasMaxLength(250).HasColumnName("Address");
                entity.Property(u => u.WorkStartTime).IsRequired().HasColumnName("WorkStartTime");
                entity.Property(u => u.WorkEndTime).IsRequired().HasColumnName("WorkEndTime");
                entity.Property(u => u.Status).IsRequired().HasColumnName("Status").HasConversion<int>();
                entity.Property(u => u.CreatedAt).IsRequired().HasColumnName("CreatedAt");
                entity.Property(u => u.DeactivatedAt).HasColumnName("DeactivatedAt");
                entity.Property(u => u.IsAdmin).IsRequired().HasColumnName("IsAdmin");
            });
        }
    }
}