using baitaplon.class_ob;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitaplon.daluong
{
    class daluo
    {
        public Item randomitem()
        {
            Item gh = new Item();
            Random rg = new Random();
            gh.Id = rg.Next(1, 100);
            gh.Name = rstr(rg.Next(1, 30));
            gh.Category = rstr1();
            gh.Price= rg.Next(10000, 20000);
            gh.Dateadd = DateTime.Now.ToString("dd-MM");
           
            return gh;
        }
        public string rstr(int lenght)
        {
            string chaar = "ABCDEFGHIKSGFH12345986939993432";
            Random rd = new Random();
            char[] res = new char[lenght];
            for(int i = 0; i < lenght; i++)
            {
                res[i] = chaar[rd.Next(chaar.Length)];
            }
            string gh = new string(res);
            return gh;
                 
        }
        public string rstr1()
        {
            string chaar = "ABCDEFGHIK";
            Random rd = new Random();
            char b = chaar[rd.Next(chaar.Length)];
            string res = Convert.ToString(b);            
            return res;

        }
    }
}
