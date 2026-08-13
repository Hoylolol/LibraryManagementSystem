using System.Collections.Concurrent;
using Modules.Interfaces;

namespace Modules.Services
{
    public class CancellationTokenService : ICancellationTokenService
    {
        private readonly ConcurrentDictionary<string, CancellationTokenSource> _tokens = new();

        public CancellationToken? CreateToken(string id, int timeoutSec)
        {
            if (string.IsNullOrWhiteSpace(id))
                return null;

            CancellationTokenSource cts = ConstructToken(id, timeoutSec);
            _tokens[id] = cts;

            return cts.Token;
        }

        public bool CancelToken(string id)
        {
            bool isSucc = false;
            if (_tokens.TryRemove(id, out var cts))
            {
                cts.Cancel();
                cts.Dispose();
            }

            return isSucc;
        }

        public CancellationToken? GetToken(string id)
        {
            return _tokens.TryGetValue(id, out var cts) ? cts.Token : null;
        }

        private CancellationTokenSource ConstructToken(string id, int timeoutSec)
        {
            CancellationTokenSource cts;
            if (timeoutSec > 0)
                cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSec));
            else
                cts = new CancellationTokenSource();

            return cts;
        }
    }
}
