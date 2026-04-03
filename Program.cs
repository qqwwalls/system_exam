using sys_ex;

var client = new ArticleApiClient("http://localhost:3000");

try
{
    var allArticles = await client.GetAllAsync();
    Console.WriteLine($"Отримано всіх статей: {allArticles.Count}");

    var articleById = await client.GetByIdAsync(1);
    Console.WriteLine(articleById is null
        ? "Статтю з id=1 не знайдено"
        : $"Знайдено статтю id=1: {articleById.Title}");

    var byAuthor = await client.SearchByAuthorAsync("Alex");
    Console.WriteLine($"Знайдено статей автора Alex: {byAuthor.Count}");

    var newArticle = new Article
    {
        Title = "New article from C# client",
        Description = "Created via POST request.",
        Image = null,
        Author = "Helen",
        Date = DateTime.UtcNow
    };

    var createdId = await client.AddArticleAsync(newArticle);
    Console.WriteLine(createdId is null
        ? "Не вдалося додати статтю"
        : $"Статтю додано, новий id: {createdId}");

    if (createdId is not null)
    {
        var patched = await client.PatchArticleAsync(createdId.Value, new
        {
            title = "Patched title",
            description = "Partially updated via PATCH."
        });

        Console.WriteLine(patched is null
            ? "PATCH не виконано (статтю не знайдено)"
            : $"PATCH успішний: новий заголовок = {patched.Title}");

        var deleted = await client.DeleteByIdAsync(createdId.Value);
        Console.WriteLine(deleted
            ? $"DELETE успішний: статтю id={createdId.Value} видалено"
            : "DELETE не виконано (статтю не знайдено)");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Помилка під час запиту до API: {ex.Message}");
}
