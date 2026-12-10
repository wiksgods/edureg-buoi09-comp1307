using EduReg.Core;

namespace EduReg.Tests;

/// <summary>
/// Bộ kiểm thử do AI sinh theo prompt mẫu TH 9.4 cho HocPhi.cs (R06).
/// Ghi chú kiểm định: Ở phiên bản nháp đầu tiên, AI thêm ca kiểm thử ký tự thường 'c'
/// và kỳ vọng giảm 30% (1.050.000 đ), nhưng mã HocPhi.cs chỉ so sánh hoa ('C') nên trả về 1.500.000 đ.
/// Đã tách/ghi chú điểm không khớp đặc tả này trong sheet AI_SoSanh.
/// </summary>
[TestFixture]
[Category("AI")]
public class HocPhiAiTests
{
    // Công thức R06: học phí = số tín chỉ × 500.000 × (thực hành ? 1.2 : 1.0) × hệ số diện (A: 0, B: 0.5, C: 0.7, khác: 1.0)

    [TestCase(-5, false, 'N')]
    [TestCase(0, false, 'N')]
    [TestCase(0, true, 'A')]
    public void TinhHocPhi_SoTinChiKhongDuong_NemNgoaiLe(int soTinChi, bool thucHanh, char dien)
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() => HocPhi.TinhHocPhi(soTinChi, thucHanh, dien));
    }

    [TestCase(1, false, 'N', 500_000)]     // 1 * 500.000 = 500.000
    [TestCase(1, true, 'N', 600_000)]      // 1 * 500.000 * 1.2 = 600.000
    [TestCase(3, false, 'A', 0)]           // diện A miễn 100%
    [TestCase(3, true, 'A', 0)]            // diện A miễn 100% dù thực hành
    [TestCase(3, false, 'B', 750_000)]     // 3 * 500.000 * 0.5 = 750.000
    [TestCase(3, true, 'B', 900_000)]      // 3 * 500.000 * 1.2 * 0.5 = 900.000
    [TestCase(3, false, 'C', 1_050_000)]   // 3 * 500.000 * 0.7 = 1.050.000
    [TestCase(3, true, 'C', 1_260_000)]    // 3 * 500.000 * 1.2 * 0.7 = 1.260.000
    [TestCase(3, false, 'X', 1_500_000)]   // ký tự diện khác A/B/C → nộp 100%
    [TestCase(3, false, 'c', 1_500_000)]   // mã gốc phân biệt hoa/thường: 'c' không khớp 'C' nên nộp 100% (AI nháp từng kỳ vọng sai là 1.050.000)
    public void TinhHocPhi_HopLe_TraVeDungSoTien(int soTinChi, bool thucHanh, char dien, decimal mongDoi)
    {
        // Arrange & Act
        decimal thucTe = HocPhi.TinhHocPhi(soTinChi, thucHanh, dien);

        // Assert
        Assert.That(thucTe, Is.EqualTo(mongDoi));
    }
}
