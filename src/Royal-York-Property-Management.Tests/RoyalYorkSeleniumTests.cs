using System.Net.Http;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace Royal_York_Property_Management.Tests;

[TestFixture]
[NonParallelizable]
public class RoyalYorkSeleniumTests
{
    private const string DefaultBaseUrl = "http://localhost:5172";
    private static readonly string BaseUrl = Environment.GetEnvironmentVariable("ROYAL_YORK_BASE_URL") ?? DefaultBaseUrl;
    private static readonly TimeSpan WaitTimeout = TimeSpan.FromSeconds(15);
    private static readonly string ScreenshotDirectory = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "outputs", "selenium-screenshots"));

    private IWebDriver _driver = null!;
    private WebDriverWait _wait = null!;

    [OneTimeSetUp]
    public async Task EnsureApplicationIsAvailable()
    {
        Directory.CreateDirectory(ScreenshotDirectory);

        using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        try
        {
            using var response = await client.GetAsync(BaseUrl);
            Assert.That(response.IsSuccessStatusCode, Is.True, $"Application is not reachable at {BaseUrl}");
        }
        catch (Exception ex)
        {
            Assert.Fail($"Could not reach the application at {BaseUrl}. Start the app before running Selenium tests. Details: {ex.Message}");
        }
    }

    [SetUp]
    public void SetUp()
    {
        var options = new ChromeOptions();
        options.AddArgument("--window-size=1440,1200");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--disable-gpu");
        options.AcceptInsecureCertificates = true;

        _driver = new ChromeDriver(options);
        _wait = new WebDriverWait(_driver, WaitTimeout);
    }

    [TearDown]
    public void TearDown()
    {
        try
        {
            if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Passed
                && _driver is ITakesScreenshot screenshotDriver)
            {
                var safeName = TestContext.CurrentContext.Test.Name.Replace(" ", "-");
                var screenshotPath = Path.Combine(ScreenshotDirectory, $"{safeName}.png");
                screenshotDriver.GetScreenshot().SaveAsFile(screenshotPath);
            }
        }
        catch
        {
            // ignore screenshot issues
        }

        try
        {
            _driver.Quit();
        }
        catch
        {
            // ignore cleanup issues
        }
    }

    [Test]
    public void LoginLogout_AsOwner_Works()
    {
        LoginAs("Owner", "owner@royalyork.test", "Password123");
        Assert.That(_driver.Url, Does.Contain("/Owner/Dashboard"));
        Assert.That(_driver.PageSource, Does.Contain("Welcome Royal"));

        Logout();
        Assert.That(_driver.Url, Does.Contain("/Login/LogIn"));
    }

    [Test]
    public void StaffRoleLogin_AsAdmin_Works()
    {
        LoginAs("Staff", "admin@royalyork.com", "Password123");
        Assert.That(_driver.Url, Does.Contain("/Owner/Dashboard"));
        Assert.That(_driver.PageSource, Does.Contain("Royal York Admin Portal"));
    }

    [Test]
    public void PropertySearchFiltering_Works()
    {
        OpenRelative("/");

        Type(By.Name("location"), "Downtown");
        SelectByText(By.Name("typeId"), "Apartment");
        SelectByText(By.Name("choiseId"), "Sale");
        Type(By.Name("minPrice"), "200000");
        Type(By.Name("maxPrice"), "300000");
        Click(By.CssSelector("form[action*='SearchBox'] button[type='submit']"));

        WaitForText("Property Listing");
        Assert.That(_driver.PageSource, Does.Contain("Royal York Downtown Apartment"));
        Assert.That(_driver.PageSource, Does.Contain("Downtown Toronto"));
    }

    [Test]
    public void Owner_IsBlocked_FromStaffOperations()
    {
        LoginAs("Owner", "owner@royalyork.test", "Password123");
        OpenRelative("/Operations");

        Assert.That(_driver.Url, Does.Contain("/Owner/Dashboard"));
        Assert.That(_driver.PageSource, Does.Contain("Royal York Owner Portal"));
    }

    private void LoginAs(string portalType, string email, string password)
    {
        OpenRelative("/Login/LogIn");
        SelectByValue(By.Name("PortalType"), portalType);
        Type(By.Name("Email"), email);
        Type(By.Name("Password"), password);
        Click(By.CssSelector("input[type='submit']"));
    }

    private void Logout()
    {
        if (_driver.FindElements(By.LinkText("Log Out")).Any())
        {
            Click(By.LinkText("Log Out"));
            _wait.Until(d => d.Url.Contains("/Login/LogIn", StringComparison.OrdinalIgnoreCase));
        }
    }

    private void OpenRelative(string relativePath)
    {
        _driver.Navigate().GoToUrl($"{BaseUrl.TrimEnd('/')}{relativePath}");
    }

    private void Type(By by, string value)
    {
        var element = WaitUntilVisible(by);
        element.Clear();
        element.SendKeys(value);
    }

    private void Click(By by)
    {
        var element = WaitUntilClickable(by);
        element.Click();
    }

    private void SelectByText(By by, string text)
    {
        var select = new SelectElement(WaitUntilVisible(by));
        select.SelectByText(text);
    }

    private void SelectByValue(By by, string value)
    {
        var select = new SelectElement(WaitUntilVisible(by));
        select.SelectByValue(value);
    }

    private void WaitForText(string text)
    {
        _wait.Until(d => d.PageSource.Contains(text, StringComparison.OrdinalIgnoreCase));
    }

    private IWebElement WaitUntilVisible(By by)
    {
        return _wait.Until(driver =>
        {
            var element = driver.FindElement(by);
            return element.Displayed ? element : null;
        })!;
    }

    private IWebElement WaitUntilClickable(By by)
    {
        return _wait.Until(driver =>
        {
            var element = driver.FindElement(by);
            return element.Displayed && element.Enabled ? element : null;
        })!;
    }
}
