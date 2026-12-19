using OpenQA.Selenium;

namespace SauceDemo.Exam.De04.Pages;

/// <summary>
/// Page Object trang danh sách sản phẩm (/inventory.html).
/// Toàn bộ locator đặt private; hỗ trợ mở trang Detail bằng Tên hoặc Ảnh sản phẩm
/// và kiểm tra trạng thái nút Remove + badge giỏ hàng khi quay lại từ trang Detail.
/// </summary>
public class InventoryPage : BasePage
{
    private readonly By _inventoryContainer = By.CssSelector("[data-test='inventory-container']");
    private readonly By _inventoryItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By _itemName = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By _itemPrice = By.CssSelector("[data-test='inventory-item-price']");
    private readonly By _itemImage = By.TagName("img");
    private readonly By _cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");

    public InventoryPage(
        IWebDriver driver,
        int timeoutSeconds = 10,
        int stepDelayMs = 0,
        int typeCharDelayMs = 0)
        : base(driver, timeoutSeconds, stepDelayMs, typeCharDelayMs) { }

    public bool IsLoaded()
    {
        var loaded = WaitUrlContains("/inventory.html")
                     && WaitVisible(_inventoryContainer).Displayed;
        if (loaded)
        {
            DemoPause();
        }

        return loaded;
    }

    public string GetProductPrice(string productName)
    {
        var card = FindProductCardByName(productName);
        return card.FindElement(_itemPrice).Text.Trim();
    }

    public void OpenProductDetailByName(string productName)
    {
        var card = FindProductCardByName(productName);
        var nameEl = card.FindElement(_itemName);
        ScrollIntoView(nameEl);
        ClickElement(nameEl);
    }

    public void OpenProductDetailByImage(string productName)
    {
        var card = FindProductCardByName(productName);
        var imgEl = card.FindElement(_itemImage);
        ScrollIntoView(imgEl);
        ClickElement(imgEl);
    }

    public bool IsRemoveButtonDisplayed(string productSlug)
    {
        var removeBtnLocator = By.Id($"remove-{productSlug}");
        return WaitVisible(removeBtnLocator).Displayed;
    }

    public bool IsRemoveButtonDisplayedByName(string productName)
    {
        var card = FindProductCardByName(productName);
        var button = card.FindElement(By.TagName("button"));
        return string.Equals(button.Text.Trim(), "Remove", StringComparison.OrdinalIgnoreCase);
    }

    public int GetCartBadgeCount()
    {
        var elements = Driver.FindElements(_cartBadge);
        if (elements.Count == 0 || !elements[0].Displayed)
        {
            return 0;
        }

        return int.Parse(elements[0].Text.Trim());
    }

    private IWebElement FindProductCardByName(string productName)
    {
        WaitVisible(_inventoryContainer);
        var cards = Driver.FindElements(_inventoryItems);

        foreach (var card in cards)
        {
            var title = card.FindElement(_itemName).Text.Trim();
            if (string.Equals(title, productName, StringComparison.Ordinal))
            {
                return card;
            }
        }

        throw new NoSuchElementException($"Không tìm thấy sản phẩm '{productName}' trên trang Inventory.");
    }
}
