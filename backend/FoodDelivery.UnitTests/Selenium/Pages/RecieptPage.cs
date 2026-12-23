using FoodDelivery.Database.Models;
using OpenQA.Selenium;
using Xunit.Abstractions;

namespace FoodDelivery.UnitTests.Selenium.Pages;

public class RecieptPage
{
    public readonly IWebDriver driver;
    
    private readonly ITestOutputHelper output; //in case we need to output to console


    //selectors
    private readonly By recieptListSelector = By.XPath("//ul[@data-testid=\"reciept-list\"]");
    private readonly By quotaSelector = By.XPath("//dd[@data-testid=\"total\"]");


    public RecieptPage(IWebDriver driver, ITestOutputHelper output)
    {
        this.driver = driver;
        this.output = output;
    }

    public List<OrderLine> GetAllItemsInOrder()
    {
        List<OrderLine> returnList = new List<OrderLine>();

        output.WriteLine("getting all items from this order");
        var form = driver.FindElement(recieptListSelector);

        var url = driver.Url;
        //we split on "=" bc the url looks like this:
        //http://127.0.0.1:5173/?order=
        var orderid = url.Split("=")[1];
        
        output.WriteLine(orderid);
        
        foreach (var child in form.FindElements(By.XPath("//li")))
        {

            string itemId = child.GetAttribute("data-testid")!.Split("-")[2];

            string firstline = child.Text.Substring(0, child.Text.IndexOf(Environment.NewLine, StringComparison.Ordinal));
            string[] split = firstline.Split("×");
            string quantity = split[0];
            string name = split[1].Trim();
            
            
            var order = new OrderLine
            {
                OrderId = new Guid(orderid),
                ItemId = int.Parse(itemId),
                Name = name,
                UnitPrice = 0,
                Quantity = int.Parse(quantity),
            };
            
            returnList.Add(order);
            
        }

        return returnList;
    }

    public int GetQuota()
    {
        var quotaText = driver.FindElement(quotaSelector);
        
        //split so we remove the "DKK"
        return int.Parse(quotaText.Text.Split(" ")[0]);
    }
    
    
}