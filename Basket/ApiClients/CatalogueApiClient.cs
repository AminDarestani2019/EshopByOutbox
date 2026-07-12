namespace Basket.ApiClients;

public class CatalogueApiClient(HttpClient httpClient)
{
    public async Task<ProductDto> GetProductById(int id)
    {
        var response = await httpClient.GetFromJsonAsync<ProductDto>($"/products/{id}");
        return response!;
    }
}
