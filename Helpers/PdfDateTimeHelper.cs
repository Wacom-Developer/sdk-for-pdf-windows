using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PdfDemo.Helpers
{
    internal class PdfDateTimeHelper
    {
        /// <summary>
        /// Converts PDF DateTime style to C# UTC DateTime (see 3.8.3, “Dates” in PDF Reference 1.7).
        /// This WILL parse the offset and change the DateTime accordingly to make it UTC.
        /// </summary>
        /// <param name="date"> string date time as found in PDF</param>
        /// <returns> Parsed date time on success.</returns>
        internal static DateTime ParseDateTime(string date)
        {
            DateTime dateTime = DateTime.MinValue;
            try
            {
                if (date.StartsWith("D:"))
                {
                    // Format is
                    // D:YYYYMMDDHHmmSSOHH'mm'
                    //   ^2      ^10   ^16 ^20
                    int length = date.Length;
                    int year = 0, month = 0, day = 0, hour = 0, minute = 0, second = 0, hh = 0, mm = 0;
                    char o = 'Z';
                    if (length >= 10)
                    {
                        year = Int32.Parse(date.Substring(2, 4));
                        month = Int32.Parse(date.Substring(6, 2));
                        day = Int32.Parse(date.Substring(8, 2));
                        if (length >= 16)
                        {
                            hour = Int32.Parse(date.Substring(10, 2));
                            minute = Int32.Parse(date.Substring(12, 2));
                            second = Int32.Parse(date.Substring(14, 2));
                            if (length >= 23)
                            {
                                if ((o = date[16]) != 'Z')
                                {
                                    hh = Int32.Parse(date.Substring(17, 2));
                                    mm = Int32.Parse(date.Substring(20, 2));
                                }
                            }
                        }
                    }
                    month = Math.Min(Math.Max(month, 1), 12);
                    dateTime = new DateTime(year, month, day, hour, minute, second);
                    if (o != 'Z')
                    {
                        TimeSpan ts = new TimeSpan(hh, mm, 0);
                        if (o == '-')
                            dateTime = dateTime.Add(ts);
                        else
                            dateTime = dateTime.Subtract(ts);
                    }
                    // Now that we converted datetime to UTC, mark it as UTC.
                    DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
                }
                else
                {
                    // Some libraries use plain English format.
                    dateTime = DateTime.Parse(date, CultureInfo.InvariantCulture);
                }
            }
            catch (Exception ex)
            {
                // If we cannot parse datetime, just eat it, but give a hint in DEBUG build.

            }

            return dateTime;
        }

        /// <summary>
        /// Converts PDF DateTime to human readable string.
        /// Doesn't work out offset or anything clever just reformats to SPP3 style.
        /// </summary>
        /// <param name="pdfDateTime"></param>
        /// <returns></returns>
        internal static string PDFDateTimeStringToHumanReadableString(string pdfDateTime)
        {
            string dateTimeString = "";
            if (!string.IsNullOrEmpty(pdfDateTime))
            {
                // If the supplied pdfDateTime has a non-standard format so that an exception is thrown
                // when it is parsed then simply return the original string (and log the non-standard
                // format) rather than returning nothing or throwing a fatal exception.
                try
                {
                    var dateTime = ParseDateTime(pdfDateTime);
                    dateTimeString = dateTime.ToString();

                    // According to the PDF 1.7 specification (page 88), with regard to the 17th chrarcter in pdfDateTime, 
                    // "Z signifies that local time is equal to UT. If no UT information is specified, the relationship of
                    // the specified time to UT shall be considered to be GMT."
                    if (pdfDateTime.Length > 16)
                    {
                        char o = pdfDateTime[16];
                        if (o != 'Z')
                        {
                            int hh = Int32.Parse(pdfDateTime.Substring(17, 2));
                            int mm = Int32.Parse(pdfDateTime.Substring(20, 2));

                            TimeSpan ts = new TimeSpan(hh, mm, 0);
                            if (o == '-')
                            {
                                dateTime = dateTime.Subtract(ts);
                                dateTimeString = dateTime.ToString() + " (UTC-" + ts.ToString() + ")";
                            }
                            else
                            {
                                dateTime = dateTime.Add(ts);
                                dateTimeString = dateTime.ToString() + " (UTC+" + ts.ToString() + ")";
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    dateTimeString = pdfDateTime;
                }
            }
            return dateTimeString;
        }

        internal static string DateTimeToPDFString(DateTime dateTime)
        {
            string delta = dateTime.ToString("zzz").Replace(':', '\'');
            return String.Format("D:{0:yyyyMMddHHmmss}{1}'", dateTime, delta);
        }
    }
}
