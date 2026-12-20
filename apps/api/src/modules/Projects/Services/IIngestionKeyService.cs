namespace api.src.Modules.Projects.Services;

public interface IIngestionKeyService
{
    GeneratedIngestionKey Generate();

    bool Verify(string hash, string rawKey);
}
