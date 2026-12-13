namespace DomainLayer.Interface
{
    public interface ISingpassAPIAdapterGateway
    {
        public Task AuthenticateIdentity(int? clientId);

        public string GenerateQRCode(int clientId);
    }
}
