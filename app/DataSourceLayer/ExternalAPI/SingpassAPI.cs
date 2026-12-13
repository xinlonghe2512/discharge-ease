using System.Drawing;
using System.Drawing.Imaging;
using System.Net.WebSockets;
using Microsoft.AspNetCore.SignalR;
using QRCoder;

namespace DataSourceLayer.ExternalAPI
{
    public class SingpassAPI : Hub
    {
        public async Task AuthenticateSingpassQRCodeAsync(string uid)
        {
            await Clients.Group(uid).SendAsync("qrScanned");
        }

        public async Task JoinGroupAsync(string groupId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupId);
        }

        public string GenerateSingpassQRCode(int id)
        {
            // Change the URL accordingly to the launchSettings.json found in PresentationLayer/Properties
            string qrCodeText = $"http://192.168.1.154:5274/SingpassAuthenticationInput/SingpassPhoneAuthenticator/{id}";
            var qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeInfo = qrGenerator.CreateQrCode(qrCodeText, QRCodeGenerator.ECCLevel.Q);
            using (var qrCode = new QRCode(qrCodeInfo))
            {
                using (Bitmap qrBitmap = qrCode.GetGraphic(60))
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        qrBitmap.Save(ms, ImageFormat.Png);
                        byte[] bitmapArray = ms.ToArray();
                        string qrUri = $"data:image/png;base64,{Convert.ToBase64String(bitmapArray)}";
                        return qrUri;
                    }
                }
            }
        }
    }
}
