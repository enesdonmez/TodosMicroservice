namespace TodosMicroservice.WebAPI.Models
{
    public sealed class Todo
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!;
        public bool IsCompleted { get; set; }
    }
}
