    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gcdString
{
    internal class GdcStringSolution
    {
        public string GcdOfStrings(string str1, string str2)
        {
            if (str1+str2 != str2+str1 ) {
                return "";
            }
            string tempgcd = "";

            for (int i = str2.Length; i > 0; i--)
            {
                tempgcd = str2.Substring(0, i);

                int tempLenth = str1.Length / tempgcd.Length;

                string testDualy = string.Concat(Enumerable.Repeat(tempgcd, tempLenth));

                if (testDualy == str1  && (str2.Length % tempgcd.Length ==0))
                {
                    return tempgcd;
                }
            }

            return "";
        }
    }
}
