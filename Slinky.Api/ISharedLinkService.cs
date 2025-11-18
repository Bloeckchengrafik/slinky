namespace Slinky.Api;

public interface ISharedLinkService
{
    SharedLink? GetByHash(string hash);
    SharedLink Create(string url);
}