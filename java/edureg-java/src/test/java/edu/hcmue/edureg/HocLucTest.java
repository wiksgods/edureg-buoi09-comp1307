package edu.hcmue.edureg;

import org.junit.jupiter.api.DisplayName;
import org.junit.jupiter.params.ParameterizedTest;
import org.junit.jupiter.params.provider.CsvSource;

import static org.junit.jupiter.api.Assertions.assertEquals;

@DisplayName("Bài 9.3 – Kiểm thử BVA cho HocLuc.xepLoaiHocLuc")
class HocLucTest {

    @ParameterizedTest(name = "[{index}] ĐTB {0} → {1}")
    @CsvSource({
        // Biên dưới 0.0 và giá trị âm không hợp lệ
        "-1.00, Không hợp lệ",
        "-0.01, Không hợp lệ",
        "0.00,  Yếu",
        "0.01,  Yếu",

        // Biên 2.0 (Yếu ↔ Trung bình)
        "1.99,  Yếu",
        "2.00,  Trung bình",
        "2.01,  Trung bình",

        // Biên 2.5 (Trung bình ↔ Khá)
        "2.49,  Trung bình",
        "2.50,  Khá",
        "2.51,  Khá",

        // Biên 3.2 (Khá ↔ Giỏi)
        "3.19,  Khá",
        "3.20,  Giỏi",
        "3.21,  Giỏi",

        // Biên 3.6 (Giỏi ↔ Xuất sắc)
        "3.59,  Giỏi",
        "3.60,  Xuất sắc",
        "3.61,  Xuất sắc",

        // Biên trên 4.0 và giá trị vượt 4.0 không hợp lệ
        "3.99,  Xuất sắc",
        "4.00,  Xuất sắc",
        "4.01,  Không hợp lệ",
        "5.00,  Không hợp lệ"
    })
    @DisplayName("Phân tích giá trị biên 3 giá trị cho các ngưỡng xếp loại học lực")
    void xepLoaiTheoBienBVA(double diemTB4, String mongDoi) {
        // Arrange & Act
        String thucTe = HocLuc.xepLoaiHocLuc(diemTB4);

        // Assert
        assertEquals(mongDoi, thucTe);
    }
}
