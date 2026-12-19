# BÁO CÁO THẨM ĐỊNH AI (Câu 5 / Y7) — ĐỀ 04: Kiểm thử Chi tiết Sản phẩm & Đối chiếu Dữ liệu Điều hướng

- **Nhóm:** Nhóm 4 thành viên (`DE-04`)
- **Thành viên phụ trách chính (TV3):** `daoquocthinh1-create`
- **Nguyên tắc:** *AI soạn, người duyệt — mọi locator và assertion đều phải đối chiếu trực tiếp trên trang thật `https://www.saucedemo.com/`.*

---

## 1. Prompt đã sử dụng để sinh bộ Test Case
> *(Prompt nguyên văn đã dùng để yêu cầu AI sinh bộ test case cho tính năng Chi tiết Sản phẩm & Đối chiếu Dữ liệu Điều hướng trên SauceDemo)*

```text
Bạn là QA Automation Engineer. Hãy đề xuất 8 test case (gồm positive, negative,
edge case) để kiểm thử tính năng "Chi tiết Sản phẩm & Đối chiếu Dữ liệu Điều hướng"
giữa trang /inventory.html và /inventory-item.html?id=... trên https://www.saucedemo.com/.

Yêu cầu đầu ra:
1. Định dạng bảng gồm: STT, Tên test case, Các bước thực hiện, Kết quả mong đợi.
2. Tập trung vào: mở chi tiết bằng tên/ảnh sản phẩm, đối chiếu Tên/Giá/Mô tả giữa
   Inventory và Detail, thêm/xóa giỏ hàng từ trang Detail và đồng bộ badge, quay lại
   bằng nút "Back to products".
3. Không bịa tính năng không tồn tại trên SauceDemo (ví dụ: không có đánh giá sao,
   không có chọn size/màu, không có mã giảm giá).
```

---

## 2. Bảng chọn lọc Test Case (GIỮ / BỎ / SỬA)
> *(Thẩm định 8 test case AI đề xuất — ghi rõ lý do loại/sửa **5 test case**, vượt yêu cầu tối thiểu ≥ 3)*

| STT | Tên Test Case AI đề xuất | Quyết định (GIỮ / BỎ / SỬA) | Lý do thẩm định |
|-----|--------------------------|-----------------------------|----------------|
| 1 | Mở chi tiết sản phẩm bằng cách click **Tên sản phẩm** -> đối chiếu Tên & Giá 100% | **GIỮ** | Đúng nghiệp vụ cốt lõi Đề 04; locator thật `[data-test='inventory-item-name']` và `[data-test='inventory-item-price']` giống nhau trên cả 2 trang. Đã đưa vào Data-Driven JSON đủ 6 sản phẩm. |
| 2 | Bấm `Add to cart` trên Detail -> đổi thành `Remove`, badge tăng, `Back to products` giữ nguyên `Remove` | **GIỮ** | Đúng yêu cầu Câu 2; kiểm tra được đồng bộ state giỏ hàng giữa `/inventory-item.html` và `/inventory.html`. |
| 3 | Mở chi tiết bằng cách click **Ảnh sản phẩm** rồi kiểm tra ảnh & mô tả | **SỬA** | AI dùng chung 1 locator ảnh cho cả 2 trang (`[data-test='inventory-item-...-img']`). Thực tế trên DOM, trang Inventory có tiền tố `inventory-item-{slug}-img` nhưng trang Detail là `item-{slug}-img`. Cần sửa locator trong `ProductDetailPage`. |
| 4 | Nhập URL `/inventory-item.html?id=999` mong đợi hiển thị trang lỗi 404 tiếng Việt | **BỎ** | Trên `saucedemo.com` (React SPA demo), truy cập `id=999` không trả về trang 404 tiếng Việt mà hiển thị thông báo `ITEM NOT FOUND` không phải luồng chính của đề. |
| 5 | Kiểm tra nút `Back` quay về trang trước đó | **SỬA** | AI giả định nút là thẻ `<a>` có chữ `"Back"`. Thực tế là thẻ `<button data-test="back-to-products">Back to products</button>`. Sửa tên bước và locator chuẩn. |
| 6 | Kiểm tra người dùng chọn size S/M/L và màu sắc trên trang Detail | **BỎ** | Tính năng bịa — `saucedemo.com` không có dropdown chọn size/màu sắc trên trang chi tiết sản phẩm. |
| 7 | Kiểm tra gửi đánh giá 5 sao và bình luận sản phẩm | **BỎ** | Tính năng bịa — trang web mẫu không có hệ thống review/rating. |
| 8 | Thêm sản phẩm `Test.allTheThings() T-Shirt (Red)` qua CSS selector nối chuỗi slug | **SỬA** | Slug chứa dấu chấm `.` và ngoặc đơn `()` (`test.allthethings()-t-shirt-(red)`) khiến CSS selector dễ lỗi syntax. Đã sửa sang ưu tiên `By.Id($"add-to-cart-{slug}")` và `By.Id($"remove-{slug}")`. |

