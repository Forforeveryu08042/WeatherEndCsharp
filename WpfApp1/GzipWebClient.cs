using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public class GzipWebClient : WebClient
    {



        protected override WebRequest GetWebRequest(Uri address)   //设置解压GZIP包的方法
        {

            HttpWebRequest webrequest = (HttpWebRequest)base.GetWebRequest(address);

            webrequest.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;

            return webrequest;

        }

    }


}
