using FoodDelivery.UnitTests.Selenium.Pages;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit.Abstractions;

namespace FoodDelivery.UnitTests.Selenium;

public class SeleniumTests : IDisposable
{
    
    private readonly ITestOutputHelper output; //in case we need to output to console

    public readonly IWebDriver driver;
    
    private WebDriverWait wait;
    
    public SeleniumTests(ITestOutputHelper output)
    {
        this.output = output; 
        
        ChromeOptions options = new ChromeOptions();
        options.AddArgument("headless"); //so window isnt displayed

        driver = new ChromeDriver(Environment.CurrentDirectory, options);
        
        wait = new WebDriverWait(driver, TimeSpan.FromSeconds(3));
    }
    
    //called after tests are done running
    public void Dispose()
    {
        driver.Quit();
    }

    [Fact]
    public void OrderItemSuccessfully()
    {
        OrderPage orderPage = new OrderPage(driver);
        
        orderPage.visit();
        
        wait.Until(d => d.FindElement(By.XPath("//button[@data-testid=\"add-item-1\"]")) != null); //wait until there are enough rows (or throw error)

        menuModel item1 = new menuModel
        {
            Id = 1,
            Quantity = 2
        };
        
        menuModel item2 = new menuModel
        {
            Id = 2,
            Quantity = 1
        };

        output.WriteLine(driver.Url);
        
        orderPage.OrderDishes([item1, item2]);
        
        Thread.Sleep(1000);        
        
        output.WriteLine(driver.Url);
        
        
    }
    
}