using Microsoft.Playwright;
using SauceDemo.UiTests.Infrastructure;
using SauceDemo.UiTests.TestData;

namespace SauceDemo.UiTests.Tests
{
    public class ProductsTests : AuthenticatedTest
    {
        [Test]
        public async Task Products_ShouldDisplaySixInventoryItems()
        {
            await Expect(ProductsPage.InventoryItems).ToHaveCountAsync(Products.InventoryCount);
        }

        [Test]
        public async Task Products_ShouldDisplayProduct()
        {
            await Expect(ProductsPage.GetProductByName(Products.Backpack.Name)).ToBeVisibleAsync();
        }

        [Test]
        public async Task Products_ShouldDisplayProductPrice()
        {
            await Expect(ProductsPage.GetProductPrice(Products.Backpack.Name)).ToHaveTextAsync(Products.Backpack.Price);
        }

        [Test]
        public async Task Products_ShouldAddProductToCart()
        {
            await ProductsPage.AddProductToCartAsync(Products.Backpack.Name);

            await Expect(ProductsPage.Header.CartBadge).ToHaveTextAsync("1");
        }

        [Test]
        public async Task Products_ShouldRemoveProductFromCart()
        {
            await ProductsPage.AddProductToCartAsync(Products.Backpack.Name);

            await Expect(ProductsPage.Header.CartBadge).ToHaveTextAsync("1");

            await ProductsPage.RemoveProductFromCartAsync(Products.Backpack.Name);

            await Expect(ProductsPage.Header.CartBadge).ToBeHiddenAsync();

            var product = ProductsPage.GetProductByName(Products.Backpack.Name);
            var addButton = product.GetByRole(AriaRole.Button, new()
            {
                Name = "Add to cart",
                Exact = true
            });

            await Expect(addButton).ToBeVisibleAsync();
        }
    }
}
