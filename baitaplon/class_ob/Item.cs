using baitaplon.daluong;
using baitaplon.excep;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace baitaplon.class_ob
{
    [Serializable]
    public class Item
    {
        private int _id;
        private string _name;
        private string _category;
        private float _price;
        private string _dateadd;
        public int Id
        {
            get => _id;
            set
            {

                if (value <= 0)
                {
                    throw new excepti("nhap lai id , yeu cau so duong");
                }
                else { _id = value; }               
            }                                   
        }
        public string Name
        {
            get => _name;
            set => _name = value;
        }
        public string Category
        {
            get => _category;

            set => _category = value;
        }
        public float Price
        {
            get => _price;
            set
            {

                if (value <= 0)
                {
                    throw new excepti("nhap lai gia , yeu cau so duong");
                }
                else { _price = value; }
            }
        }
        public string Dateadd
        {
            get => _dateadd;
            set => _dateadd = value;
        }
        //public Item(int id, string name, string category, float price, string dateadd)
        //{
        //    Id = id;
        //    Name = name;
        //    Category = category;
        //    Price = price;
        //    Dateadd = dateadd;          
        //}
        public override string ToString()
        {
            return $"{Id} : {Name} : {Category} : {Price} : {Dateadd}";
        }

        


    }
    
    class Warehouse
    {

        string path = "C:\\Users\\DELL_ME\\Desktop";
        private List<Item> _listItem = new List<Item>();
        public List<Item> ListItem
        {
            get => _listItem;
            set => _listItem = value;
        }
        private List<Item> _listItem1 = new List<Item>();
        public List<Item> ListItem1
        {
            get => _listItem1;
            set => _listItem1 = value;
        }
        

        #region them san pham
        public void additem()
        {
            int id;
            float price;
            Item it = new Item();
            Console.WriteLine("nhap thong tin san pham");
            Console.WriteLine("nhap ten id :");
            while (true)
            {
                try
                {
                    if (!int.TryParse(Console.ReadLine(), out id))
                    {
                        Console.WriteLine("nhap lai ");
                    }
                    else { break; }
                }
                catch (excepti ex)
                {
                    Console.WriteLine(ex.Message);
                }

            }
            it.Id = id;
            Console.WriteLine("nhap ten sp");
             it.Name = Console.ReadLine();
            Console.WriteLine("nhap loai");
            it.Category = Console.ReadLine();
            Console.WriteLine("nhap gia");
            while (true)
            {
                try
                {
                    if (!float.TryParse(Console.ReadLine(), out price))
                    {
                        Console.WriteLine("nhap lai ");
                    }
                    else { break; }
                }
                catch (excepti ex)
                {
                    Console.WriteLine(ex.Message);
                }

            }
            it.Price = price;
            it.Dateadd = DateTime.Now.ToString("dd:MM:yyyy");
            
            ListItem.Add(it);
            
        }
        #endregion
        #region xoa san pham
        public void deletee()
        {
            var tr = ListItem;
            int id;
            Console.WriteLine("nhap id san pham ");
            id = int.Parse(Console.ReadLine());

            Console.WriteLine("ban muon xoa" + id + "Y/N");
            if (Console.ReadLine() == "Y")
            {
                foreach (var i in tr)
                {
                    if (i.Id == id)
                    {
                        tr.Remove(i);
                        break;
                    }
                }
            }
        }
        #endregion
        #region Tim san pham
        public void findd()
        {
            var tr = ListItem;
            Console.WriteLine("tim theo ten [1], hoặc theo loai[2]");
            int num = int.Parse(Console.ReadLine());
            switch (num)
            {
                case 1:
                    Console.WriteLine("nhap ten");
                    string ten = Console.ReadLine();
                    var nm = tr.Single(n => n.Name == ten);
                    Console.WriteLine(nm);
                    break;

                case 2:
                     
                    Console.WriteLine("nhap loai sp");
                    string loai = Console.ReadLine();
                     var bn = tr.Where(n => n.Category == loai).ToList();
                    foreach(var i in bn)
                    {
                        Console.WriteLine(i);
                    }
                    break;
            }
        }
        #endregion
        #region Thong ke
        public void thoke()
      {
            var tr = ListItem;
            // so luong san pham 
            int x = tr.Count();
            Console.WriteLine("so luong san pham " + x);
            // so luong  loai
            int y = tr.DistinctBy(x => x.Category).Count();
            // so luong san pham tung loai.
            var z = tr.GroupBy(x => x.Category).Select(g => new
            {
                value = g.Key,
                Count = g.Count()

            });
            foreach(var i in z)
            {
                Console.WriteLine($"{i.value} : so san pham {i.Count}");
            }


            
        

             

        }
        #endregion
        #region Luu tru danh sach
        public void writebina()
        {
            string path1 = Path.Combine(path, "111");
            var tr = ListItem;
            using (BinaryWriter bn = new BinaryWriter(File.Open(path1, FileMode.Create)))
            {
                foreach(var i in tr)
                {
                    bn.Write(i.Id);
                    bn.Write(i.Name);
                    bn.Write(i.Category);
                    bn.Write(i.Price);
                    bn.Write(i.Dateadd);
                }
            }

        }
        public void readbn()
        {
            List<Item> tr = new List<Item>();
            string path2 = Path.Combine(path, "111");
            using (BinaryReader vn = new BinaryReader(File.Open(path2, FileMode.Open)))
            {
                

                while (vn.BaseStream.Position < vn.BaseStream.Length)
                {
                    Item gh = new Item();
                    gh.Id = (int)vn.ReadInt32();
                    gh.Name= vn.ReadString();
                    gh.Category = vn.ReadString();
                    gh.Price = (float)vn.ReadSingle();
                    gh.Dateadd = vn.ReadString();                   
                    tr.Add(gh);
                }
                foreach(var i in tr)
                {
                    Console.WriteLine(i);
                }
                ListItem = tr;
            }

        }
        public void savelist()
        {
            // file xml 
            var tr = ListItem;
            string  path3 = Path.Combine(path, "_xml.xml");
            XmlSerializer cv = new XmlSerializer(typeof(List<Item>));
            using FileStream sx = new FileStream(path3, FileMode.Create);
            cv.Serialize(sx, tr);
            Console.WriteLine("da ghi ong");
            // file binaryformer

            string path4 = Path.Combine(path, "_binary");
            BinaryFormatter bn = new BinaryFormatter();
            using FileStream bn1 = new FileStream(path4, FileMode.Create);
            bn.Serialize(bn1, tr);
        }

        public void getdata()
        {
            // file xml 
            
            string path3 = Path.Combine(path, "_xml.xml");
            XmlSerializer cv = new XmlSerializer(typeof(List<Item>));
            using FileStream sx = new FileStream(path3, FileMode.Open);
            ListItem = (List<Item>)cv.Deserialize(sx);
            foreach(var i in ListItem)
            {
                Console.WriteLine(i);
            }
        }
        #endregion
        #region Da luong 
        object gn = new object();
        int num =0;
        bool thr1 = true, thr2 = false, thr3 = false;
        public void daluong()
        {
                      
            Task.Run(threat1);
            Task.Run(thread2);
            Task.Run(threat3);
            Task.WaitAll(Task.Run(threat1), Task.Run(thread2), Task.Run(threat3));
            Console.WriteLine("..ket thuc mo phong");

        }
        public void threat1()
        {
            while(num < 6)
            {
                Monitor.Enter(gn);
                try
                {
                    while (!thr1)
                    {
                        Monitor.Wait(gn);
                    }
                    daluo dl = new daluo();
                    ListItem.Add(dl.randomitem());
                    Thread.Sleep(2000);
                    num++;
                    thr2 = true;
                   
                    Monitor.PulseAll(gn);
                }
                finally { Monitor.Exit(gn); }
                
            }
            
        }
        public void thread2()
        {
            while(num < 6) 
            {
                Monitor.Enter(gn);
                try
                {
                    while (!thr2)
                    {
                        Monitor.Wait(gn);
                    }
                    Console.WriteLine("nhap loai sp can kiem tra ");
                    string ca = Console.ReadLine();
                    var tr = ListItem;
                    var x = tr.Where(y => y.Category == ca).Count();
                    if (x < 5)
                    {
                        Console.WriteLine("loại " + ca + " sap het");
                    }
                    
                    thr1 = true;
                }
                finally
                {
                    Monitor.Exit(gn);
                }
                
            }
            
        }

        public void threat3()
        {
            while (num <6)
            {
                Thread.Sleep(10000);
                lock (gn)
                {
                    writebina();
                    Console.WriteLine("da ghi thanh cong");
                }
            }
            
        }
        #endregion




    }
}
