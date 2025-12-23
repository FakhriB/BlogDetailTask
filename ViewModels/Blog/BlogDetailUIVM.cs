
namespace Fiorello.ViewModels.Blog
{
    public class BlogDetailUIVM
    {
        public string Image { get; set; }
        public bool IsMain { get; set; }

        public static implicit operator BlogDetailUIVM(BlogDetailVM v)
        {
            throw new NotImplementedException();
        }
    }
}
