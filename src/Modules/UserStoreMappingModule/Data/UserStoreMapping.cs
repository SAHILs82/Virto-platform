namespace UserStoreMappingModule.Data
{
    public class UserStoreMapping
    {
        public string Id { get; set; }           // Primary key
        public string UserId { get; set; }       // Linked to AspNetUsers.Id
        public string Username { get; set; }     // UserName
        public string StoreId { get; set; }      // Store ID
        public string StoreName { get; set; }    // Store Name
        public string AccountType { get; set; }  // Admin, Customer, etc.
        public string CatalogID { get; set; }    // Catalog reference
    }
}
