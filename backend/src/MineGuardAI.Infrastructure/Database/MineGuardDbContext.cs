using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MineGuardAI.Domain.Entities;


namespace MineGuardAI.Infrastructure.Database
{
    public class MineGuardDbContext : DbContext
    {
        public MineGuardDbContext(DbContextOptions<MineGuardDbContext> options) : base(options)
        {
            
        }
        public DbSet<Role> Roles  => Set<Role>();
        public DbSet<User> Users => Set<User>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<EquipmentCategory> EquipmentCategories => Set<EquipmentCategory>();
        public DbSet<Equipment> Equipment => Set<Equipment>();
        public DbSet<EquipmentSpecification> EquipmentSpecifications => Set<EquipmentSpecification>();
        public DbSet<Technician> Technicians => Set<Technician>();
        public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();
        public DbSet<WorkOrderActivity> WorkOrderActivities => Set<WorkOrderActivity>();
        public DbSet<Inspection> Inspections => Set<Inspection>();
        public DbSet<AIRecommendation> AIRecommendations => Set<AIRecommendation>();
        public DbSet<MaintenanceSchedule> MaintenanceSchedules => Set<MaintenanceSchedule>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MineGuardDbContext).Assembly);
        }




    }
}