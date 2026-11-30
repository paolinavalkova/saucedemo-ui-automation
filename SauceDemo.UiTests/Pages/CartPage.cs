using SauceDemo.UiTests.Components;
using Microsoft.Playwright;

namespace SauceDemo.UiTests.Pages
{
    public class CartPage
    {
        private readonly IPage _page;
        public HeaderComponent Header { get; }

        public CartPage(IPage page)
        {
            _page = page;
            Header = new HeaderComponent(page);
        }

        public ILocator GetCartItemByName(string itemName)
        {
            var itemTitle = _page.GetByTestId("inventory-item-name")
                .And(_page.GetByText(itemName, new() { Exact = true }));

            return _page.GetByTestId("cart-list")
                .GetByTestId("inventory-item")
                .Filter(new() { Has = itemTitle });
        }

        public ILocator GetCartItemPrice(string itemName)
        {
            return GetCartItemByName(itemName).GetByTestId("inventory-item-price");
        }

        public async Task RemoveProductAsync(string itemName)
        {
            var removeButton = GetCartItemByName(itemName)
                .GetByRole(AriaRole.Button, new() { Name = "Remove" });
            await removeButton.ClickAsync();
        }

        public Task StartCheckoutAsync()
        {
            return _page.GetByTestId("checkout").ClickAsync();
        }
    }
}