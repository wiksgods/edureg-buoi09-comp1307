namespace EduReg.Core;

/// <summary>
/// Bài 9.4 – Tính điểm trung bình có trọng số theo tín chỉ, làm tròn 2 chữ số thập phân.
/// </summary>
public static class DiemTB
{
    public static double TinhDiemTB(double[] diem, int[] tinChi)
    {
        if (diem is null || tinChi is null)
        {
            throw new ArgumentNullException(diem is null ? nameof(diem) : nameof(tinChi), "Mảng đầu vào không được null");
        }
        if (diem.Length != tinChi.Length)
        {
            throw new ArgumentException("Hai mảng điểm và tín chỉ phải có cùng độ dài");
        }
        if (diem.Length == 0)
        {
            return 0;
        }

        double tong = 0;
        int tongTC = 0;
        for (int i = 0; i < diem.Length; i++)
        {
            tong += diem[i] * tinChi[i];
            tongTC += tinChi[i];
        }

        if (tongTC == 0)
        {
            return 0;
        }

        return Math.Round(tong / tongTC, 2, MidpointRounding.AwayFromZero);
    }
}
