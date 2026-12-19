using NUnit.Framework;
using SauceDemo.Exam.De04.Pages;

namespace SauceDemo.Exam.De04.Tests;

/// <summary>
/// Ca kiểm thử minh họa cơ chế tự động chụp ảnh màn hình khi test FAIL (Câu 4 - TV3).
/// Được gắn [Category("FailDemo")] và điều khiển bởi Settings.IncludeFailDemo
/// (biến môi trường INCLUDE_FAIL_DEMO hoặc appsettings.json) để tự bỏ qua trên CI xanh.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
[Category("FailDemo")]
public class DemoFailScreenshotTests : BaseTest
{
    [Test]
    public void Login_WithInvalidPassword_DemoFailCapturesScreenshot()
    {
        if (!Settings.IncludeFailDemo)
        {
            Assert.Ignore("Bỏ qua ca FailDemo vì INCLUDE_FAIL_DEMO=false.");
        }

        var loginPage = new LoginPage(
            Driver,
            Settings.TimeoutSeconds,
            Settings.DemoStepDelayMs,
            Settings.DemoTypeCharDelayMs);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(Settings.StandardUser, "wrong_password_demo");

        // Cố tình assert sai để chứng minh BaseTest.TearDown tự chụp ảnh màn hình .png vào screenshots/
        Assert.That(
            loginPage.CurrentUrl,
            Does.Contain("/inventory.html"),
            "[FailDemo] Cố tình FAIL để kiểm chứng cơ chế tự động chụp ảnh màn hình khi test thất bại.");
    }
}
