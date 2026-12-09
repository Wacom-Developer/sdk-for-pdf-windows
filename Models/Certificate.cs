using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PdfDemo.Models
{
    internal class Certificate
    {


        public string Location { get;  set; }

        public X509Certificate2 X509Cert { get;  set; }

        public SecureString Password { get;  set; }

        public string LibraryHSM { get;  set; }
        public string SlotSerial { get;  set; }
        public string SlotLabel { get;  set; }
        public string KeyHSMId { get;  set; }
        public string KeyHSMLabel { get;  set; }
        public Certificate() { }
    }
}
