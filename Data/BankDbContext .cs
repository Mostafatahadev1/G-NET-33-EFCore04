using G_NET_33_EFCore04.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_33_EFCore04.Data
{
    public class BankDbContext : DbContext
    {
        public DbSet<Branch> Branches { get; set; }

        public DbSet<Manager> Managers { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Account> Accounts { get; set; }

        public DbSet<CustomerAccount> CustomerAccounts { get; set; }

        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=BankManagementDB;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Primary Keys
            modelBuilder.Entity<Branch>()
               .HasKey(b => b.Code);

            modelBuilder.Entity<Account>()
                .HasKey(a => a.AccountNumber);

            modelBuilder.Entity<Transaction>()
                .HasKey(t => t.TransactionNumber);

            // Composite Key  customer account

            modelBuilder.Entity<CustomerAccount>()
                .HasKey(ca => new
                {
                    ca.CustomerId,
                    ca.AccountNumber
                });

            // relationships Between Branch and Manager (1:1)

            modelBuilder.Entity<Branch>()
                .HasOne(b => b.Manager)
                .WithOne(m => m.Branch)
                .HasForeignKey<Manager>(m => m.BranchCode);

            // relationships Between Branch and Account (1:m)

            modelBuilder.Entity<Account>()
               .HasOne(a => a.Branch)
               .WithMany(b => b.Accounts)
               .HasForeignKey(a => a.BranchCode);

            // relationships Between Customer  and CustomerAccount (1:m)

            modelBuilder.Entity<CustomerAccount>()
                .HasOne(ca => ca.Customer)
                .WithMany(c => c.CustomerAccounts)
                .HasForeignKey(ca => ca.CustomerId);


            // relationships Between Account  and CustomerAccount (1:m)

            modelBuilder.Entity<CustomerAccount>()
                .HasOne(ca => ca.Account)
                .WithMany(a => a.CustomerAccounts)
                .HasForeignKey(ca => ca.AccountNumber);

            // relationships Between Account  and Transaction (1:m)

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountNumber);


            modelBuilder.Entity<Account>()
                    .Property(a => a.Balance)
                    .HasPrecision(18, 2);

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasPrecision(18, 2);

            // Seeding Data From ChatGpt 
            // Seeding Branches
            modelBuilder.Entity<Branch>().HasData(

                new Branch
                {
                    Code = "CAI01",
                    Name = "Cairo Branch",
                    Address = "Cairo",
                    PhoneNumber = "01000000001"
                },

                new Branch
                {
                    Code = "ALX01",
                    Name = "Alex Branch",
                    Address = "Alexandria",
                    PhoneNumber = "01000000002"
                }

            );

            // Seeding Managers

            modelBuilder.Entity<Manager>().HasData(

                new Manager
                {
                    Id = 1,
                    FullName = "Ahmed Hassan",
                    Email = "ahmed@bank.com",
                    PhoneNumber = "01011111111",
                    HireDate = new DateTime(2020, 1, 1),
                    BranchCode = "CAI01"
                },

                new Manager
                {
                    Id = 2,
                    FullName = "Sara Mohamed",
                    Email = "sara@bank.com",
                    PhoneNumber = "01022222222",
                    HireDate = new DateTime(2021, 6, 1),
                    BranchCode = "ALX01"
                }

            );

        }
    }
}