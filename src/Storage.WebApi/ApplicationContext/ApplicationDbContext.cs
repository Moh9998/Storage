using Microsoft.EntityFrameworkCore;

namespace Storage.WebApi.ApplicationContext
{
    public class ApplicationDbContext  (DbContextOptions<ApplicationDbContext> options) :   DbContext(options)
    {
        public DbSet<Model.Image> Images { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Model.Image>().HasKey(i => i.Id);
            modelBuilder.Entity<Model.Image>().Property(i => i.FileName).IsRequired().HasMaxLength(255);
            modelBuilder.Entity<Model.Image>().Property(i => i.ContentType).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Model.Image>().Property(i => i.Size).IsRequired();
            modelBuilder.Entity<Model.Image>().Property(i => i.UploadedAt).IsRequired();
            modelBuilder.Entity<Model.Image>().Property(i => i.Url).IsRequired().HasMaxLength(500);
        }
    }

}
