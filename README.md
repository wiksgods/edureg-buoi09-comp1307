# EduReg – Kiểm thử tự động (COMP1307 – Buổi 9)

- **Sinh viên:** Phùng Văn Toàn
- **MSSV:** `50.01.104.164`
- **Lớp:** `2611COMP130702` – **Nhóm:** 5

## Cấu trúc kho lưu trữ
- `java/edureg-java/`: Dự án Maven với JUnit 5, Mockito và JaCoCo (`XepLoaiTest`, `DangKyServiceTest`, `HocPhiTest`, `HocLucTest`).
- `dotnet/`: Giải pháp .NET với NUnit 4 và Coverlet (`EduReg.Core`: `HocPhi.cs`, `DiemTB.cs`; `EduReg.Tests`: `HocPhiTests.cs`, `hoc-phi.csv`, `DiemTBTests.cs`, `HocPhiAiTests.cs`).
- `.github/workflows/ci.yml`: Workflow GitHub Actions chạy tự động `mvn -B test` và `dotnet test --collect:"XPlat Code Coverage"` khi push hoặc mở Pull Request.
