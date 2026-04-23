using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManagingproj
{
    internal class BookInfo
    {
        public string BookName { get; set; }
        public int BookYear { get; set; }
        public string BookAuthor { get; set; }

        public override string ToString()
        {
            return $"\t`{BookName}`, From {BookYear}, By {BookAuthor}";
        }
    }
}
