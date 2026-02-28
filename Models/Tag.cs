public class Tag
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public List<Post> Posts { get; set; } = [];
    public List<All> Alls { get; set; } = [];
}