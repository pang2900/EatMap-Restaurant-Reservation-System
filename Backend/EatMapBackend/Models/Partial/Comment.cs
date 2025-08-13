namespace EatMapBackend.Models
{
    public partial class Comment
    {
        public virtual Member? Member { get; set; }
    }
}