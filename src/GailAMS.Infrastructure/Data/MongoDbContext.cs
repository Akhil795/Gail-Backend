using System.Security.Authentication;
using GailAMS.Domain.Entities;
using Microsoft.Extensions.Configuration;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace GailAMS.Infrastructure.Data;

public class MongoDbContext
{
    private readonly IMongoDatabase _db;
    public IMongoClient Client { get; }

    static MongoDbContext()
    {
        var pack = new ConventionPack
        {
            new IgnoreExtraElementsConvention(true),
            new IgnoreIfNullConvention(true)
        };
        ConventionRegistry.Register("GailAMS", pack, _ => true);

        BsonSerializer.RegisterSerializer(new DateOnlySerializer());
        BsonSerializer.RegisterSerializer(typeof(DateOnly?), new NullableDateOnlySerializer());
    }

    public MongoDbContext(IConfiguration config)
    {
        var settings = MongoClientSettings.FromConnectionString(config["MongoDB:ConnectionString"]);
        settings.SslSettings = new SslSettings
        {
            EnabledSslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,
            CheckCertificateRevocation = false
        };
        settings.AllowInsecureTls = true;
        Client = new MongoClient(settings);
        _db = Client.GetDatabase(config["MongoDB:Database"]);
        _ = CleanupAndSeedAsync();
    }

    // Collections
    public IMongoCollection<Department>           Departments           => _db.GetCollection<Department>("departments");
    public IMongoCollection<Role>                 Roles                 => _db.GetCollection<Role>("roles");
    public IMongoCollection<Permission>           Permissions           => _db.GetCollection<Permission>("permissions");
    public IMongoCollection<RoleDepartment>       RoleDepartments       => _db.GetCollection<RoleDepartment>("roleDepartments");
    public IMongoCollection<RoleLocation>         RoleLocations         => _db.GetCollection<RoleLocation>("roleLocations");
    public IMongoCollection<RolePermission>       RolePermissions       => _db.GetCollection<RolePermission>("rolePermissions");
    public IMongoCollection<User>                 Users                 => _db.GetCollection<User>("users");
    public IMongoCollection<Store>                Stores                => _db.GetCollection<Store>("stores");
    public IMongoCollection<Location>             Locations             => _db.GetCollection<Location>("locations");
    public IMongoCollection<SubLocation>          SubLocations          => _db.GetCollection<SubLocation>("subLocations");
    public IMongoCollection<EmploymentType>       EmploymentTypes       => _db.GetCollection<EmploymentType>("employmentTypes");
    public IMongoCollection<Employee>             Employees             => _db.GetCollection<Employee>("employees");
    public IMongoCollection<AssetType>            AssetTypes            => _db.GetCollection<AssetType>("assetTypes");
    public IMongoCollection<Asset>                Assets                => _db.GetCollection<Asset>("assets");
    public IMongoCollection<IssueAsset>           IssueAssets           => _db.GetCollection<IssueAsset>("issueAssets");
    public IMongoCollection<IssueAssetItem>       IssueAssetItems       => _db.GetCollection<IssueAssetItem>("issueAssetItems");
    public IMongoCollection<ReturnAsset>          ReturnAssets          => _db.GetCollection<ReturnAsset>("returnAssets");
    public IMongoCollection<ReturnAssetItem>      ReturnAssetItems      => _db.GetCollection<ReturnAssetItem>("returnAssetItems");
    public IMongoCollection<Consumable>           Consumables           => _db.GetCollection<Consumable>("consumables");
    public IMongoCollection<IssueConsumable>      IssueConsumables      => _db.GetCollection<IssueConsumable>("issueConsumables");
    public IMongoCollection<IssueConsumableItem>  IssueConsumableItems  => _db.GetCollection<IssueConsumableItem>("issueConsumableItems");
    public IMongoCollection<PreventiveMaintenance> PreventiveMaintenances => _db.GetCollection<PreventiveMaintenance>("preventiveMaintenances");
    public IMongoCollection<PmActivity>           PmActivities          => _db.GetCollection<PmActivity>("pmActivities");

    public async Task<int> GetNextIdAsync(string collectionName)
    {
        var filter = Builders<BsonDocument>.Filter.Eq("_id", collectionName);
        var update = Builders<BsonDocument>.Update.Inc("seq", 1);
        var options = new FindOneAndUpdateOptions<BsonDocument>
        {
            IsUpsert = true,
            ReturnDocument = ReturnDocument.After
        };
        var result = await _db.GetCollection<BsonDocument>("__counters")
            .FindOneAndUpdateAsync(filter, update, options);
        return result["seq"].AsInt32;
    }

    private async Task CleanupAndSeedAsync()
    {
        // Drop junction collections that may have invalid int32 _id docs from a failed migration
        var intIdFilter = new BsonDocument("_id", new BsonDocument("$type", "int"));
        await _db.GetCollection<BsonDocument>("roleDepartments").DeleteManyAsync(intIdFilter);
        await _db.GetCollection<BsonDocument>("roleLocations").DeleteManyAsync(intIdFilter);
        await _db.GetCollection<BsonDocument>("rolePermissions").DeleteManyAsync(intIdFilter);

        await SeedPermissionsAsync();
        await SeedAdminUserAsync();
    }

    private async Task SeedAdminUserAsync()
    {
        if (await Users.CountDocumentsAsync(FilterDefinition<User>.Empty) > 0) return;

        var user = new User
        {
            Id           = await GetNextIdAsync("users"),
            Name         = "Administrator",
            Username     = "admin",
            Email        = "admin@gail.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            IsActive     = true,
            CreatedAt    = DateTime.UtcNow,
            UpdatedAt    = DateTime.UtcNow
        };
        await Users.InsertOneAsync(user);
    }

