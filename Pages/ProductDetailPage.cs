using OpenQA.Selenium;

namespace SauceDemo.Exam.De04.Pages;

/// <summary>
/// Page Object trang Chi tiết sản phẩm (/inventory-item.html?id=...).
/// Toàn bộ locator đặt private và đã kiểm chứng trực tiếp trên saucedemo.com.
/// </summary>
public class ProductDetailPage : BasePage
{
    private readonly By _detailContainer = By.CssSelector("[data-test='inventory-item']");
    private readonly By _productName = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By _productDescription = By.CssSelector("[data-test='inventory-item-desc']");
    private readonly By _productPrice = By.CssSelector("[data-test='inventory-item-price']");
    private readonly By _productImage = By.CssSelector("[data-test='inventory-item'] img");
    private readonly By _addToCartButton = By.CssSelector("[data-test='add-to-cart']");
    private readonly By _removeButton = By.CssSelector("[data-test='remove']");
    private readonly By _backToProductsButton = By.CssSelector("[data-test='back-to-products']");
    private readonly By _cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");

    public ProductDetailPage(
        IWebDriver driver,
        int timeoutSeconds = 10,
        int stepDelayMs = 0,
        int typeCharDelayMs = 0)
        : base(driver, timeoutSeconds, stepDelayMs, typeCharDelayMs) { }

    public bool IsLoaded()
    {
        var loaded = WaitUrlContains("/inventory-item.html")
                     && WaitVisible(_detailContainer).Displayed
                     && WaitVisible(_productName).Displayed
                     && WaitVisible(_productPrice).Displayed
                     && WaitVisible(_backToProductsButton).Displayed;
        if (loaded)
        {
            DemoPause();
        }

        return loaded;
    }

    public string GetProductName() => GetText(_productName).Trim();

    public string GetProductDescription() => GetText(_productDescription).Trim();

    public string GetProductPrice() => GetText(_productPrice).Trim();

    public bool IsProductImageDisplayed(string expectedSlug)
    {
        var img = WaitVisible(_productImage);
        var dataTest = img.GetAttribute("data-test") ?? string.Empty;
        return img.Displayed
               && string.Equals(dataTest, $"item-{expectedSlug}-img", StringComparison.OrdinalIgnoreCase);
    }

    public void AddToCart()
    {
        Click(_addToCartButton);
        WaitVisible(_removeButton);
    }

    public bool IsRemoveButtonDisplayed() => IsElementDisplayed(_removeButton);

    public int GetCartBadgeCount()
    {
        var elements = Driver.FindElements(_cartBadge);
        if (elements.Count == 0 || !elements[0].Displayed)
        {
            return 0;
        }

        return int.Parse(elements[0].Text.Trim());
    }

    public void WaitCartBadgeCount(int expectedCount)
    {
        Wait.Until(d =>
        {
            var badges = d.FindElements(_cartBadge);
            return badges.Count > 0
                   && string.Equals(badges[0].Text.Trim(), expectedCount.ToString(), StringComparison.Ordinal);
        });
    }

    public void BackToProducts() => Click(_backToProductsButton);
}
