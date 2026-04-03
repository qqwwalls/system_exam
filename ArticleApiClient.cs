using System.Net;
using System.Text;
using System.Text.Json;

namespace sys_ex;

public sealed class ArticleApiClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ArticleApiClient(string baseUrl)
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/")
        };
    }

    public async Task<List<Article>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync("articles", cancellationToken);
        response.EnsureSuccessStatusCode();

        return await DeserializeListAsync(response, cancellationToken);
    }

    public async Task<Article?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"articles/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        return await JsonSerializer.DeserializeAsync<Article>(stream, _jsonOptions, cancellationToken);
    }

    public async Task<List<Article>> SearchByAuthorAsync(string author, CancellationToken cancellationToken = default)
    {
        var encodedAuthor = Uri.EscapeDataString(author);
        using var response = await _httpClient.GetAsync($"articles?author={encodedAuthor}", cancellationToken);
        response.EnsureSuccessStatusCode();

        return await DeserializeListAsync(response, cancellationToken);
    }

    public async Task<int?> AddArticleAsync(Article article, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(article, _jsonOptions);
        using var data = new StringContent(json, Encoding.UTF8, "application/json");
        using var response = await _httpClient.PostAsync("articles", data, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var createdArticle = await JsonSerializer.DeserializeAsync<Article>(stream, _jsonOptions, cancellationToken);
        return createdArticle?.Id;
    }

    public async Task<Article?> PatchArticleAsync(int id, object patchData, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(patchData, _jsonOptions);
        using var data = new StringContent(json, Encoding.UTF8, "application/json");
        using var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"articles/{id}")
        {
            Content = data
        };
        using var response = await _httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        return await JsonSerializer.DeserializeAsync<Article>(stream, _jsonOptions, cancellationToken);
    }

    public async Task<bool> DeleteByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.DeleteAsync($"articles/{id}", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    private async Task<List<Article>> DeserializeListAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        var result = await JsonSerializer.DeserializeAsync<List<Article>>(stream, _jsonOptions, cancellationToken);
        return result ?? [];
    }
}
