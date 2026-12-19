namespace SauceDemo.Exam.De04.Config;

public class ProductDetailCase
{
    public string CaseName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ExpectedPrice { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    public override string ToString() => CaseName;
}