---

## 3. Biên bản Bắt lỗi AI (Đối chiếu `Tests/AI_Generated_Draft.cs`)
> *(Đã thẩm định trực tiếp trên DevTools của `https://www.saucedemo.com/` và sửa thành code chuẩn trong `Tests/AI_Generated_Draft.cs`)*

| STT | Loại lỗi | Đoạn code AI viết sai | Thực tế trên `saucedemo.com` & Cách phát hiện | Cách nhóm đã sửa |
|-----|----------|-----------------------|-----------------------------------------------|------------------|
| 1 | `Thread.Sleep` (chờ cứng) | `Thread.Sleep(1500);` | Chờ cứng gây chậm, dễ flaky khi mạng chậm và vi phạm **điều kiện liệt** của đề (< 50 điểm). | Xóa bỏ hoàn toàn, thay bằng `WebDriverWait` (`WaitVisible`, `WaitClickable`) trong `BasePage` và các Page Object. |
| 2 | Bịa locator không tồn tại | `driver.FindElement(By.CssSelector("[data-test='product-detail-title']"))` | Mở DevTools kiểm tra thẻ tên sản phẩm ở `/inventory-item.html?id=4` cho thấy locator thật là `[data-test='inventory-item-name']` (không có `product-detail-title` -> gây `NoSuchElementException`). | Khai báo `private readonly By _productName = By.CssSelector("[data-test='inventory-item-name']");` trong `ProductDetailPage`. |
| 3 | Sai loại thẻ HTML & nội dung text | `driver.FindElement(By.LinkText("Back")).Click();` | Trên DOM thật, nút quay lại là `<button class="btn btn_secondary back btn_large inventory_details_back_button" data-test="back-to-products">Back to products</button>`, **không phải** thẻ `<a>` và text không phải `"Back"`. | Chuyển sang `private readonly By _backToProductsButton = By.CssSelector("[data-test='back-to-products']");` trong `ProductDetailPage`. |
| 4 | Thiếu luồng nghiệp vụ, sai cấu trúc NUnit & vi phạm POM | Class không có `[TestFixture]`, method thiếu `[Test]`, nhận tham số `IWebDriver driver`, chưa đăng nhập, lộ `By.XPath("//div[text()='Sauce Labs Backpack']")` trong `Tests/`, không assert giá/giỏ hàng | NUnit không thể discover/chạy test method thiếu `[Test]` và có tham số tự do; chưa đăng nhập nên không vào được `/inventory.html`; lộ `By.*` trong `Tests/` vi phạm điều kiện liệt POM; thiếu kiểm tra giá tiền, `Add to cart` -> `Remove`, badge giỏ hàng và giữ trạng thái `Remove` khi quay lại. | Cho class kế thừa `BaseTest`, gắn `[TestFixture]`, `[Parallelizable(ParallelScope.Fixtures)]`, `[Test]`; đăng nhập qua `LoginPage`; gọi hoàn toàn qua `InventoryPage` & `ProductDetailPage` (0 `By.*` trong Test); assert đầy đủ URL, Tên, Giá 100%, `Remove`, badge = 1 và giữ `Remove` sau khi quay lại. |

---

## 4. Checklist thẩm định 6 điểm cho Code AI sinh ra
- [x] 1. Không còn `Thread.Sleep` trong toàn bộ các file phụ trách (`BaseTest.cs`, `DemoFailScreenshotTests.cs`, `AI_Generated_Draft.cs`).
- [x] 2. Mọi locator đều đã kiểm chứng tồn tại trên DevTools của `saucedemo.com` (ưu tiên `data-test` / `id`).
- [x] 3. Đúng chuẩn Page Object Model (locator để `private` trong Page, Test không gọi trực tiếp `By.*`).
- [x] 4. Assertion kiểm tra đúng nghiệp vụ thực tế (URL, Tên, Giá 100%, `Add to cart` -> `Remove`, badge giỏ hàng, `Back to products` giữ `Remove`).
- [x] 5. Không hardcode URL/credentials trong test (đã đọc từ `appsettings.json` qua `TestSettings.Load()` và hỗ trợ override bằng biến môi trường `HEADLESS`, `INCLUDE_FAIL_DEMO`).
- [x] 6. Build thành công và sẵn sàng chạy song song trên local & Chrome headless CI (chờ TV4 hoàn thiện workflow PR #4).
