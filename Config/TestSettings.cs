using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace SauceDemo.Exam.De04.Config;

public class TestSettings
{
    public string BaseUrl { get; set; } = "https://www.saucedemo.com/";
    public string Browser { get; set; } = "Chrome";
    public bool Headless { get; set; } = false;
    public int TimeoutSeconds { get; set; } = 10;
    public string WindowSize { get; set; } = "1920,1080";
    public string StandardUser { get; set; } = "standard_user";
    public string StandardPassword { get; set; } = "secret_sauce";
    public int DemoStepDelayMs { get; set; } = 900;
    public int DemoTypeCharDelayMs { get; set; } = 70;
    public bool IncludeFailDemo { get; set; } = true;

    public static TestSettings Load()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(TestContext.CurrentContext.TestDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var settings = new TestSettings();
        config.Bind(settings);

        // Hỗ trợ override trên CI (GitHub Actions) bằng biến môi trường HEADLESS và INCLUDE_FAIL_DEMO.
        // Giữ nguyên duy nhất 1 bản chạy chậm (DemoStepDelayMs, DemoTypeCharDelayMs),
        // KHÔNG tự tắt về 0 khi Headless=true.
        var envHeadless = Environment.GetEnvironmentVariable("HEADLESS");
        if (bool.TryParse(envHeadless, out var isHeadless))
        {
            settings.Headless = isHeadless;
        }

        var envIncludeFailDemo = Environment.GetEnvironmentVariable("INCLUDE_FAIL_DEMO");
        if (bool.TryParse(envIncludeFailDemo, out var includeFailDemo))
        {
            settings.IncludeFailDemo = includeFailDemo;
        }

        return settings;
    }
}
