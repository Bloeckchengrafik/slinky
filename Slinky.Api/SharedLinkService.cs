namespace Slinky.Api;

public class SharedLinkService(SlinkyDbContext db) : ISharedLinkService
{
    private static string GenerateRandomHash() => Guid.NewGuid().ToString("N");
    
    public SharedLink? GetByHash(string hash)
    {
        return db.SharedLinks.FirstOrDefault(p => p.Id == hash);
    }

    public SharedLink Create(string url)
    {
        var newHash = GenerateRandomHash();
        var entity = new SharedLink(newHash, url, DateTime.UtcNow);
        db.SharedLinks.Add(entity);
        db.SaveChangesAsync();
        return entity;
    }
}