using EduReg.Core;

namespace EduReg.Tests;

[TestFixture]
public class DiemTBTests
{
    private const double DungSai = 1e-6;

    [Test]
    public void TinhDiemTB_MangRong_TraVeKhong()
    {
        // Arrange
        double[] diem = [];
        int[] tinChi = [];

        // Act
        double thucTe = DiemTB.TinhDiemTB(diem, tinChi);

        // Assert
        Assert.That(thucTe, Is.EqualTo(0.0).Within(DungSai));
    }

    [Test]
    public void TinhDiemTB_MotPhanTu_TraVeChinhDiemDo()
    {
        // Arrange
        double[] diem = [8.25];
        int[] tinChi = [3];

        // Act
        double thucTe = DiemTB.TinhDiemTB(diem, tinChi);

        // Assert
        Assert.That(thucTe, Is.EqualTo(8.25).Within(DungSai));
    }

    [Test]
    public void TinhDiemTB_HaiPhanTu_TinhDungTrongSo()
    {
        // Arrange: (8.0 * 3 + 6.0 * 1) / (3 + 1) = 30.0 / 4 = 7.50
        double[] diem = [8.0, 6.0];
        int[] tinChi = [3, 1];

        // Act
        double thucTe = DiemTB.TinhDiemTB(diem, tinChi);

        // Assert
        Assert.That(thucTe, Is.EqualTo(7.50).Within(DungSai));
    }

    [Test]
    public void TinhDiemTB_NhieuPhanTu_LamTronHaiChuSo()
    {
        // Arrange: (8.5*3 + 7.2*4 + 9.0*2 + 6.5*3 + 8.0*2) / 14 = 107.8 / 14 = 7.70
        // Thử ca có phần thập phân dài: (8.0*3 + 7.0*2 + 9.0*2) / 7 = 56 / 7 = 8.0;
        // Ca chia lẻ: (8.3*3 + 7.4*2 + 6.9*4) / (3+2+4) = 67.3 / 9 = 7.4777... -> 7.48
        double[] diem = [8.3, 7.4, 6.9, 8.0, 7.0];
        int[] tinChi = [3, 2, 4, 0, 0];

        // Act
        double thucTe = DiemTB.TinhDiemTB(diem, tinChi);

        // Assert
        Assert.That(thucTe, Is.EqualTo(7.48).Within(DungSai));
    }

    [Test]
    public void TinhDiemTB_TongTinChiBangKhong_TraVeKhong()
    {
        // Arrange
        double[] diem = [8.0, 9.0];
        int[] tinChi = [0, 0];

        // Act
        double thucTe = DiemTB.TinhDiemTB(diem, tinChi);

        // Assert
        Assert.That(thucTe, Is.EqualTo(0.0).Within(DungSai));
    }

    [Test]
    public void TinhDiemTB_HaiMangKhacDoDai_NemArgumentException()
    {
        // Arrange
        double[] diem = [8.0, 7.5, 9.0];
        int[] tinChi = [3, 2];

        // Act & Assert
        Assert.Throws<ArgumentException>(() => DiemTB.TinhDiemTB(diem, tinChi));
    }

    [Test]
    public void TinhDiemTB_MangNull_NemArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => DiemTB.TinhDiemTB(null!, [3]));
        Assert.Throws<ArgumentNullException>(() => DiemTB.TinhDiemTB([8.0], null!));
    }
}
