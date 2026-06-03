using QRCoder;

namespace PartyTicketManager.Services;

public class QrCodeService : IQrCodeService
{
    /// <summary>
    /// Tạo URI dữ liệu cho mã QR từ văn bản.
    /// </summary>
    /// <param name="text">Văn bản để mã hóa thành QR.</param>
    /// <returns>URI dữ liệu base64 của hình ảnh PNG QR.</returns>
    public string GenerateDataUri(string text)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
        var png = new PngByteQRCode(data);
        var bytes = png.GetGraphic(10);
        return $"data:image/png;base64,{Convert.ToBase64String(bytes)}";
    }
}
