using System.Text.Json;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De04.Config;
using SauceDemo.Exam.De04.Pages;

namespace SauceDemo.Exam.De04.Tests;

/// <summary>
/// Bộ kiểm thử chi tiết sản phẩm & đối chiếu dữ liệu điều hướng (Câu 2 & Câu 3).
/// Đã loại bỏ hoàn toàn lệnh chờ cứng và XPath dài; 100% thao tác qua Page Object Model và dữ liệu JSON.
/// Lưu ý tích hợp PR #3 (TV3): sau khi thêm Tests/BaseTest.cs, đổi sang kế thừa BaseTest,
/// bỏ Driver/Settings/SetUp/TearDown tạm bên dưới và gắn [Parallelizable(ParallelScope.Fixtures)].
/// </summary>
[TestFixture]
public class LegacyProductDetailTests
{
    private IWebDriver Driver = null!;
    private TestSettings Settings = null!;

    [SetUp]
    public void SetUp()
    {
        Settings = TestSettings.Load();

        if (!string.Equals(Settings.Browser, "Chrome", StringComparison.OrdinalIgnoreCase))
        {
            throw new NotSupportedException(
                $"Trình duyệt '{Settings.Browser}' chưa được hỗ trợ. Vui lòng cấu hình Browser = Chrome trong appsettings.json.");
        }

        var options = new ChromeOptions();
        if (Settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={Settings.WindowSize}");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--incognito");
        options.AddArgument("--disable-features=PasswordLeakDetection");

        Driver = new ChromeDriver(options);
    }

    [TearDown]
    public void TearDown()
    {
        Driver?.Quit();
        Driver?.Dispose();
    }

    public static IEnumerable<TestCaseData> GetProductCases()
    {
        foreach (var item in LoadProductCases())
        {
            yield return new TestCaseData(item).SetName(item.CaseName);
        }
    }

    [Test]
    [TestCaseSource(nameof(GetProductCases))]
    public void VerifyProductDetailNavigation_ByName(ProductDetailCase productCase)
    {
        ExecuteProductDetailFlow(productCase, openByImage: false);
    }

    [Test]
    public void VerifyProductDetailNavigation_ByImage()
    {
        var firstProduct = LoadProductCases()[0];
        ExecuteProductDetailFlow(firstProduct, openByImage: true);
    }

    private void ExecuteProductDetailFlow(ProductDetailCase productCase, bool openByImage)
    {
        var loginPage = new LoginPage(
            Driver,
            Settings.TimeoutSeconds,
            Settings.DemoStepDelayMs,
            Settings.DemoTypeCharDelayMs);

        var inventoryPage = new InventoryPage(
            Driver,
            Settings.TimeoutSeconds,
            Settings.DemoStepDelayMs,
            Settings.DemoTypeCharDelayMs);

        var detailPage = new ProductDetailPage(
            Driver,
            Settings.TimeoutSeconds,
            Settings.DemoStepDelayMs,
            Settings.DemoTypeCharDelayMs);

        // 1. Đăng nhập và kiểm tra trang Inventory đã tải xong
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(Settings.StandardUser, Settings.StandardPassword);
        Assert.That(inventoryPage.IsLoaded(), Is.True, "Không điều hướng được tới trang Inventory sau khi đăng nhập.");

        var inventoryPrice = inventoryPage.GetProductPrice(productCase.ProductName);
        var initialBadgeCount = inventoryPage.GetCartBadgeCount();

        // 2. Click vào tên hoặc ảnh sản phẩm -> chuyển sang trang Detail (/inventory-item.html?id=...)
        if (openByImage)
        {
            inventoryPage.OpenProductDetailByImage(productCase.ProductName);
        }
        else
        {
            inventoryPage.OpenProductDetailByName(productCase.ProductName);
        }

        Assert.That(detailPage.IsLoaded(), Is.True, "Trang chi tiết sản phẩm chưa tải đầy đủ.");
        Assert.That(
            detailPage.CurrentUrl,
            Does.Contain("/inventory-item.html?id=").IgnoreCase,
            "URL trang chi tiết phải chứa /inventory-item.html?id=.");

        // 3. Đối chiếu Tên, Giá (100% khớp Inventory và dữ liệu chuẩn), Mô tả và Ảnh trên trang Detail
        var detailName = detailPage.GetProductName();
        var detailPrice = detailPage.GetProductPrice();
        var detailDescription = detailPage.GetProductDescription();

        Assert.Multiple(() =>
        {
            Assert.That(detailName, Is.EqualTo(productCase.ProductName), "Tên sản phẩm trên trang Detail không khớp dữ liệu chuẩn.");
            Assert.That(detailPrice, Is.EqualTo(inventoryPrice), "Giá sản phẩm trên trang Detail không khớp 100% với trang Inventory.");
            Assert.That(detailPrice, Is.EqualTo(productCase.ExpectedPrice), "Giá sản phẩm trên trang Detail không khớp dữ liệu JSON.");
            Assert.That(detailDescription, Is.Not.Empty, "Mô tả sản phẩm trên trang Detail không được để trống.");
            Assert.That(
                detailPage.IsProductImageDisplayed(productCase.Slug),
                Is.True,
                $"Ảnh sản phẩm trên trang Detail không hiển thị hoặc sai data-test cho slug '{productCase.Slug}'.");
        });

        // 4. Bấm Add to cart trên trang Detail -> nút đổi thành Remove & badge giỏ hàng tăng
        detailPage.AddToCart();
        var expectedBadgeCount = initialBadgeCount + 1;
        detailPage.WaitCartBadgeCount(expectedBadgeCount);

        Assert.Multiple(() =>
        {
            Assert.That(detailPage.IsRemoveButtonDisplayed(), Is.True, "Nút 'Remove' phải hiển thị sau khi bấm 'Add to cart' trên trang Detail.");
            Assert.That(detailPage.GetCartBadgeCount(), Is.EqualTo(expectedBadgeCount), "Badge giỏ hàng trên trang Detail phải tăng lên 1.");
        });

        // 5. Bấm Back to products -> quay lại /inventory.html và giữ nguyên trạng thái Remove + badge
        detailPage.BackToProducts();
        Assert.That(inventoryPage.IsLoaded(), Is.True, "Không quay lại được trang Inventory khi bấm 'Back to products'.");

        Assert.Multiple(() =>
        {
            Assert.That(
                inventoryPage.IsRemoveButtonDisplayed(productCase.Slug),
                Is.True,
                $"Nút Remove theo slug '{productCase.Slug}' không giữ nguyên trên trang Inventory.");
            Assert.That(
                inventoryPage.IsRemoveButtonDisplayedByName(productCase.ProductName),
                Is.True,
                $"Nút của sản phẩm '{productCase.ProductName}' trên trang Inventory phải giữ nhãn 'Remove'.");
            Assert.That(
                inventoryPage.GetCartBadgeCount(),
                Is.EqualTo(expectedBadgeCount),
                "Badge giỏ hàng trên trang Inventory phải giữ nguyên sau khi quay lại.");
        });
    }

    private static List<ProductDetailCase> LoadProductCases()
    {
        var path = Path.Combine(
            TestContext.CurrentContext.TestDirectory,
            "TestData",
            "product_detail_cases.json");

        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Không tìm thấy file dữ liệu kiểm thử: {path}", path);
        }

        var json = File.ReadAllText(path);
        var cases = JsonSerializer.Deserialize<List<ProductDetailCase>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (cases == null || cases.Count == 0)
        {
            throw new InvalidOperationException($"File dữ liệu kiểm thử rỗng hoặc không hợp lệ: {path}");
        }

        return cases;
    }
}
