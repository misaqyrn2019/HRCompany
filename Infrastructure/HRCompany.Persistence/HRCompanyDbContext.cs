using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using HRCompany.Domain.Models;

namespace HRCompany.Persistence
{
    public partial class HRCompanyDbContext : DbContext
    {
        public HRCompanyDbContext()
        {
        }

        public HRCompanyDbContext(DbContextOptions<HRCompanyDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Calendar> Calendars { get; set; } = null!;
        public virtual DbSet<City> Cities { get; set; } = null!;
        public virtual DbSet<Group> Groups { get; set; } = null!;
        public virtual DbSet<InOutTime> InOutTimes { get; set; } = null!;
        public virtual DbSet<LeaveRequest> LeaveRequests { get; set; } = null!;
        public virtual DbSet<LeaveRequestApproval> LeaveRequestApprovals { get; set; } = null!;
        public virtual DbSet<PeriodeDate> PeriodeDates { get; set; } = null!;
        public virtual DbSet<Personnel> Personnel { get; set; } = null!;
        public virtual DbSet<Province> Provinces { get; set; } = null!;
        public virtual DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
        public virtual DbSet<TypeLeaveRequest> TypeLeaveRequests { get; set; } = null!;
        public virtual DbSet<UserRule> UserRules { get; set; } = null!;
        public virtual DbSet<Verify> Verifies { get; set; } = null!;

        public DbSet<WorkflowRequest> WorkflowRequests => Set<WorkflowRequest>();
        public DbSet<LeavePolicy> LeavePolicies => Set<LeavePolicy>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=HRCompany;Integrated Security=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<City>(entity =>
            {
                entity.HasOne(d => d.IdProvinceNavigation)
                    .WithMany(p => p.Cities)
                    .HasForeignKey(d => d.IdProvince)
                    .HasConstraintName("FK_City_Province");
            });

            modelBuilder.Entity<InOutTime>(entity =>
            {
                entity.HasIndex(e => new { e.IdPersonnel, e.DateTime });

                entity.HasOne(d => d.IdPersonnelNavigation)
                    .WithMany(p => p.InOutTimes)
                    .HasForeignKey(d => d.IdPersonnel)
                    .HasConstraintName("FK_CheckInCheckOut_Personnel");
            });

            modelBuilder.Entity<LeaveRequest>(entity =>
            {

                entity.HasOne(d => d.IdPersonnelNavigation)
                    .WithMany(p => p.LeaveRequests)
                    .HasForeignKey(d => d.IdPersonnel)
                    .HasConstraintName("FK_LeaveRequest_Personnel");

                entity.HasOne(d => d.IdTypeNavigation)
                    .WithMany(p => p.LeaveRequests)
                    .HasForeignKey(d => d.IdType)
                    .HasConstraintName("FK_LeaveRequest_TypeLeaveRequest");
            });

            modelBuilder.Entity<Personnel>(entity =>
            {
                entity.HasOne(d => d.IdCityNavigation)
                    .WithMany(p => p.Personnel)
                    .HasForeignKey(d => d.IdCity)
                    .HasConstraintName("FK_Personnel_City");

                entity.HasOne(d => d.IdGroupNavigation)
                    .WithMany(p => p.Personnel)
                    .HasForeignKey(d => d.IdGroup)
                    .HasConstraintName("FK_Personnel_Group");

                entity.HasOne(d => d.IdUserRuleNavigation)
                    .WithMany(p => p.Personnel)
                    .HasForeignKey(d => d.IdUserRule)
                    .HasConstraintName("FK_Personnel_UserRule");
            });

            modelBuilder.Entity<Personnel>()
                .HasOne<Personnel>().WithMany().HasForeignKey(x => x.ManagerId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<WorkflowRequest>(entity =>
            {
                entity.HasOne(x => x.Personnel).WithMany().HasForeignKey(x => x.PersonnelId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<Personnel>().WithMany().HasForeignKey(x => x.ManagerId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne<Personnel>().WithMany().HasForeignKey(x => x.AdminReviewerId).OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(x => new { x.PersonnelId, x.Status });
            });

            modelBuilder.Entity<LeavePolicy>(entity =>
            {
                entity.HasKey(x => x.MonthStart);
                entity.Property(x => x.MonthStart).HasColumnType("date");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
