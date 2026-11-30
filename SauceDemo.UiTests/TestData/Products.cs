namespace SauceDemo.UiTests.TestData
{
    public record Product(string Name, string Price);
    public static class Products
    {
        public const int InventoryCount = 6;
        public static readonly Product Backpack = new("Sauce Labs Backpack", "$29.99");
    }
}