using baitaplon.class_ob;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static baitaplon.menu.menu1;

namespace baitaplon.menu
{
    class menu1
    {
        public delegate void menu13();
       public void menu()
        {
            Warehouse wh = new Warehouse();          
            Dictionary<int, (menu13,string)> menu12 = new Dictionary<int, (menu13,string)>
            {
                {1,(wh.additem , "Them san pham")},
                {2,(wh.deletee, "xoa san pham") },
                {3,(wh.findd, "Tim san pham") },
                {4,(wh.thoke, "Thong ke san pham") },
                {5,(wh.writebina, "ghi san pham dang nhi phan")},
                {6,(wh.readbn, "doc san pham tu file nhi phan") },
                {7,(wh.savelist, "luu thing tin san pham") },
                {8,(wh.getdata, "lay thong tin san pham") },
                {9,(wh.daluong, "mo phong qua trinh kiem soat san pham") },
                {10,(exit,"thoat") }
            };
            while (true)
            {
                foreach (var i in menu12)
                {
                    Console.WriteLine($"[{i.Key}] : {i.Value.Item2}");
                }
                Console.WriteLine("...choose action...");
                int a;

                while (!int.TryParse(Console.ReadLine(), out a))
                {
                    Console.WriteLine("...chon tu 1-10...");
                    Console.WriteLine("...choose action...");

                }
                if(a <= 10 && a >= 1)
                {
                    menu12[a].Item1();
                    if(a == 10) { break; }
                }
                else
                {
                    exit();
                    break;
                }
            }
           
            


        }
        public void exit()
        {
            Console.WriteLine("thoat....");
            Warehouse wh1 = new Warehouse();
            wh1.savelist();
        }
        
            
    }
    
}
        
            
        
    

