using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitaplon.excep
{
    class excepti : Exception
    {
        private string _ero;
        public string Erroo
        {
            get => _ero;
            set => _ero = value;
        }
        public excepti(string message) : base(message)
        {
            Erroo = message;
        }
    }
}
