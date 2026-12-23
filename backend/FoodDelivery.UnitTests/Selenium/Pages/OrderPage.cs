using OpenQA.Selenium;

namespace FoodDelivery.UnitTests.Selenium.Pages;

public class OrderPage
{
    private string URL = "http://127.0.0.1:5173/";
    
    public readonly IWebDriver driver;
    
    //selectors
    //
    //button[@data-testid="add-item-1"]
    private By MenuItemSelector = By.XPath("//button[@data-testid=\"add-item-1\"]");
    private readonly By OrderButtonSelector = By.XPath("//button[@data-testid=\"place-order\"]");


    public OrderPage(IWebDriver driver)
    {
        this.driver = driver;
    }

    public void visit()
    {
        driver.Navigate().GoToUrl(URL);
    }

    public void OrderDishes(List<menuModel> itemIds)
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
        
        
        var orderBtn = driver.FindElement(OrderButtonSelector);
        orderBtn.Click();
        
        
    }
    
}