using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clients.Model
{
    public class Company
    {
        public string Name { get; set; }
        public string Url { get; set; }
        public List<string> ShortNames { get; set; }

        public Company(string name, string url, List<string> shortNames)
        {
            Name = name;
            Url = url;
            ShortNames = shortNames;
        }
    }


}
