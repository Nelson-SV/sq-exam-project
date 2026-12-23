namespace FoodDelivery.UnitTests.Selenium;

public class FoodDeliveryTestData
{

    static readonly string express_unavailable = "Express delivery is limited to 5 km.";
    static readonly string minimum_order = "The minimum order is 50 DKK.";
    static readonly string invalid_quantity = "Choose 1–10 units per dish.";
    static readonly string no_dish_chosen = "Choose at least one dish.";
    static readonly string invalid_distance = "Delivery distance must be 1–10 km.";
    
    public static TheoryData<List<menuModel>, int, int, bool> AcceptedData =>
        new()
        {
            //TC01
            {
                new List<menuModel>
                {
                    new menuModel(4, 1),
                    new menuModel(2, 1)
                },
                5,
                165,
                true
            },
            
            //TC02
            {
                new List<menuModel>
                {
                    new menuModel(4, 1),
                    new menuModel(2, 1)
                },
                5,
                150,
                false
            },
            
            //TC03
            {
                new List<menuModel>
                {
                    new menuModel(4, 1),
                    new menuModel(2, 1)
                },
                6,
                150,
                false
            },
            
            //TC06
            {
                new List<menuModel>
                {
                    new menuModel(4, 1),
                    new menuModel(1, 1)
                },
                5,
                184,
                true
            },
            //TC07
            {
                new List<menuModel>
                {
                    new menuModel(4, 1),
                    new menuModel(1, 1)
                },
                5,
                169,
                false
            },
            
            //TC08
            {
                new List<menuModel>
                {
                    new menuModel(4, 1),
                    new menuModel(1, 1)
                },
                6,
                184,
                false
            },
            //TC09
            {
                new List<menuModel>
                {
                    new menuModel(2, 1),
                },
                1,
                70,
                false
            },
            //TC10
            {
                new List<menuModel>
                {
                    new menuModel(2, 1),
                },
                10,
                85,
                false
            },
            
            //TC16
            {
                new List<menuModel>
                {
                    new menuModel(5, 10),
                },
                10,
                170,
                false
            },
            
            //TC18
            {
                new List<menuModel>
                {
                    new menuModel(5, 3),
                },
                5,
                71,
                false
            },
            
            //TC19
            {
                new List<menuModel>
                {
                    new menuModel(4, 1),
                    new menuModel(5, 3),
                },
                5,
                151,
                false
            },
            
        };

    
    
    public static TheoryData<List<menuModel>, int, bool, string> RejectedData =>
        new()
        {
            //TC04
            {
                new List<menuModel>
                {
                    new menuModel(4, 1),
                    new menuModel(2, 1)
                },
                6,
                true,
                express_unavailable
            },
            
            //TC05
            {
                new List<menuModel>
                {
                    new menuModel(4, 1),
                    new menuModel(1, 1)
                },
                6,
                true,
                express_unavailable
            },
            
            //TC11
            {
                new List<menuModel>
                {
                    new menuModel(1, 1)
                },
                5,
                false,
                minimum_order
            },
            
            //TC12
            {
                new List<menuModel>
                {
                    new menuModel(2, 1)
                },
                0,
                false,
                invalid_distance
            },
            
            //TC14
            {
                new List<menuModel>
                {
                    new menuModel(5, -1),
                    new menuModel(4, 1),
                },
                5,
                false,
                invalid_quantity
            },
            
            //TC15
            {
                new List<menuModel>
                {
                    new menuModel(5, 0),
                    new menuModel(2, 1),
                },
                5,
                false,
                invalid_quantity
            },
            
            //TC17
            {
                new List<menuModel>
                {
                    new menuModel(5, 11)
                },
                5,
                false,
                invalid_quantity
            },
            
        };

    
    
    
}