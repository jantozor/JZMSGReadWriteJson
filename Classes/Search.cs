using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JZMSGReadWriteJson.Classes
{
    public static class Search
    {
        public static void checkadd(List<int> lsearch, List<int> lsum, int search, int sum)
        {
            int ind = lsearch.IndexOf(search);
            if (ind == -1)
            {
                ind = lsearch.Count;
                lsearch.Add(search);
                lsum.Add(sum);
            }
            else
            {
                lsum[ind] += sum;
            }
        }
    }
}
