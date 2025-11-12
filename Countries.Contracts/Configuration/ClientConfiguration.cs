using Countries.Contracts.Interfaces;

namespace Countries.Contracts.Configuration
{
    public class ClientConfiguration : IClientConfiguration
    {
        public Guid RequestId { get; set; }
    }
}
