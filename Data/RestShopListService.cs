using System.Net.Http.Json;
using PorcilescuIonelaDeliaLab7.Models;

namespace PorcilescuIonelaDeliaLab7.Data;

public class RestShopListService : IShopListService
{
    readonly HttpClient client;

    public RestShopListService(HttpClient client)
    {
        this.client = client;
    }

    // GET api/shoplists
    public async Task<List<ShopList>> GetShopListsAsync()
    {
        return await client.GetFromJsonAsync<List<ShopList>>("api/shoplists")
            ?? [];
    }

    // Lista noua (ID = 0) → POST; lista existenta → PUT
    public async Task SaveShopListAsync(ShopList slist)
    {
        HttpResponseMessage response = slist.ID == 0
            ? await client.PostAsJsonAsync("api/shoplists", slist)
            : await client.PutAsJsonAsync($"api/shoplists/{slist.ID}", slist);

        response.EnsureSuccessStatusCode();
    }

    // DELETE api/shoplists/{id}
    public async Task DeleteShopListAsync(ShopList slist)
    {
        HttpResponseMessage response = await
            client.DeleteAsync($"api/shoplists/{slist.ID}");

        response.EnsureSuccessStatusCode();
    }
}