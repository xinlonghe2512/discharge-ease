using DataSourceLayer.ExternalAPI;
using DomainLayer.Interface;

namespace DataSourceLayer.Gateway
{
    public class SingpassAPIAdapterGateway : ISingpassAPIAdapterGateway
    {
        private readonly SingpassAPI _singpassApi;

        public SingpassAPIAdapterGateway(SingpassAPI singpassApi)
        {
            _singpassApi = singpassApi;
        }

        public async Task AuthenticateIdentity(int? clientId)
        {
            await _singpassApi.AuthenticateSingpassQRCodeAsync(clientId.ToString());
        }

        public string GenerateQRCode(int clientId)
        {
            return _singpassApi.GenerateSingpassQRCode(clientId);
        }
    }
}
