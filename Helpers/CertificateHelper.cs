using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Windows.Security.Cryptography.Certificates;

namespace PdfDemo.Helpers
{
    internal class CertificateHelper
    {
        public const string c_windowsPersonalStr = "Windows Personal"; // String used in UI for Windows Personal store.
        public const string c_windowsMachineStr = "Windows Machine"; // String used in UI for Windows Machine store.
        public const string c_cardReaderHSMStr = "Smart Card Reader (HSM)"; // String used in UI for Windows Personal store.


        /// <summary>
        /// Loads an existing certificate from the Windows Personal 'MY' user store.
        /// ?? Throw exceptions for 'incorrect password' and 'certificate expired' ??
        /// </summary>
        /// <param name="certSubject">Subject of certificate it from store, null otherwise.</param>
        /// <returns>A valid certificate, or null for failure/cancellation.</returns>
        internal static PdfDemo.Models.Certificate LoadFromCurrentUserStore(string keySerial)
        {
            PdfDemo.Models.Certificate certificate = null;
            try
            {
                // Open Windows Personal Certificate Store.
                X509Store store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
                //store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);
                store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);

                var collection = store.Certificates.Find(X509FindType.FindBySerialNumber, keySerial, false /*true*/);
                if (collection.Count > 0)
                {
                    var cert = collection[0];
                    certificate = new PdfDemo.Models.Certificate
                    {
                        Location = c_windowsPersonalStr,
                        X509Cert = cert
                    };
                }
            }
            catch (Exception ex)
            {
                // Unknown error occurred whilst loading certificate.
            }
            return certificate;
        }

        /// <summary>
        /// Loads an existing certificate from the Windows Personal 'MY' local machine store .
        /// ?? Throw exceptions for 'incorrect password' and 'certificate expired' ??
        /// </summary>
        /// <param name="certSubject">Subject of certificate it from store, null otherwise.</param>
        /// <returns>A valid certificate, or null for failure/cancellation.</returns>
        internal static PdfDemo.Models.Certificate LoadFromLacalMachineStore(string keySerial)
        {
            PdfDemo.Models.Certificate certificate = null;
            try
            {
                // Open Windows Personal Certificate Store.
                X509Store store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
                //store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);
                store.Open(OpenFlags.ReadOnly | OpenFlags.OpenExistingOnly);

                var collection = store.Certificates.Find(X509FindType.FindBySerialNumber, keySerial, false /*true*/);
                if (collection.Count > 0)
                {
                    var cert = collection[0];
                    certificate = new PdfDemo.Models.Certificate
                    {
                        Location = c_windowsPersonalStr,
                        X509Cert = cert
                    };
                }
            }
            catch (Exception ex)
            {
                // Unknown error occurred whilst loading certificate.
            }
            return certificate;
        }


    }
}
