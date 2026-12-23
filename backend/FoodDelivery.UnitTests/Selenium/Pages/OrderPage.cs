using OpenQA.Selenium;

namespace FoodDelivery.UnitTests.Selenium.Pages;

public class OrderPage
{
    private string URL = "http://127.0.0.1:5173/";
    
    public readonly IWebDriver driver;
    
    //selectors
    //
    //button[@data-testid="add-item-1"]
    private readonly By ChickenWrapSelector = By.XPath("//button[@data-testid=\"add-item-1\"]");
    private readonly By OrderButtonSelector = By.Id("place-order");


    public OrderPage(IWebDriver driver)
    {
        this.driver = driver;
    }

    public void visit()
    {
        driver.Navigate().GoToUrl(URL);
    }

    public void AddToOrder()
    {
        var chicken = driver.FindElement(ChickenWrapSelector); 
        chicken.Click();
        
        var orderBtn = driver.FindElement(ChickenWrapSelector);
        orderBtn.Click();
        
        
    }
    
}