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


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
               "Server=localhost;Database=GymDB;Trusted_Connection=True;TrustServerCertificate=True;"
               );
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


            /*modelBuilder.Entity<AdminAccount>()
            .HasIndex(x => x.Username)
            .IsUnique();

            modelBuilder.Entity<AdminAccount>().HasData(new AdminAccount
            {
                AdminAccountId = 1,
                Username = "admin",
                PasswordHash = "8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92",
                IsActive = true,
                Role = "Admin"
            });*/

        }

    }
}
