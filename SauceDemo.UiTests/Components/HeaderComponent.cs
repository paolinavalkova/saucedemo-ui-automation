using Microsoft.Playwright;

namespace SauceDemo.UiTests.Components
{
    public class HeaderComponent
    {
        public HeaderComponent(IPage page)
        {
            CartLink = page.Locator(".shopping_cart_link");
            CartBadge = page.Locator(".shopping_cart_badge");
        }

        public ILocator CartLink { get; }
        public ILocator CartBadge { get; }

        public Task OpenCartAsync() => CartLink.ClickAsync();
    }
}
