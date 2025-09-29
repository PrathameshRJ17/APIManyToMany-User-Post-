using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIManytoManysln.Domain
{
    public class UserPost
    {
        public int UserId { get; set; }
        public User Users   { get; set; }
        public int  PostId { get; set; }
        public Post Posts { get; set; }
        public bool IsAuthor { get; set; }

    }
}
