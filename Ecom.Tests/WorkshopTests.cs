using Ecom.Core.DTO;
using Ecom.Core.Entities;
using Ecom.Core.Entities.Order;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Ecom.Tests;

public class WorkshopTests : IClassFixture<WorkshopApi>
{
    private readonly WorkshopApi api;
    public WorkshopTests(WorkshopApi api) => this.api = api;

    private static async Task RegisterAndLogin(HttpClient client)
    {
        var name = "client" + Guid.NewGuid().ToString("N");
        var account = new { email = name + "@example.test", userName = name, displayName = name, password = "Atelier!123" };
        (await client.PostAsJsonAsync("/api/Account/Register", account)).EnsureSuccessStatusCode();
        (await client.PostAsJsonAsync("/api/Account/Login", account)).EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Identity_distinguishes_guest_customer_and_admin()
    {
        using var client = api.CreateClient();
        var category = new { name = "Accessoires test", description = "Atelier" };
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/Orders/get-orders-for-user")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/Categories/add-category", category)).StatusCode);
        await RegisterAndLogin(client);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/Orders/get-orders-for-user")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync("/api/Categories/add-category", category)).StatusCode);
        using var admin = api.CreateClient();
        (await admin.PostAsJsonAsync("/api/Account/Login", new { email = WorkshopApi.AdminEmail, password = api.AdminPassword })).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync("/api/Categories/add-category", category)).StatusCode);
    }

    [Fact]
    public async Task Checkout_uses_catalog_prices_and_preserves_order_ownership()
    {
        using var client = api.CreateClient();
        var catalog = await client.GetFromJsonAsync<JsonElement>("/api/Products/get-all?search=Casio");
        Assert.Equal(1, catalog.GetProperty("totalCount").GetInt32());
        var product = catalog.GetProperty("data")[0].Deserialize<ProductDTO>(new JsonSerializerOptions(JsonSerializerDefaults.Web));
        var basket = new CustomerBasket(Guid.NewGuid().ToString()) {
            basketItems = [new BasketItem { Id = product.Id, Qunatity = 2, Price = 1 }]
        };
        (await client.PostAsJsonAsync("/api/Baskets/update-basket", basket)).EnsureSuccessStatusCode();
        await RegisterAndLogin(client);
        var delivery = (await client.GetFromJsonAsync<DeliveryMethod[]>("/api/Orders/get-delivery")).First();
        var dto = new OrderDTO { basketId = basket.Id, deliveryMethodId = delivery.Id, shipAddress = new ShipAddressDTO {
            FirstName = "Camille", LastName = "Martin", Street = "1 rue du Port", City = "Paris", ZipCode = "75001", State = "Île-de-France"
        }};
        var response = await client.PostAsJsonAsync("/api/Orders/create-order", dto);
        response.EnsureSuccessStatusCode();
        var order = await response.Content.ReadFromJsonAsync<OrderToReturnDTO>();
        Assert.Equal(product.NewPrice * 2 + delivery.Price, order.Total);
        Assert.Equal("Pending", order.status);
        Assert.Equal(product.Name, order.orderItems.Single().ProductName);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/Orders/create-order", dto)).StatusCode);
        Assert.Equal(order.Id, (await client.GetFromJsonAsync<OrderToReturnDTO[]>("/api/Orders/get-orders-for-user")).Single().Id);
        using var other = api.CreateClient();
        await RegisterAndLogin(other);
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync("/api/Orders/get-order-by-id/" + order.Id)).StatusCode);
    }

    [Fact]
    public async Task Admin_can_create_edit_and_remove_a_product_with_a_photo()
    {
        using var client = api.CreateClient();
        (await client.PostAsJsonAsync("/api/Account/Login", new { email = WorkshopApi.AdminEmail, password = api.AdminPassword })).EnsureSuccessStatusCode();
        var category = (await client.GetFromJsonAsync<JsonElement[]>("/api/Categories/get-all")).First().GetProperty("id").GetInt32();
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent("Produit atelier"), "Name");
        form.Add(new StringContent("Description du produit"), "Description");
        form.Add(new StringContent("19.95"), "NewPrice");
        form.Add(new StringContent("25"), "OldPrice");
        form.Add(new StringContent(category.ToString()), "CategoryId");
        var png = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+/5FYAAAAASUVORK5CYII=");
        form.Add(new ByteArrayContent(png), "Photo", "illustration.png");
        var created = await client.PostAsync("/api/Products/Add-Product", form);
        Assert.True(created.IsSuccessStatusCode, await created.Content.ReadAsStringAsync());
        var catalog = await client.GetFromJsonAsync<JsonElement>("/api/Products/get-all?search=Produit%20atelier");
        var product = catalog.GetProperty("data")[0];
        var id = product.GetProperty("id").GetInt32();
        Assert.Equal(19.95m, product.GetProperty("newPrice").GetDecimal());
        var image = product.GetProperty("photos")[0].GetProperty("imageName").GetString();
        Assert.StartsWith("/Images/uploads/", image);
        using var changes = new MultipartFormDataContent();
        changes.Add(new StringContent(id.ToString()), "Id");
        changes.Add(new StringContent("Produit modifié"), "Name");
        changes.Add(new StringContent("Description mise à jour"), "Description");
        changes.Add(new StringContent("15,50"), "NewPrice");
        changes.Add(new StringContent(category.ToString()), "CategoryId");
        (await client.PutAsync("/api/Products/Update-Product", changes)).EnsureSuccessStatusCode();
        var updated = await client.GetFromJsonAsync<JsonElement>("/api/Products/get-by-id/" + id);
        Assert.Equal(15.50m, updated.GetProperty("newPrice").GetDecimal());
        Assert.Equal(image, updated.GetProperty("photos")[0].GetProperty("imageName").GetString());
        (await client.DeleteAsync("/api/Products/Delete-Product/" + id)).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/Products/get-by-id/" + id)).StatusCode);
    }

    [Fact]
    public async Task Only_one_review_per_customer_and_product()
    {
        using var client = api.CreateClient();
        var catalog = await client.GetFromJsonAsync<JsonElement>("/api/Products/get-all");
        var id = catalog.GetProperty("data")[0].GetProperty("id").GetInt32();
        var review = new { productId = id, stars = 4, content = "Bon produit." };
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/Ratings/add-rating", review)).StatusCode);
        await RegisterAndLogin(client);
        (await client.PostAsJsonAsync("/api/Ratings/add-rating", review)).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/Ratings/add-rating", review)).StatusCode);
        var reviews = await client.GetFromJsonAsync<ReturnRatingDTO[]>("/api/Ratings/get-rating/" + id);
        Assert.Equal(4, Assert.Single(reviews).stars);
    }
}
