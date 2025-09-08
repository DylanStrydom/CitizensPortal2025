using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using CitizenPortal.Models.Common;
using CitizenPortal.Models.Statement;

namespace CitizenPortal.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Add DbSet properties for dashboard data
        public DbSet<LatestNews> LatestNews { get; set; }
        public DbSet<LinkedAccounts> LinkedAccounts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>()
                .Property(e => e.Title)
                .HasMaxLength(8)
                .IsRequired(true);

            modelBuilder.Entity<ApplicationUser>()
                .Property(e => e.Initials)
                .HasMaxLength(8)
                .IsRequired(true);

            modelBuilder.Entity<ApplicationUser>()
                .Property(e => e.Name)
                .HasMaxLength(20)
                .IsRequired(true);

            modelBuilder.Entity<ApplicationUser>()
                .Property(e => e.Surname)
                .HasMaxLength(20)
                .IsRequired(true);

            modelBuilder.Entity<ApplicationUser>()
                .Property(e => e.IdentificationType)
                .HasMaxLength(25)
                .IsRequired(true);

            modelBuilder.Entity<ApplicationUser>()
               .Property(e => e.ID_PassportNumber)
               .HasMaxLength(20)
               .IsRequired(true);

            modelBuilder.Entity<ApplicationUser>()
               .Property(e => e.MobileNumber)
               .HasMaxLength(15)
               .IsRequired(false);

            modelBuilder.Entity<ApplicationUser>()
               .Property(e => e.WorkNumber)
               .HasMaxLength(30)
               .IsRequired(false);

            modelBuilder.Entity<ApplicationUser>()
               .Property(e => e.HomeNumber)
               .HasMaxLength(30)
               .IsRequired(false);

            modelBuilder.Entity<ApplicationUser>()
               .Property(e => e.NonStandAddLine1)
               .HasMaxLength(100)
               .IsRequired(false);

            modelBuilder.Entity<ApplicationUser>()
               .Property(e => e.NonStandAddLine2)
               .HasMaxLength(100)
               .IsRequired(false);

            modelBuilder.Entity<ApplicationUser>()
               .Property(e => e.NonStandAddLine3)
               .HasMaxLength(100)
               .IsRequired(false);

            modelBuilder.Entity<ApplicationUser>()
               .Property(e => e.DeliverySuburb)
               .HasMaxLength(100)
               .IsRequired(false);

            modelBuilder.Entity<ApplicationUser>()
               .Property(e => e.DeliveryTown)
               .HasMaxLength(100)
               .IsRequired(false);

            modelBuilder.Entity<ApplicationUser>()
               .Property(e => e.DeliveryPostalCode)
               .HasMaxLength(50)
               .IsRequired(false);

            modelBuilder.Entity<ApplicationUser>()
               .Property(e => e.PO_ADDNonStandAddLine1)
               .HasMaxLength(100)
               .IsRequired(false);

            modelBuilder.Entity<ApplicationUser>()
               .Property(e => e.PO_ADDNonStandAddLine2)
               .HasMaxLength(100)
               .IsRequired(false);

            modelBuilder.Entity<ApplicationUser>()
               .Property(e => e.PO_ADDNonStandAddLine3)
               .HasMaxLength(100)
               .IsRequired(false);

            modelBuilder.Entity<ApplicationUser>()
               .Property(e => e.PO_ADDDeliverySuburb)
               .HasMaxLength(100)
               .IsRequired(false);

            modelBuilder.Entity<ApplicationUser>()
               .Property(e => e.PO_ADDDeliveryTown)
               .HasMaxLength(100)
               .IsRequired(false);

            modelBuilder.Entity<ApplicationUser>()
              .Property(e => e.PO_ADDDeliveryPostalCode)
              .HasMaxLength(50)
              .IsRequired(false);
        }
    }
}
