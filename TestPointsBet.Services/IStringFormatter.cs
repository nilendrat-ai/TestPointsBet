using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPointsBet.Services
{
    public interface IStringFormatter
    {
        /// <summary>
        /// This method will convert an input array of strings into a quoted, comma-separated string.
        /// </summary>
        /// <param name="items">Input Array</param>
        /// <param name="quote">Quote:eg:''</param>
        /// <returns>Return will look liks 'BWM','Mercedez','Toyota'</returns>
        string ToCommaSeparatedList(string[] items, string quote ="\'");
    }
}
