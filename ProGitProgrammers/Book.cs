using System;
using System.Collections.Generic;
using System.Text;

namespace ProGitProgrammers
{
    internal class Book
    {
        public string Title { get; set; }
        public List<string> Author { get; set; }
        public DateTime PublicationDate { get; set; }
        public string ISBN { get; set; }
    }
}
