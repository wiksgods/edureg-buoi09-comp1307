using System.Globalization;
using EduReg.Core;

namespace EduReg.Tests;

[TestFixture]
public class HocPhiTests
{
    // --- Bộ 10 kiểm thử gốc HP01–HP10 (TH 9.2) ---

    [Test]
    [Category("Baseline")]
    public void HP01_SoTinChiBangKhong_NemNgoaiLe()
    {
        var ex = Assert.Throws<ArgumentException>(() => HocPhi.TinhHocPhi(0, false, 'N'));
        Assert.That(ex!.Message, Does.Contain("Số tín chỉ phải dương"));
    }

    [Test]
    [Category("Baseline")]
    public void HP02_SoTinChiAm_NemNgoaiLe()
    {
        Assert.Throws<ArgumentException>(() => HocPhi.TinhHocPhi(-2, true, 'N'));
    }

    [Test]
    [Category("Baseline")]
    public void HP03_BienMotTinChiLyThuyet_KhongDien()
    {
        // 1 * 500.000 = 500.000
        Assert.That(HocPhi.TinhHocPhi(1, false, 'N'), Is.EqualTo(500_000m));
    }

    [Test]
    [Category("Baseline")]
    public void HP04_LyThuyet3TinChi_KhongDien()
    {
        // 3 * 500.000 = 1.500.000
        Assert.That(HocPhi.TinhHocPhi(3, false, 'N'), Is.EqualTo(1_500_000m));
    }

    [Test]
    [Category("Baseline")]
    public void HP05_ThucHanh3TinChi_KhongDien()
    {
        // 3 * 500.000 * 1,2 = 1.800.000
        Assert.That(HocPhi.TinhHocPhi(3, true, 'N'), Is.EqualTo(1_800_000m));
    }

    [Test]
    [Category("Baseline")]
    public void HP06_DienA_LyThuyet_Mien100PhanTram()
    {
        Assert.That(HocPhi.TinhHocPhi(3, false, 'A'), Is.EqualTo(0m));
    }

    [Test]
    [Category("Baseline")]
    public void HP07_DienA_ThucHanh_Mien100PhanTram()
    {
        Assert.That(HocPhi.TinhHocPhi(4, true, 'A'), Is.EqualTo(0m));
    }

    [Test]
    [Category("Baseline")]
    public void HP08_DienB_LyThuyet_Giam50PhanTram()
    {
        // 3 * 500.000 * 0,5 = 750.000
        Assert.That(HocPhi.TinhHocPhi(3, false, 'B'), Is.EqualTo(750_000m));
    }

    [Test]
    [Category("Baseline")]
    public void HP09_DienB_ThucHanh_Giam50PhanTram()
    {
        // 3 * 500.000 * 1,2 * 0,5 = 900.000
        Assert.That(HocPhi.TinhHocPhi(3, true, 'B'), Is.EqualTo(900_000m));
    }

    [Test]
    [Category("Baseline")]
    public void HP10_DienC_ThucHanh_Giam30PhanTram()
    {
        // 3 * 500.000 * 1,2 * 0,7 = 1.260.000
        Assert.That(HocPhi.TinhHocPhi(3, true, 'C'), Is.EqualTo(1_260_000m));
    }

    // --- Bộ 20 ca đọc từ hoc-phi.csv bằng [TestCaseSource] (TH 9.2) ---

    public static IEnumerable<TestCaseData> DocDuLieuCsv()
    {
        string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "hoc-phi.csv");
        int stt = 0;
        foreach (string line in File.ReadLines(path).Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            stt++;
            string[] cols = line.Split(',');
            int soTinChi = int.Parse(cols[0].Trim(), CultureInfo.InvariantCulture);
            bool thucHanh = bool.Parse(cols[1].Trim());
            char dien = cols[2].Trim()[0];
            decimal mongDoi = decimal.Parse(cols[3].Trim(), CultureInfo.InvariantCulture);
            yield return new TestCaseData(soTinChi, thucHanh, dien, mongDoi)
                .SetName($"CSV_{stt:D2}_TC{soTinChi}_TH{thucHanh}_Dien{dien}");
        }
    }

    [TestCaseSource(nameof(DocDuLieuCsv))]
    [Category("CsvData")]
    public void TinhHocPhi_TuTepCsv(int soTinChi, bool thucHanh, char dien, decimal mongDoi)
    {
        // Act
        decimal thucTe = HocPhi.TinhHocPhi(soTinChi, thucHanh, dien);

        // Assert
        Assert.That(thucTe, Is.EqualTo(mongDoi));
    }
}
