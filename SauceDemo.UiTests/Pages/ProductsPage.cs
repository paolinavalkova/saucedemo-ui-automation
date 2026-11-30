using SauceDemo.UiTests.Components;
using Microsoft.Playwright;

namespace SauceDemo.UiTests.Pages
{
    public class ProductsPage
    {

        private readonly IPage _page;
        private readonly ILocator InventoryList;
        public readonly ILocator InventoryItems;
        public readonly ILocator Title;
        public HeaderComponent Header { get; }

        public ProductsPage(IPage page)
        {
            _page = page;
            InventoryList = _page.GetByTestId("inventory-list");
            InventoryItems = InventoryList.GetByTestId("inventory-item");
            Title = _page.GetByText("Products", new() { Exact = true });
            Header = new HeaderComponent(page);
        }

        public async Task WaitUntilLoadedAsync()
        {
            await InventoryList.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible
            });
        }

        public ILocator GetProductByName(string productName)
        {
            var productTitle = _page.GetByTestId("inventory-item-name")
                .And(_page.GetByText(productName, new() { Exact = true }));

            return InventoryItems.Filter(new() { Has = productTitle });
        }

        public ILocator GetProductPrice(string productName)
        {
            return GetProductByName(productName).GetByTestId("inventory-item-price");
        }

        public async Task AddProductToCartAsync(string productName)
        {
            var addButton = GetProductByName(productName)
                .GetByRole(AriaRole.Button, new() { Name = "Add to cart" });

            await addButton.ClickAsync();
        }

        public async Task RemoveProductFromCartAsync(string productName)
        {
            var removeButton = GetProductByName(productName)
                .GetByRole(AriaRole.Button, new() { Name = "Remove" });

            await removeButton.ClickAsync();
        }
    }
}
