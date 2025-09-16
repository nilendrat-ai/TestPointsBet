using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestPointsBet.Services;

namespace TestPointsBet.Services.Services
{
    public class StringFormatter : IStringFormatter
    {
        public string ToCommaSeparatedList(string[] items, string quote = "\'")
        {
            if(items==null || items.Length == 0)
            {
                throw new ArgumentNullException("items cannot be null");
            }

            return string.Join(",", items.Select(x=>$"{quote}{x}{quote}"));
        }
    }
}
