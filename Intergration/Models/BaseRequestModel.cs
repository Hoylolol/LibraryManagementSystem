namespace Modules.Model
{
    public class BaseRequest
    {
        public string CancellationTokenId { get; set; } = string.Empty;
        public int CancellationTimeoutSecond { get; set; } = 0; // in seconds
    }
}