    private async Task SeedPermissionsAsync()
    {
        if (await Permissions.CountDocumentsAsync(FilterDefinition<Permission>.Empty) > 0) return;

        var perms = new List<Permission>
        {
            new() { Id = 1,  Name = "Dashboard",                      Module = "Dashboard" },
            new() { Id = 2,  Name = "Admin Management",               Module = "Admin" },
            new() { Id = 3,  Name = "Department",                     Module = "Admin" },
            new() { Id = 4,  Name = "Role",                           Module = "Admin" },
            new() { Id = 5,  Name = "Permission",                     Module = "Admin" },
            new() { Id = 6,  Name = "Create Users",                   Module = "Admin" },
            new() { Id = 7,  Name = "User List",                      Module = "Admin" },
            new() { Id = 8,  Name = "Location Management",            Module = "Location" },
            new() { Id = 9,  Name = "Location",                       Module = "Location" },
            new() { Id = 10, Name = "Sub Location",                   Module = "Location" },
            new() { Id = 11, Name = "Store",                          Module = "Location" },
            new() { Id = 12, Name = "Employee Management",            Module = "Employee" },
            new() { Id = 13, Name = "Employment Type",                Module = "Employee" },
            new() { Id = 14, Name = "Employee",                       Module = "Employee" },
            new() { Id = 15, Name = "Asset Management",               Module = "Asset" },
            new() { Id = 16, Name = "Asset Type",                     Module = "Asset" },
            new() { Id = 17, Name = "Asset",                          Module = "Asset" },
            new() { Id = 18, Name = "Issue Asset",                    Module = "Asset" },
            new() { Id = 19, Name = "Issue Asset List",               Module = "Asset" },
            new() { Id = 20, Name = "Return Asset",                   Module = "Asset" },
            new() { Id = 21, Name = "Return Asset List",              Module = "Asset" },
            new() { Id = 22, Name = "Print QR Code Barcode",          Module = "Asset" },
            new() { Id = 23, Name = "Consumable Management",          Module = "Consumable" },
            new() { Id = 24, Name = "Consumable",                     Module = "Consumable" },
            new() { Id = 25, Name = "Issue Consumable",               Module = "Consumable" },
            new() { Id = 26, Name = "Issue Consumable List",          Module = "Consumable" },
            new() { Id = 27, Name = "Preventive Maintenance Manag.",  Module = "PM" },
            new() { Id = 28, Name = "Preventive Maintenance",         Module = "PM" },
            new() { Id = 29, Name = "Print P.M. Formate",             Module = "PM" },
            new() { Id = 30, Name = "Update P.M. Activity",           Module = "PM" },
            new() { Id = 31, Name = "Reports",                        Module = "Reports" },
            new() { Id = 32, Name = "User Report",                    Module = "Reports" },
            new() { Id = 33, Name = "Employee Report",                Module = "Reports" },
            new() { Id = 34, Name = "Asset Report",                   Module = "Reports" },
            new() { Id = 35, Name = "Asset Transfer Report",          Module = "Reports" },
            new() { Id = 36, Name = "Issue Asset Report",             Module = "Reports" },
            new() { Id = 37, Name = "Consumable Report",              Module = "Reports" },
            new() { Id = 38, Name = "Consumable Issue Report",        Module = "Reports" },
            new() { Id = 39, Name = "Consumable Availability Report", Module = "Reports" },
            new() { Id = 40, Name = "P.M. Activity report",           Module = "Reports" },
            new() { Id = 41, Name = "AMC warranty Due Report",        Module = "Reports" },
            new() { Id = 42, Name = "BuyBack",                        Module = "Reports" }
        };
        await Permissions.InsertManyAsync(perms);

        // Ensure counter starts at 42 for permissions
        var filter = Builders<BsonDocument>.Filter.Eq("_id", "permissions");
        var update = Builders<BsonDocument>.Update.SetOnInsert("seq", 42);
        await _db.GetCollection<BsonDocument>("__counters")
            .UpdateOneAsync(filter, update, new UpdateOptions { IsUpsert = true });
    }

    private sealed class DateOnlySerializer : SerializerBase<DateOnly>
    {
        public override DateOnly Deserialize(BsonDeserializationContext ctx, BsonDeserializationArgs args)
            => DateOnly.ParseExact(ctx.Reader.ReadString(), "yyyy-MM-dd");

        public override void Serialize(BsonSerializationContext ctx, BsonSerializationArgs args, DateOnly value)
            => ctx.Writer.WriteString(value.ToString("yyyy-MM-dd"));
    }

    private sealed class NullableDateOnlySerializer : SerializerBase<DateOnly?>
    {
        public override DateOnly? Deserialize(BsonDeserializationContext ctx, BsonDeserializationArgs args)
        {
            if (ctx.Reader.CurrentBsonType == BsonType.Null) { ctx.Reader.ReadNull(); return null; }
            return DateOnly.ParseExact(ctx.Reader.ReadString(), "yyyy-MM-dd");
        }

        public override void Serialize(BsonSerializationContext ctx, BsonSerializationArgs args, DateOnly? value)
        {
            if (!value.HasValue) ctx.Writer.WriteNull();
            else ctx.Writer.WriteString(value.Value.ToString("yyyy-MM-dd"));
        }
    }
}
