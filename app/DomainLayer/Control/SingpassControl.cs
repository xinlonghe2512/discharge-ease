using DomainLayer.Interface;

namespace DomainLayer.Control
{
    public class SingpassControl
    {
        private readonly ISingpassAPIAdapterGateway singpassAPIAdapterGateway;
        private readonly int clientId;

        public SingpassControl(ISingpassAPIAdapterGateway singpassAPIGatewayInterface)
        {
            singpassAPIAdapterGateway = singpassAPIGatewayInterface;

            // Generate a random client ID used as key to generate the QR code
            Random rnd = new Random();
            clientId = rnd.Next();
        }

        public async Task SingpassAuthentication(int? clientId)
        {
            await singpassAPIAdapterGateway.AuthenticateIdentity(clientId);
        }

        public string GenerateSingpassQRCode()
        {
            return singpassAPIAdapterGateway.GenerateQRCode(clientId);
        }

        public int GetSingpassQRCodeClientId()
        {
            return clientId;
        }
    }
}
