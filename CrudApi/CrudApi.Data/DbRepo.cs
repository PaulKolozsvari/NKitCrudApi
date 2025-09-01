namespace CrudApi.Data
{
    #region Using Directives

    using CrudApi.Models;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata;
    using Microsoft.Extensions.Options;
    using NKit.Data.DB.LINQ;
    using NKit.Data.DB.LINQ.Models;
    using NKit.Settings.Default;
    using System;
    using System.Linq;

    #endregion //Using Directives

    public partial class DbRepo : NKitDbContext
    {
        #region Constructors

        public DbRepo(
            DbContextOptions options, 
            IOptions<NKitGeneralSettings> generalOptions, 
            IOptions<NKitDbContextSettings> dbContextOptions, 
            IOptions<NKitLoggingSettings> loggingOptions, 
            IOptions<NKitEmailClientServiceSettings> emailClientServiceSettings) : base(options, generalOptions, dbContextOptions, loggingOptions, emailClientServiceSettings)
        {
        }

        #endregion //Constructors

        #region Tables

        public virtual DbSet<User> User { get; set; }

        public virtual DbSet<Order> Order { get; set; }

        #endregion //Tables

        #region Methods

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.EnableDetailedErrors(true);
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            SetForeignKeysOnDeleteRules(modelBuilder);
            SetTableIndexes(modelBuilder);
            SetDefaultSqlTypes(modelBuilder);
            SeedUsers(modelBuilder, out Models.User adminUser, out Models.User defaultUser);
            SeedOrder(modelBuilder, out Order order);
        }

        private void SetForeignKeysOnDeleteRules(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                entityType.SetTableName(entityType.DisplayName()); // Equivalent of modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

                //Foreign keys that are not required should have a cascade null if setting them to null when the parent entity gets deleted.
                entityType.GetForeignKeys()
                    .Where(foreignKey => !foreignKey.IsOwnership && !foreignKey.IsRequired)
                    .ToList()
                    .ForEach(fk => fk.DeleteBehavior = DeleteBehavior.SetNull);

                //Foreign keys that are required should have a cascade should cascade the delete.
                entityType.GetForeignKeys()
                    .Where(foreignKey => !foreignKey.IsOwnership && foreignKey.IsRequired && foreignKey.DeleteBehavior != DeleteBehavior.Cascade)
                    .ToList()
                    .ForEach(fk => fk.DeleteBehavior = DeleteBehavior.Cascade);
            }
        }

        private void SetTableIndexes(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.UserName, "IX_User_UserName").IsUnique(true);
            });
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasIndex(e => e.OrderNumber, "IX_Order_OrderNumber").IsUnique(true);
            });
        }

        private void SetDefaultSqlTypes(ModelBuilder modelBuilder)
        {
            //Set default SQL types for .NET types:\ https://entityframeworkcore.com/knowledge-base/45463349/modelbuilder-properties---in-entity-framework-core
            foreach (IMutableProperty property in modelBuilder.Model.GetEntityTypes().SelectMany(t => t.GetProperties()).Where(p => p.ClrType == typeof(string)))
            {
                string sqlType = property.GetColumnType();
                if (sqlType == null)
                {
                    property.SetColumnType(NKitBaseModel.SQL_SERVER_VARCHAR_50);
                }
            }
        }

        private void SeedUsers(ModelBuilder modelBuilder,
            out User adminUser,
            out User defaultUser)
        {

            adminUser = new User()
            {
                UserId = Guid.Parse("91F17D0A-E2E1-4792-9E2A-85010F247079"),
                UserName = "admin",
                Password = "admin",
                DateCreated = DateTime.Now
            };
            defaultUser = new User()
            {
                UserId = Guid.Parse("A0BD1165-7C6A-4343-9773-82AFBDA5B9FA"),
                UserName = "default",
                Password = "default",
                DateCreated = DateTime.Now
            };
            modelBuilder.Entity<User>().HasData(
                adminUser,
                defaultUser
            );
        }

        public void SeedOrder(ModelBuilder modelBuilder, out Order order)
        {
            order = new Order()
            {
                OrderId = Guid.NewGuid(),
                OrderNumber = "PO123",
                DateCreated = DateTime.Now
            };
            modelBuilder.Entity<Order>().HasData(
                order);
        }

        #endregion //Methods
    }
}
