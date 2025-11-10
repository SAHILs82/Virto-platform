using Microsoft.EntityFrameworkCore;

namespace UserStoreMappingModule.Data
{
    // ✅ Inherit from Microsoft.EntityFrameworkCore.DbContext
    public class UserStoreMappingDbContext : DbContext
    {
        public UserStoreMappingDbContext(DbContextOptions<UserStoreMappingDbContext> options)
            : base(options)
        {
        }

        public DbSet<UserStoreMapping> UserStoreMappings { get; set; }
    }

    // ✅ Model class for table mapping
    public class UserStoreMapping
    {
        public int Id { get; set; }
        public string UserId { get; set; }   // Link to AspNetUsers
        public string Username { get; set; }
        public string StoreId { get; set; }
        public string StoreName { get; set; }
        public string CatalogID { get; set; }
        public string AccountType { get; set; }
    }
}