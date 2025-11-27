using AECAccountingSystem.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.Remoting.Contexts;

namespace AECAccountingSystem.DAL.EF
{
    public class AECAccountingContext : DbContext
    {
        public DbSet<FinancialOperation> FinancialOperations { get; set; }
        public DbSet<FinancialReport> FinancialReports { get; set; }
        public DbSet<Budget> Budgets { get; set; }

        public AECAccountingContext(DbContextOptions<AECAccountingContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FinancialOperation>()
                .HasOne(o => o.FinancialReport)
                .WithMany(r => r.FinancialOperations)
                .IsRequired(false);

            modelBuilder.Entity<PrimaryDocument>().HasKey(d => d.DocumentID);
        }
    }
}