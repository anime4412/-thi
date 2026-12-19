using NUnit.Framework;
using SauceDemo.Exam.De04.Pages;

namespace SauceDemo.Exam.De04.Tests;

/// <summary>
/// ĐÃ SỬA CHUẨN TỪ BẢN NHÁP AI (Câu 5 - TV3).
/// Các lỗi đã sửa so với AI_Generated_Draft ban đầu:
/// 1. Xóa toàn bộ chờ cứng (Thread.Sleep), thay bằng WebDriverWait trong các lớp Page.
/// 2. Thay locator bịa [data-test='product-detail-title'] bằng [data-test='inventory-item-name'] (private trong ProductDetailPage).
/// 3. Thay LinkText("Back") sai loại thẻ bằng [data-test='back-to-products'] (private trong ProductDetailPage).
/// 4. Kế thừa BaseTest, gắn [Test] & [Parallelizable(ParallelScope.Fixtures)], đăng nhập qua LoginPage,
///    bỏ toàn bộ locator trong Test, kiểm tra đủ URL, Tên, Giá 100%, Add to cart -> Remove + badge và giữ Remove khi quay lại.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class AI_Generated_ProductDetailDraft : BaseTest
{
    private const string ProductName = "Sauce Labs Backpack";
    private const string ExpectedPrice = "$29.99";
    private const string ProductSlug = "sauce-labs-backpack";

    [Test]
    public void VerifyDetailAndGoBack_RefactoredFromAIDraft()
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

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(Settings.StandardUser, Settings.StandardPassword);
        Assert.That(inventoryPage.IsLoaded(), Is.True, "Phải chuyển đến trang Inventory sau khi đăng nhập.");

        var inventoryPrice = inventoryPage.GetProductPrice(ProductName);
        Assert.That(inventoryPrice, Is.EqualTo(ExpectedPrice), "Giá trên trang Inventory phải khớp dữ liệu chuẩn.");

        inventoryPage.OpenProductDetailByName(ProductName);

        Assert.That(detailPage.IsLoaded(), Is.True, "Trang chi tiết sản phẩm chưa tải đầy đủ.");
        Assert.That(detailPage.CurrentUrl, Does.Contain("/inventory-item.html?id="), "URL phải chuyển sang /inventory-item.html?id=.");
        Assert.That(detailPage.GetProductName(), Is.EqualTo(ProductName), "Tên sản phẩm trên trang Detail phải khớp.");
        Assert.That(detailPage.GetProductPrice(), Is.EqualTo(inventoryPrice), "Giá trên trang Detail phải khớp 100% với Inventory.");

        detailPage.AddToCart();
        detailPage.WaitCartBadgeCount(1);
        Assert.That(detailPage.IsRemoveButtonDisplayed(), Is.True, "Sau khi bấm Add to cart, nút phải đổi thành Remove.");
        Assert.That(detailPage.GetCartBadgeCount(), Is.EqualTo(1), "Badge giỏ hàng phải tăng lên 1.");

        detailPage.BackToProducts();
        Assert.That(inventoryPage.IsLoaded(), Is.True, "Phải quay lại /inventory.html khi bấm Back to products.");
        Assert.That(
            inventoryPage.IsRemoveButtonDisplayed(ProductSlug),
            Is.True,
            "Trạng thái nút Remove của sản phẩm phải được giữ nguyên trên Inventory.");
    }
}
