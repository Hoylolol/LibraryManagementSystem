namespace Modules.Interfaces
{
    public interface ICancellationTokenService
    {
        public CancellationToken? CreateToken(string id, int timeoutSec);
        public bool CancelToken(string id);
        public CancellationToken? GetToken(string id);
    }
}
