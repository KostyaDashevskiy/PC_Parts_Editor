using Microsoft.EntityFrameworkCore;
using System;

namespace PC_Parts_Editor
{
    public class AppDbContext : DbContext
    {
        // Твои таблицы (DbSet)
        public DbSet<ComputerPart> Parts { get; set; }
        public DbSet<CpuPart> Cpus { get; set; }
        public DbSet<GpuPart> Gpus { get; set; }
        public DbSet<MotherboardPart> Motherboards { get; set; }
        public DbSet<RamPart> Rams { get; set; }
        public DbSet<StoragePart> Storages { get; set; }
        public DbSet<PsuPart> Psus { get; set; }
        public DbSet<CasePart> Cases { get; set; }
        public DbSet<CoolerPart> Coolers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
#if DOCKER
    var host = Environment.GetEnvironmentVariable("DB_HOST") ?? "db";
    var dbName = Environment.GetEnvironmentVariable("DB_NAME") ?? "pc_parts_db";
    var user = Environment.GetEnvironmentVariable("DB_USER") ?? "admin";
    var pass = Environment.GetEnvironmentVariable("DB_PASS") ?? "secret_password";
    
    options.UseNpgsql($"Host={host};Database={dbName};Username={user};Password={pass}");
#else
            options.UseSqlite("Data Source=pc_parts.db");
#endif
        }
    }
}