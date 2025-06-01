using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace ProjectBlazor.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder);
            //optionsBuilder.UseSqlServer("Server=SORN\\SQLEXPRESS;Database=Project7apartment;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");

            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=10.103.0.17,1433;Database=ApartmentBlazorProject; Trusted_Connection = false; MultipleActiveResultSets = true; TrustServerCertificate = True; User Id = student;Password = Pass@sql; Encrypt = false; ");


        }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<Building> Buildings { get; set; }
        public DbSet<Floor> Floors { get; set; }
        public DbSet<RoomRental> RoomRentals { get; set; }
        public DbSet<MonthlyBill> MonthlyBills { get; set; }
        public DbSet<IssueReport> IssueReports { get; set; }
        public DbSet<RentalRequest> RentalRequests { get; set; }
       

        //protected override void OnModelCreating(ModelBuilder builder)
        //{
        //    base.OnModelCreating(builder);
        //    builder.Entity<RoomType>().HasData(
        //        new RoomType { Id = 1, TypeName = "Solo" },
        //        new RoomType { Id = 2, TypeName = "Duo" },
        //        new RoomType { Id = 3, TypeName = "Larg" }
        //    );
        //}

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    modelBuilder.Entity<RoomType>()
        //        .HasOne(rt => rt.Building)
        //        .WithMany(b => b.RoomTypes)
        //        .HasForeignKey(rt => rt.BuildingId)
        //        .OnDelete(DeleteBehavior.Restrict);

        //    modelBuilder.Entity<Floor>()
        //        .HasOne(f => f.Building)
        //        .WithMany(b => b.Floors)
        //        .HasForeignKey(f => f.BuildingId)
        //        .OnDelete(DeleteBehavior.Cascade); // OK เพราะ Building → Floor ไม่มี conflict

        //    modelBuilder.Entity<Room>()
        //        .HasOne(r => r.Floor)
        //        .WithMany(f => f.Rooms)
        //        .HasForeignKey(r => r.FloorId)
        //        .OnDelete(DeleteBehavior.Cascade); // ลบชั้นแล้วลบห้องได้

        //    modelBuilder.Entity<Room>()
        //        .HasOne(r => r.RoomType)
        //        .WithMany(rt => rt.Rooms)
        //        .HasForeignKey(r => r.RoomTypeId)
        //        .OnDelete(DeleteBehavior.Restrict);

          
        //}

    }
}
