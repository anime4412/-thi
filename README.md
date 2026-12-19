# SauceDemo.Exam.De04 — Kiểm thử Chi tiết Sản phẩm & Đối chiếu Dữ liệu Điều hướng

[![Automated Tests CI](https://github.com/anime4412/-thi/actions/workflows/tests.yml/badge.svg)](https://github.com/anime4412/-thi/actions/workflows/tests.yml)

---

## 1. Giới thiệu dự án

- **Môn học:** Kiểm thử nâng cao cùng AI (`KiemthunangcaobangAI`) — FPT Polytechnic
- **Mã đề:** `DE-04`
- **Chủ đề:** Kiểm thử Chi tiết Sản phẩm & Đối chiếu Dữ liệu Điều hướng (`/inventory.html` ↔ `/inventory-item.html?id=...`)
- **Hệ thống kiểm thử:** https://www.saucedemo.com/
- **Repository (Public):** https://github.com/anime4412/-thi

---

## 2. Danh sách thành viên nhóm (4 người)

| STT | Vai trò | Họ và tên | MSSV | GitHub | Nhánh Git & PR | Phần phụ trách |
|---|---|---|---|---|---|---|
| 1 | **TV1 (Trưởng nhóm)** | Nguyễn Hữu Dương | `TB02357` | `@anime4412` | `feat/cau1-pom` (PR #1) | **Câu 1** (POM & locator `private`) + **Câu 6** (Khởi tạo repo & merge PR) |
| 2 | **TV2** | Trương Giang Sơn | `TB02325` | `@giangson2562002-design` | `feat/cau2-3-tests-data` (PR #2) | **Câu 2** (Luồng chi tiết SP & `WebDriverWait`) + **Câu 3** (Config & Data-Driven JSON) |
| 3 | **TV3** | Đào Quốc Thịnh | `TB02295` | `@daoquocthinh1-create` | `feat/cau4-5-report-ai` (PR #3) | **Câu 4** (Parallel, Log, `.trx`, ảnh lỗi) + **Câu 5** (Thẩm định & bắt lỗi AI) |
| 4 | **TV4** | Lê Huy Nam | `TB02284` | `@lhn6032009-svg` | `ci/cau7-8-actions-docs` (PR #4) | **Câu 7** (GitHub Actions CI) + **Câu 8** (`README.md`, badge & `screenshots/`) |

---

## 3. Công nghệ & Kiến trúc

- **.NET 8 / C#** (`SauceDemo.Exam.De04.csproj`)
- **NUnit 4** (`4.2.2`) + **NUnit3TestAdapter** (`4.6.0`) — hỗ trợ `[Parallelizable(ParallelScope.Fixtures)]`, `[TestCaseSource]`
- **Selenium WebDriver 4** (`4.25.0`) + `WebDriverWait` (không còn `Thread.Sleep` trong mã nguồn thực thi)
- **Page Object Model (POM)** — toàn bộ locator đặt `private` trong `Pages/`, không lộ `By.*` trong `Tests/`
- **Data-Driven Testing** từ `TestData/product_detail_cases.json` (đủ 6 sản phẩm trên SauceDemo)
- **GitHub Actions CI** — tự động chạy Chrome Headless khi `push` / `pull_request` vào `main`, xuất `.trx` và upload artifact (`TestResults/`, `screenshots/`)

### 6 sản phẩm kiểm thử Data-Driven

| # | `CaseName` | `ProductName` | `ExpectedPrice` | `Slug` |
|---|---|---|---|---|
| 1 | `Detail_Backpack` | `Sauce Labs Backpack` | `$29.99` | `sauce-labs-backpack` |
| 2 | `Detail_BikeLight` | `Sauce Labs Bike Light` | `$9.99` | `sauce-labs-bike-light` |
| 3 | `Detail_BoltTShirt` | `Sauce Labs Bolt T-Shirt` | `$15.99` | `sauce-labs-bolt-t-shirt` |
| 4 | `Detail_FleeceJacket` | `Sauce Labs Fleece Jacket` | `$49.99` | `sauce-labs-fleece-jacket` |
| 5 | `Detail_Onesie` | `Sauce Labs Onesie` | `$7.99` | `sauce-labs-onesie` |
| 6 | `Detail_RedTShirt` | `Test.allTheThings() T-Shirt (Red)` | `$15.99` | `test.allthethings()-t-shirt-(red)` |

---

## 4. Cấu trúc thư mục

```text
.
├── .github/
│   └── workflows/
│       └── tests.yml                   # GitHub Actions CI (Chrome Headless + upload artifact)
├── Config/
│   ├── ProductDetailCase.cs            # Model ánh xạ dữ liệu từ JSON
│   └── TestSettings.cs                 # Đọc appsettings.json + override env HEADLESS / INCLUDE_FAIL_DEMO
├── Pages/
│   ├── BasePage.cs                     # Hàm WebDriverWait & DemoPause/gõ chậm (Task.Delay)
│   ├── InventoryPage.cs                # POM trang danh sách sản phẩm (/inventory.html)
│   ├── LoginPage.cs                    # POM trang đăng nhập
│   └── ProductDetailPage.cs            # POM trang chi tiết sản phẩm (/inventory-item.html)
├── TestData/
│   └── product_detail_cases.json       # Bộ 6 sản phẩm Data-Driven
├── Tests/
│   ├── AI_Generated_Draft.cs           # Bản test AI sau khi thẩm định & sửa chuẩn
│   ├── BaseTest.cs                     # Khởi tạo ChromeDriver, logging [START]/[END], chụp ảnh khi FAIL
│   ├── DemoFailScreenshotTests.cs      # Ca demo fail chủ đích ([Category("FailDemo")])
│   └── LegacyProductDetailTests.cs     # Kiểm thử luồng Inventory <-> Detail (đã refactor)
├── screenshots/                        # Ảnh chụp lỗi tự động & ảnh minh chứng
├── AI_Audit_Report.md                  # Prompt, bảng GIỮ/BỎ/SỬA & biên bản bắt 4 lỗi AI
├── appsettings.json                    # Cấu hình BaseUrl, Browser, Headless, TimeoutSeconds, WindowSize...
├── SauceDemo.Exam.De04.csproj
├── SauceDemo.Exam.De04.sln
└── README.md
```

---

## 5. Hướng dẫn chạy kiểm thử

### Yêu cầu môi trường
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (hoặc mới hơn hỗ trợ target `net8.0`)
- Trình duyệt **Google Chrome** (Selenium Manager của Selenium 4 tự tải ChromeDriver tương ứng)

### 5.1. Clone & Build dự án

```powershell
git clone https://github.com/anime4412/-thi.git
cd -thi

dotnet restore
dotnet build SauceDemo.Exam.De04.sln --configuration Release
```

### 5.2. Chạy kiểm thử có giao diện (gồm cả ca Demo Fail chụp ảnh lỗi)

```powershell
dotnet test -- NUnit.NumberOfTestWorkers=1
```

### 5.3. Chạy bộ test chuẩn XANH 100% & xuất báo cáo `.trx`

```powershell
dotnet test --filter "TestCategory!=FailDemo" --logger "trx;LogFileName=test-results.trx" --results-directory ./TestResults
```

### 5.4. Chạy chế độ Headless giống GitHub Actions CI (3 lần liên tiếp)

**PowerShell (Windows):**
```powershell
$env:HEADLESS="true"
$env:INCLUDE_FAIL_DEMO="false"
1..3 | ForEach-Object {
    Write-Host "=== LAN $_ ==="
    dotnet test SauceDemo.Exam.De04.sln --no-build --configuration Release --filter "TestCategory!=FailDemo" --logger "trx;LogFileName=test-results-run$_.trx" --results-directory ./TestResults
}
Remove-Item Env:HEADLESS, Env:INCLUDE_FAIL_DEMO
```

**Bash (macOS / Linux):**
```bash
for i in 1 2 3; do
  echo "=== LAN $i ==="
  HEADLESS=true INCLUDE_FAIL_DEMO=false dotnet test SauceDemo.Exam.De04.sln --no-build --configuration Release --filter "TestCategory!=FailDemo" --logger "trx;LogFileName=test-results-run${i}.trx" --results-directory ./TestResults
done
```

### 5.5. Tùy chỉnh cấu hình (`appsettings.json`)

| Thuộc tính | Giá trị mặc định | Mô tả | Biến môi trường ghi đè |
|---|---|---|---|
| `BaseUrl` | `"https://www.saucedemo.com/"` | URL hệ thống kiểm thử | — |
| `Browser` | `"Chrome"` | Trình duyệt chạy test | — |
| `Headless` | `false` | Bật/tắt chạy ẩn trình duyệt | `HEADLESS=true` / `false` |
| `TimeoutSeconds` | `10` | Thời gian chờ tối đa cho `WebDriverWait` | — |
| `WindowSize` | `"1920,1080"` | Kích thước cửa sổ trình duyệt | — |
| `StandardUser` | `"standard_user"` | Tài khoản đăng nhập chuẩn | — |
| `StandardPassword` | `"secret_sauce"` | Mật khẩu đăng nhập chuẩn | — |
| `DemoStepDelayMs` | `900` | Độ trễ quan sát giữa các bước (ms, `Task.Delay`) | — |
| `DemoTypeCharDelayMs` | `70` | Độ trễ gõ phím từng ký tự (ms, `Task.Delay`) | — |
| `IncludeFailDemo` | `true` | Bật/tắt ca `[Category("FailDemo")]` | `INCLUDE_FAIL_DEMO=true` / `false` |

---

## 6. Quy trình CI/CD GitHub Actions (Câu 7)

Mỗi khi `push` hoặc mở `pull_request` vào nhánh `main` (hoặc chạy thủ công qua `workflow_dispatch`), workflow `Automated Tests CI` ([.github/workflows/tests.yml](.github/workflows/tests.yml)) tự động thực hiện:
1. Checkout mã nguồn (`actions/checkout@v4`) & cài đặt **.NET 8 SDK** (`actions/setup-dotnet@v4`).
2. Kiểm tra phiên bản **Google Chrome** trên runner `ubuntu-latest`.
3. Chạy `dotnet restore` và `dotnet build --no-restore --configuration Release`.
4. Chạy bộ test chuẩn với `HEADLESS="true"`, `INCLUDE_FAIL_DEMO="false"` và `--filter "TestCategory!=FailDemo"`.
5. Xuất báo cáo NUnit dạng `.trx` vào `TestResults/test-results.trx`.
6. Upload artifact `test-results-and-screenshots` (gồm `TestResults/` và `screenshots/`) với `if: always()` (`actions/upload-artifact@v4`, lưu 14 ngày).

---

## 7. Kết quả kiểm thử thực tế (ngày `2026-12-19`)

### 7.1. Build (`Release`)
- `dotnet build SauceDemo.Exam.De04.sln --configuration Release` → **Build succeeded (0 Warning, 0 Error)** trong `16.27s`.
- Audit mã nguồn: **0** lệnh `Thread.Sleep` thực thi, **0** tham chiếu `By.*` trong thư mục `Tests/`.

### 7.2. Chạy ổn định 3 lần liên tiếp đều XANH (Câu 2 — Headless)

Lệnh chạy: `HEADLESS=true INCLUDE_FAIL_DEMO=false` + `--filter "TestCategory!=FailDemo"`

| Lần chạy | Passed | Failed | Skipped | Total | Thời gian | File báo cáo `.trx` |
|---|---:|---:|---:|---:|---|---|
| Lần 1 | **8** | 0 | 0 | 8 | `1 m 54 s` | `TestResults/test-results-run1.trx` |
| Lần 2 | **8** | 0 | 0 | 8 | `1 m 55 s` | `TestResults/test-results-run2.trx` |
| Lần 3 | **8** | 0 | 0 | 8 | `1 m 51 s` | `TestResults/test-results.trx` |

Chi tiết 8/8 ca kiểm thử từ `TestResults/test-results.trx` (Lần 3):

| Test Case | Kết quả | Thời gian |
|---|---|---|
| `Detail_Backpack` | Passed | `16.03s` |
| `Detail_BikeLight` | Passed | `15.58s` |
| `Detail_BoltTShirt` | Passed | `16.26s` |
| `Detail_FleeceJacket` | Passed | `15.74s` |
| `Detail_Onesie` | Passed | `16.07s` |
| `Detail_RedTShirt` | Passed | `16.56s` |
| `VerifyProductDetailNavigation_ByImage` | Passed | `15.51s` |
| `VerifyDetailAndGoBack_RefactoredFromAIDraft` | Passed | `15.43s` |

### 7.3. Kiểm chứng tự động chụp ảnh màn hình khi FAIL (Câu 4)

Chạy `HEADLESS=true INCLUDE_FAIL_DEMO=true` với `--filter "TestCategory=FailDemo"`:
- Log ghi đầy đủ `[START]`, `[SHOT] Saved failure screenshot: ...`, `[END] | Status=Failed`.
- Ảnh chụp tự động từ `BaseTest.TearDown`:

![Ảnh chụp màn hình tự động khi ca FailDemo thất bại](screenshots/FAIL_Login_WithInvalidPassword_DemoFailCapturesScreenshot_20261219_115302_512.png)

### 7.4. Pull Requests & GitHub Actions CI
- Tab Pull Requests (PR #1–#4): https://github.com/anime4412/-thi/pulls?q=is%3Apr+is%3Aclosed
- Tab GitHub Actions (`Automated Tests CI`): https://github.com/anime4412/-thi/actions/workflows/tests.yml
