using aspRestful.Models.Domain;
using Microsoft.EntityFrameworkCore;


namespace aspRestful.AppContext.Data
{
    public class AppDBContext : DbContext 
    {

        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) 
        {
        }

        public DbSet<Difficulty> difficulties { get; set; }
        public DbSet<Region> regions { get; set; }
        public DbSet<Walk> walks { get; set; }

     protected override void OnModelCreating(ModelBuilder modelBuilder) 
        {
            base.OnModelCreating(modelBuilder);

            // Seed Data for Difficulty 

            var difficulties = new List<Difficulty>()
            {
                new Difficulty()
                {
                   
                    Name = "Easy"
                },
                new Difficulty()
                {
                   
                    Name = "Medium"
                },
                new Difficulty()
                {
                  
                    Name = "Hard"
                }
            };
            modelBuilder.Entity<Difficulty>().HasData(difficulties);

            // Seed Data for Region 

            var regions = new List<Region>()
            {
                new Region()
                {
                   
                    Name = "Nairobi",
                    code = "NRB",
                   
                },
                new Region()
                {
                    
                    Name = "Mombasa",
                    code = "MBA",
                  
                },
                new Region()
                {
                    
                    Name = "Kisumu",
                    code = "KSM",
                   
                }
            };
            modelBuilder.Entity<Region>().HasData(regions);
        }

    }

}

