package edu.hcmue.edureg;

import org.junit.jupiter.api.DisplayName;
import org.junit.jupiter.api.Nested;
import org.junit.jupiter.api.Tag;
import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.*;

/**
 * Thực hành 8.1 – Đo độ bao phủ cho HocPhi.tinhHocPhi.
 * Sinh viên: Phùng Văn Toàn – MSSV 50.01.104.164 – Lớp 2611COMP130702 – Nhóm 5.
 *
 * Mỗi bộ ca là một lớp lồng, gắn @Tag để có thể chạy và đo bao phủ riêng từng bộ:
 *   mvn test -Dtest=HocPhiTest -Dgroups=S   (bộ S – bao phủ câu lệnh)
 *   mvn test -Dtest=HocPhiTest -Dgroups=S,SB (bộ S + ca bổ sung → 100% nhánh)
 *   mvn test -Dtest=HocPhiTest -Dgroups=D   (bộ D – bao phủ nhánh)
 *   mvn test -Dtest=HocPhiTest -Dgroups=P   (bộ P – đường cơ sở)
 *   mvn test -Dtest=HocPhiTest -Dgroups=M   (ca bổ sung diệt đột biến)
 * Mong đợi lấy từ đặc tả R06: học phí = số tín chỉ × 500.000 × hệ số (1,2 thực hành);
 * diện A miễn 100%, diện B giảm 50%.
 */
@DisplayName("HocPhi.tinhHocPhi – R06 học phí tạm tính")
class HocPhiTest {

    private static final double SAI_SO = 0.001;

    @Nested
    @Tag("S")
    @DisplayName("Bộ S – bao phủ câu lệnh")
    class BoS {
        @Test
        @DisplayName("S1 (0, false, 'N') → ngoại lệ")
        void s1() {
            IllegalArgumentException ex = assertThrows(IllegalArgumentException.class,
                    () -> HocPhi.tinhHocPhi(0, false, 'N'));
            assertEquals("Số tín chỉ phải dương", ex.getMessage());
        }

        @Test
        @DisplayName("S2 (3, true, 'A') → 0")
        void s2() {
            assertEquals(0, HocPhi.tinhHocPhi(3, true, 'A'), SAI_SO);
        }

        @Test
        @DisplayName("S3 (3, true, 'B') → 900.000")
        void s3() {
            assertEquals(900_000, HocPhi.tinhHocPhi(3, true, 'B'), SAI_SO);
        }
    }

    @Nested
    @Tag("SB")
    @DisplayName("Bổ sung cho bộ S để đạt 100% nhánh")
    class BoSBoSung {
        @Test
        @DisplayName("S4 (3, false, 'N') → 1.500.000 – phủ nhánh Sai của 'thucHanh' và của \"dien == 'B'\"")
        void s4() {
            assertEquals(1_500_000, HocPhi.tinhHocPhi(3, false, 'N'), SAI_SO);
        }
    }

    @Nested
    @Tag("D")
    @DisplayName("Bộ D – bao phủ nhánh")
    class BoD {
        @Test
        @DisplayName("D1 (0, false, 'N') → ngoại lệ")
        void d1() {
            assertThrows(IllegalArgumentException.class, () -> HocPhi.tinhHocPhi(0, false, 'N'));
        }

        @Test
        @DisplayName("D2 (3, true, 'A') → 0")
        void d2() {
            assertEquals(0, HocPhi.tinhHocPhi(3, true, 'A'), SAI_SO);
        }

        @Test
        @DisplayName("D3 (3, false, 'B') → 750.000")
        void d3() {
            assertEquals(750_000, HocPhi.tinhHocPhi(3, false, 'B'), SAI_SO);
        }

        @Test
        @DisplayName("D4 (3, false, 'N') → 1.500.000")
        void d4() {
            assertEquals(1_500_000, HocPhi.tinhHocPhi(3, false, 'N'), SAI_SO);
        }
    }

    @Nested
    @Tag("P")
    @DisplayName("Bộ P – tập đường cơ sở (V(G) = 5)")
    class BoP {
        @Test
        @DisplayName("P1 (0, false, 'N') → ngoại lệ  [1-2-10]")
        void p1() {
            assertThrows(IllegalArgumentException.class, () -> HocPhi.tinhHocPhi(0, false, 'N'));
        }

        @Test
        @DisplayName("P2 (3, false, 'N') → 1.500.000  [1-3-5-7-9-10]")
        void p2() {
            assertEquals(1_500_000, HocPhi.tinhHocPhi(3, false, 'N'), SAI_SO);
        }

        @Test
        @DisplayName("P3 (3, true, 'N') → 1.800.000  [1-3-4-5-7-9-10]")
        void p3() {
            assertEquals(1_800_000, HocPhi.tinhHocPhi(3, true, 'N'), SAI_SO);
        }

        @Test
        @DisplayName("P4 (3, false, 'A') → 0  [1-3-5-6-9-10]")
        void p4() {
            assertEquals(0, HocPhi.tinhHocPhi(3, false, 'A'), SAI_SO);
        }

        @Test
        @DisplayName("P5 (3, false, 'B') → 750.000  [1-3-5-7-8-9-10]")
        void p5() {
            assertEquals(750_000, HocPhi.tinhHocPhi(3, false, 'B'), SAI_SO);
        }
    }

    @Nested
    @Tag("M")
    @DisplayName("Ca bổ sung – diệt đột biến (PIT)")
    class BoDotBien {
        @Test
        @DisplayName("M1 biên số tín chỉ: 1 tín chỉ là hợp lệ → 500.000")
        void m1BienMotTinChi() {
            assertEquals(500_000, HocPhi.tinhHocPhi(1, false, 'N'), SAI_SO);
        }

        @Test
        @DisplayName("M2 số tín chỉ âm (-1) → ngoại lệ")
        void m2SoTinChiAm() {
            assertThrows(IllegalArgumentException.class, () -> HocPhi.tinhHocPhi(-1, false, 'N'));
        }

        @Test
        @DisplayName("M3 thực hành + diện B: 2 TC → 2 × 500.000 × 1,2 × 0,5 = 600.000")
        void m3ThucHanhDienB() {
            assertEquals(600_000, HocPhi.tinhHocPhi(2, true, 'B'), SAI_SO);
        }
    }
}
