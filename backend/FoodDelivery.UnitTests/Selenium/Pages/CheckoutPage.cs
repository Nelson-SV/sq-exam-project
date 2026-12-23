using Microsoft.VisualStudio.TestPlatform.Utilities;
using OpenQA.Selenium;
using Xunit.Abstractions;

namespace FoodDelivery.UnitTests.Selenium.Pages;

public class CheckoutPage
{
    private readonly ITestOutputHelper output; //in case we need to output to console
    
    private string URL = "http://127.0.0.1:5173/";
    
    public readonly IWebDriver driver;
    
    //selectors
    private By MenuItemSelector = By.XPath("//button[@data-testid=\"add-item-1\"]");
    private readonly By OrderButtonSelector = By.XPath("//button[@data-testid=\"place-order\"]");
    private readonly By DistanceSelector = By.XPath("//input[@data-testid=\"distance-km\"]");
    private readonly By expressSelector = By.XPath("//input[@data-testid=\"delivery-express\"]");
    public readonly By errorSelector = By.XPath("//p[@data-testid=\"checkout-error\"]");
    private By quantitySelector = By.XPath("//input[@data-testid=\"quantity-5\"]");


    public CheckoutPage(IWebDriver driver, ITestOutputHelper output)
    {
        this.driver = driver;
        this.output = output;
    }

    public void visit()
    {
        driver.Navigate().GoToUrl(URL);
    }

    public void OrderDishes(List<menuModel> itemIds, int distance, bool express)
    {
        foreach (var menuItem in itemIds)
        {
            //press on item to add
            MenuItemSelector = By.XPath("//button[@data-testid=\"add-item-" + menuItem.Id + "\"]");
            var chicken = driver.FindElement(MenuItemSelector); 
            chicken.Click();
            
            //press on quantity to choose quantity
            quantitySelector = By.XPath("//input[@data-testid=\"quantity-" + menuItem.Id + "\"]");
            var quantityInput = driver.FindElement(quantitySelector);
            quantityInput.Clear();
            quantityInput.SendKeys(menuItem.Quantity.ToString());
        }

        var distanceInput = driver.FindElement(DistanceSelector);
        distanceInput.Clear();
        distanceInput.SendKeys(distance.ToString());

        if (express)
        {
            var expressBtn = driver.FindElement(expressSelector);
            expressBtn.Click();
        }
        
        var orderBtn = driver.FindElement(OrderButtonSelector);
        orderBtn.Click();
        
    }
    
}