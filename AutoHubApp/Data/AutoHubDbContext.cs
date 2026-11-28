using System.Data.Entity;
using AutoHubApp.Models;

namespace AutoHubApp.Data
{
    public class AutoHubDbContext : DbContext
    {
        public AutoHubDbContext() : base("name=AutoHubDB")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Listing> Listings { get; set; }
        public DbSet<Part> Parts { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Appraisal> Appraisals { get; set; }
        public DbSet<ModelYear> ModelYears { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Configure table names to match database
            modelBuilder.Entity<User>().ToTable("User");
            modelBuilder.Entity<Vehicle>().ToTable("Vehicle");
            modelBuilder.Entity<Listing>().ToTable("Listing");
            modelBuilder.Entity<Part>().ToTable("Part");
            modelBuilder.Entity<Order>().ToTable("Order");
            modelBuilder.Entity<Appraisal>().ToTable("Appraisal");
            modelBuilder.Entity<ModelYear>().ToTable("ModelYear");

            base.OnModelCreating(modelBuilder);
        }
    }
}


