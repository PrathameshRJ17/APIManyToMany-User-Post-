using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIManytoManysln.Domain
{
    public class Post
    {
        public int PostId { get; set; }
        public string? title { get; set; }
        public string? content { get; set; }
        public ICollection<UserPost>? UserPosts { get; set; }


    }
}
