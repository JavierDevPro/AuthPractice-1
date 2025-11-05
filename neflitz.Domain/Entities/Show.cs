namespace neflitz.Domain.Entities;

public class Show
{
    public int Id { get; set; }
    public string Title { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    public int ChapterQty { get; set; }
}