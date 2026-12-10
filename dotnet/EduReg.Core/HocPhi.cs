namespace EduReg.Core;

/// <summary>
/// R06 – Tính học phí tạm tính:
/// Đơn giá 500.000 đ/tín chỉ; thực hành nhân hệ số 1,2;
/// diện A miễn 100%, diện B giảm 50% (× 0,5), diện C giảm 30% (× 0,7);
/// không thuộc diện ('N') nộp 100%.
/// </summary>
public static class HocPhi
{
    public const decimal DonGia = 500_000m;

    public static decimal TinhHocPhi(int soTinChi, bool thucHanh, char dien)
    {
        if (soTinChi <= 0)
        {
            throw new ArgumentException("Số tín chỉ phải dương", nameof(soTinChi));
        }

        decimal hocPhi = soTinChi * DonGia;
        if (thucHanh)
        {
            hocPhi *= 1.2m;
        }

        if (dien == 'A')
        {
            return 0m;
        }
        if (dien == 'B')
        {
            return hocPhi * 0.5m;
        }
        if (dien == 'C')
        {
            return hocPhi * 0.7m;
        }

        return hocPhi;
    }
}
