namespace sys_ex;

public sealed class Article
{
    public int? Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Image { get; set; }
    public string Author { get; set; } = string.Empty;
    public DateTime Date { get; set; }
}
