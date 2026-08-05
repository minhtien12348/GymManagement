using GymDAL.Entities;
using Microsoft.EntityFrameworkCore;



namespace GymDAL
{
    public class GymDbContext : DbContext
    {
        public DbSet<Member> Members => Set<Member>();
        public DbSet<Trainer> Trainers => Set<Trainer>();
        public DbSet<Package> Packages => Set<Package>();
        public DbSet<Membership> Memberships => Set<Membership>();
        public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
        //public DbSet<AdminAccount> AdminAccounts => Set<AdminAccount>();

        
    public GymDbContext() : base()
    {
            this.Database.EnsureCreated();
        }


    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
    {
    }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            string connectionString = System.Configuration.ConfigurationManager
    .ConnectionStrings["GymConnectionString"]?
    .ConnectionString
    ?? "Data Source=GymDB.db";

            optionsBuilder.UseSqlite(connectionString);

        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Membership: Member (1-n) và Package (1-n)
           
            modelBuilder.Entity<Membership>().HasOne(x  => x.Member).WithMany().HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<Membership>().HasOne(x => x.Package).WithMany().HasForeignKey(x => x.PackageId).OnDelete(DeleteBehavior.Restrict);
            
            // TrainingSession: Member (1-n) và Trainer (1-n)
           
            modelBuilder.Entity<TrainingSession>().HasOne(x => x.Member).WithMany().HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TrainingSession>().HasOne(x => x.Trainer).WithMany().HasForeignKey(x => x.TrainerId).OnDelete(DeleteBehavior.Restrict);

            //// Restrict: Ngăn chặn việc xóa bản ghi cha (ví dụ: Member) nếu đang có bản ghi con (Membership) trỏ vào nó

            modelBuilder.Entity<TrainingSession>()
                .HasOne(x => x.Membership)
                .WithMany() 
                .HasForeignKey(x => x.MembershipId)
                .OnDelete(DeleteBehavior.Restrict);


            

        }

    }
}
