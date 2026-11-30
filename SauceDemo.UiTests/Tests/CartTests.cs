using SauceDemo.UiTests.Configuration;
using SauceDemo.UiTests.Infrastructure;
using SauceDemo.UiTests.Pages;
using SauceDemo.UiTests.TestData;

namespace SauceDemo.UiTests.Tests
{
    public class CartTests : AuthenticatedTest
    {
        [Test]
        public async Task Cart_ShouldDisplayProductInCart()
        {
            await OpenCartWithProductAsync(Products.Backpack.Name);

            await Expect(CartPage.GetCartItemByName(Products.Backpack.Name)).ToBeVisibleAsync();
            await Expect(CartPage.GetCartItemPrice(Products.Backpack.Name))
                .ToHaveTextAsync(Products.Backpack.Price);
        }

        [Test]
        public async Task Cart_ShouldRemoveProduct()
        {
            await OpenCartWithProductAsync(Products.Backpack.Name);

            await CartPage.RemoveProductAsync(Products.Backpack.Name);

            await Expect(CartPage.GetCartItemByName(Products.Backpack.Name)).ToBeHiddenAsync();
            await Expect(CartPage.Header.CartBadge).ToBeHiddenAsync();
            await Expect(CartPage.GetCartItemByName(Products.Backpack.Name)).ToHaveCountAsync(0);
        }

        [Test]
        public async Task Checkout_WithProduct_ShouldOpenInformationForm()
        {
            await ProductsPage.AddProductToCartAsync(Products.Backpack.Name);
            await ProductsPage.Header.OpenCartAsync();
            await CartPage.StartCheckoutAsync();

            await Expect(Page.GetByTestId("firstName")).ToBeVisibleAsync();
        }

        private async Task OpenCartWithProductAsync(string productName)
        {
            await ProductsPage.AddProductToCartAsync(productName);
            await ProductsPage.Header.OpenCartAsync();

            await Expect(Page).ToHaveURLAsync(TestSettings.BaseUrl + TestSettings.CartPath);
        }
    }
}
