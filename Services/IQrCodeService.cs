namespace PartyTicketManager.Services;

/// <summary>
/// Giao diện dịch vụ tạo mã QR.
/// </summary>
public interface IQrCodeService
{
    /// <summary>
    /// Tạo URI dữ liệu cho mã QR từ văn bản.
    /// </summary>
    /// <param name="text">Văn bản để mã hóa thành QR.</param>
    /// <returns>URI dữ liệu của mã QR.</returns>
    string GenerateDataUri(string text);
}
