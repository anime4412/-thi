using System.Text.RegularExpressions;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De04.Config;

namespace SauceDemo.Exam.De04.Tests;

/// <summary>
/// Lớp cơ sở cho mọi Test Fixture (Câu 4 - TV3).
/// - Khởi tạo ChromeDriver theo cấu hình từ appsettings.json (Browser, Headless, WindowSize).
/// - Chạy ở chế độ ẩn danh và tắt popup cảnh báo rò rỉ mật khẩu của Chrome.
/// - Ghi log bắt đầu/kết thúc từng test bằng TestContext.Progress.WriteLine.
/// - Tự động chụp ảnh màn hình vào thư mục screenshots/ khi test FAIL.
/// </summary>
public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestSettings Settings = null!;

    [SetUp]
    public void BaseSetUp()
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
        options.AddArgument("--incognito");
        options.AddArgument("--disable-features=PasswordLeakDetection");
        options.AddArgument("--disable-save-password-bubble");
        options.AddArgument("--disable-notifications");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");

        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

        Driver = new ChromeDriver(options);
        Driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(Math.Max(Settings.TimeoutSeconds * 3, 30));

        TestContext.Progress.WriteLine(
            $"[START] {TestContext.CurrentContext.Test.ClassName}.{TestContext.CurrentContext.Test.Name} | Headless={Settings.Headless}");
    }

    [TearDown]
    public void BaseTearDown()
    {
        var testName = TestContext.CurrentContext.Test.Name;
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;

        try
        {
            if (outcome == TestStatus.Failed)
            {
                CaptureFailureScreenshot(testName);
            }
        }
        finally
        {
            TestContext.Progress.WriteLine(
                $"[END]   {TestContext.CurrentContext.Test.ClassName}.{testName} | Status={outcome}");

            Driver?.Quit();
            Driver?.Dispose();
        }
    }

    private void CaptureFailureScreenshot(string testName)
    {
        if (Driver is not ITakesScreenshot screenshotDriver)
        {
            TestContext.Progress.WriteLine($"[WARN]  Driver does not support screenshots for {testName}");
            return;
        }

        try
        {
            var screenshotsDir = ResolveScreenshotsDirectory();
            Directory.CreateDirectory(screenshotsDir);

            var safeName = Regex.Replace(testName, @"[^a-zA-Z0-9_\-]", "_");
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
            var fileName = $"FAIL_{safeName}_{timestamp}.png";
            var filePath = Path.Combine(screenshotsDir, fileName);

            screenshotDriver.GetScreenshot().SaveAsFile(filePath);
            TestContext.AddTestAttachment(filePath, $"Screenshot khi test FAIL: {testName}");
            TestContext.Progress.WriteLine($"[SHOT]  Saved failure screenshot: {filePath}");
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine($"[WARN]  Could not capture screenshot for {testName}: {ex.Message}");
        }
    }

    private static string ResolveScreenshotsDirectory()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "SauceDemo.Exam.De04.csproj")))
            {
                return Path.Combine(dir.FullName, "screenshots");
            }
            dir = dir.Parent;
        }

        return Path.Combine(TestContext.CurrentContext.TestDirectory, "screenshots");
    }
}
