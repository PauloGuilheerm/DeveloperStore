namespace DeveloperStore.Infrastructure.Persistence.Mongo;

public class MongoSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string Database { get; set; } = "developerstore";
    public string SalesCollection { get; set; } = "sales_read_model";
}



