using OpenQA.Selenium;

namespace FoodDelivery.UnitTests.Selenium.Pages;

public class CheckoutPage
{
    private string URL = "http://127.0.0.1:5173/";
    
    public readonly IWebDriver driver;
    
    //selectors
    private By MenuItemSelector = By.XPath("//button[@data-testid=\"add-item-1\"]");
    private readonly By OrderButtonSelector = By.XPath("//button[@data-testid=\"place-order\"]");
    private readonly By DistanceSelector = By.XPath("//input[@data-testid=\"distance-km\"]");
    private readonly By expressSelector = By.XPath("//input[@data-testid=\"delivery-express\"]");
    public readonly By errorSelector = By.XPath("//p[@data-testid=\"checkout-error\"]");


    public CheckoutPage(IWebDriver driver)
    {
        this.driver = driver;
    }

    public void visit()
    {
        driver.Navigate().GoToUrl(URL);
    }

    public void OrderDishes(List<menuModel> itemIds, int distance, bool express)
    {
        foreach (var menuItem in itemIds)
        {
            MenuItemSelector = By.XPath("//button[@data-testid=\"add-item-" + menuItem.Id + "\"]");
            
            var chicken = driver.FindElement(MenuItemSelector); 
            
            for (int i = 0; i < menuItem.Quantity; i++)
            {
                chicken.Click();
            }
            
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