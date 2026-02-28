public class Post
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    public List<Tag> Tags { get; set; } = [];
    public List<All> Alls { get; set; } = [];

}