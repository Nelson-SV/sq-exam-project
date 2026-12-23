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

    //baseline test to test functionality
    [Fact]
    public void OrderItemSuccessfully()
    {
        CheckoutPage checkoutPage = new CheckoutPage(driver, output);
        RecieptPage recieptPage = new RecieptPage(driver, output);

        int expectedQuota = 183;
        
        checkoutPage.visit();
        
        wait.Until(d => d.FindElement(By.XPath("//button[@data-testid=\"add-item-1\"]")) != null); //wait until there are enough rows (or throw error)

        menuModel item1 = new menuModel(1, 2);

        menuModel item2 = new menuModel(2, 1);

        output.WriteLine(driver.Url);
        
        checkoutPage.OrderDishes([item1, item2], 6, false);
        
        Thread.Sleep(1000); //we need to give the app some time to load        
        
        output.WriteLine(driver.Url);

        var allItems = recieptPage.GetAllItemsInOrder();

        foreach (var item in allItems)
        {
            output.WriteLine("name: " + item.Name);
            output.WriteLine("quantity: " + item.Quantity);
            output.WriteLine("item ID: " + item.ItemId);
            output.WriteLine("order ID: " + item.OrderId);
        }

        var quota = recieptPage.GetQuota();
        output.WriteLine(quota.ToString());
        
        
        Assert.NotEmpty(allItems);
        Assert.Equal(item1.Id, allItems[0].ItemId);
        Assert.Equal(item1.Quantity, allItems[0].Quantity);
        
        Assert.Equal(item2.Id, allItems[1].ItemId);
        Assert.Equal(item2.Quantity, allItems[1].Quantity);
        Assert.Equal(expectedQuota, quota);
        
    }
    
    
    //baseline test to test functionality
    [Theory] 
    [MemberData(nameof(FoodDeliveryTestData.AcceptedData), MemberType = typeof(FoodDeliveryTestData))]
    public void OrderItemAccepted(List<menuModel> order, int distance, int expectedQuota, bool express)
    {
        CheckoutPage checkoutPage = new CheckoutPage(driver, output);
        RecieptPage recieptPage = new RecieptPage(driver, output);
        
        checkoutPage.visit();
        
        wait.Until(d => d.FindElement(By.XPath("//button[@data-testid=\"add-item-1\"]")) != null); //wait until there are enough rows (or throw error)

        output.WriteLine(driver.Url);
        
        checkoutPage.OrderDishes(order, distance, express);
        
        Thread.Sleep(1000); //we need to give the app some time to load        
        
        output.WriteLine(driver.Url);

        var allItems = recieptPage.GetAllItemsInOrder();

        foreach (var item in allItems)
        {
            output.WriteLine("name: " + item.Name);
            output.WriteLine("quantity: " + item.Quantity);
            output.WriteLine("item ID: " + item.ItemId);
            output.WriteLine("order ID: " + item.OrderId);
        }

        var quota = recieptPage.GetQuota();
        output.WriteLine(quota.ToString());
        
        
        Assert.NotEmpty(allItems);
        Assert.Equal(expectedQuota, quota);

        //this code assumes the lists will have the same order
        //since we use the input list (in order) to create the order,
        //we can assume this is always the case
        for (int i = 0; i > order.Count; i++)
        {
            Assert.Equal(order[i].Id, allItems[i].ItemId);
            Assert.Equal(order[i].Quantity, allItems[i].Quantity);
        }
    }
    
    
    [Theory] 
    [MemberData(nameof(FoodDeliveryTestData.RejectedData), MemberType = typeof(FoodDeliveryTestData))]
    public void OrderItemRejected(List<menuModel> order, int distance, bool express, string expectedError)
    {
        CheckoutPage checkoutPage = new CheckoutPage(driver, output);
        RecieptPage recieptPage = new RecieptPage(driver, output);
        
        checkoutPage.visit();
        
        wait.Until(d => d.FindElement(By.XPath("//button[@data-testid=\"add-item-1\"]")) != null); //wait until there are enough rows (or throw error)

        output.WriteLine(driver.Url);
        
        checkoutPage.OrderDishes(order, distance, express);
        
        Thread.Sleep(1000); //we need to give the app some time to load        
        
        output.WriteLine(driver.Url);

        var errorText = driver.FindElement(checkoutPage.errorSelector);
        
        Assert.Equal(expectedError, errorText.Text);
        
    }
    
    
    
}