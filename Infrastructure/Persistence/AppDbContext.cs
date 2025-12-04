// Infrastructure.Persistence/AppDbContext.cs
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext() { }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public virtual DbSet<Employee> Employees => Set<Employee>();
        public virtual DbSet<AttendanceLog> AttendanceLogs => Set<AttendanceLog>();
        public virtual DbSet<Department> Departments => Set<Department>();
        public virtual DbSet<Report> Reports => Set<Report>();
        public virtual DbSet<Position> Positions => Set<Position>();
        public virtual DbSet<Location> Locations => Set<Location>();

        //        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //        {
        //            optionsBuilder.UseNpgsql(
        //"Host=nozomi.proxy.rlwy.net;Port=53940;Database=railway;Username=postgres;Password=BDJWFmpDNHANLEnHIZCzoBADUtWgXWzo;SSL Mode=Require;Trust Server Certificate=true");
        //        }
        // dotnet ef dbcontext scaffold "Host=dpg-d4k187ogjchc739s1oq0-a.oregon-postgres.render.com;Port=5432;Database=deoca_sercurity;Username=deoca_sercurity_user;Password=RI06tIZmNayZsRciXQsaHIN2OgTOxnpj;SSL Mode=Require;Trust Server Certificate=true" Npgsql.EntityFrameworkCore.PostgreSQL -o Models -f
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=dc_database;Username=postgres;Password=Abcd1234");
        //    }
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // === Employee ===
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.MSHT);


                entity.Property(e => e.MSHT).HasMaxLength(10).IsRequired();
                entity.Property(e => e.MSNV).HasMaxLength(10).IsRequired();

                entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Phone).HasMaxLength(15);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.AvatarUrl).HasMaxLength(500);
                entity.Property(e => e.Status).HasDefaultValue(1);

                entity.HasIndex(e => e.MSHT).IsUnique();
                entity.HasIndex(e => e.MSNV).IsUnique();

                //entity.HasIndex(e => e.Phone).IsUnique();
                //entity.HasIndex(e => e.Email).IsUnique();

                // SỬA: LocaltionId → LocationId
                entity.HasOne<Location>()
                      .WithMany(l => l.Employees)
                      .HasForeignKey(e => e.LocationId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.Property(e => e.PositionId)
                      .HasMaxLength(10)
                      .HasConversion<int>();

                entity.HasOne<Position>()
                      .WithMany(p => p.Employees)
                      .HasForeignKey(e => e.PositionId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.Property(e => e.DepartmentId)
                      .HasMaxLength(10)
                      .HasConversion<int>();

                entity.HasOne<Department>()
                      .WithMany(d => d.Employees)
                      .HasForeignKey(e => e.DepartmentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // === Department (CÓ TỌA ĐỘ - VỊ TRÍ PHÒNG BAN) ===
            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).UseIdentityByDefaultColumn();

                entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);

                // VỊ TRÍ PHÒNG BAN - DÙNG ĐỂ KIỂM TRA CHẤM CÔNG
                entity.Property(e => e.Longitude)
                      .HasColumnType("double precision");


                entity.Property(e => e.Latitude)
                      .HasColumnType("double precision");
                      
            });

            // === AttendanceLog ===
            modelBuilder.Entity<AttendanceLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).UseIdentityByDefaultColumn();

                entity.Property(e => e.CheckInTime).HasColumnType("timestamp").IsRequired();
                entity.Property(e => e.CheckOutTime).HasColumnType("timestamp");
                entity.Property(e => e.Note).HasMaxLength(500);

                entity.Property(e => e.CheckInLongitude).HasColumnType("double precision");
                entity.Property(e => e.CheckInLatitude).HasColumnType("double precision");
                entity.Property(e => e.CheckOutLongitude).HasColumnType("double precision");
                entity.Property(e => e.CheckOutLatitude).HasColumnType("double precision");

                entity.Property(e => e.On_site_Evidence_Image_Url).HasMaxLength(500);
                entity.Property(e => e.Off_site_Evidence_Image_Url).HasMaxLength(500);

                entity.Property(e => e.WorkingHours).HasColumnType("double precision");
                entity.Property(e => e.MSHT).HasMaxLength(10).IsRequired();

                entity.HasOne(a => a.Employee)
                      .WithMany(e => e.AttendanceLogs)
                      .HasForeignKey(a => a.MSHT)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // === Location (nếu cần nhiều địa điểm) ===
            modelBuilder.Entity<Location>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).UseIdentityByDefaultColumn();
                entity.Property(e => e.Name).HasMaxLength(200);
            });

            // === Report ===
            modelBuilder.Entity<Report>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).UseIdentityByDefaultColumn();
                entity.Property(e => e.CreatedAt).HasColumnType("timestamp").IsRequired();
                entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Content).HasMaxLength(2000).IsRequired();
                entity.Property(e => e.ImageUrl).HasMaxLength(500);

                entity.HasOne(r => r.AttendanceLog)
                      .WithMany(a => a.Reports)
                      .HasForeignKey(r => r.AttendanceLogId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // === Position ===
            modelBuilder.Entity<Position>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).UseIdentityByDefaultColumn();
                entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}