using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xaml.Schema;

namespace WpfApp1
{
    public class Daily
    {
        public string fxDate { get; set; }
        public string sunrise { get; set; }
        public string sunset { get; set; }
        public string moonrise { get; set; }
        public string moonset { get; set; }
        public string moonPhase { get; set; }
        public string moonPhaseIcon { get; set; }
        public string tempMax { get; set; }
        public string tempMin { get; set; }
        public string iconDay { get; set; }
        public string textDay { get; set; }
        public string iconNight { get; set; }
        public string textNight { get; set; }
        public string wind360Day { get; set; }
        public string windDirDay { get; set; }
        public string windScaleDay { get; set; }
        public string windSpeedDay { get; set; }
        public string wind360Night { get; set; }
        public string windDirNight { get; set; }
        public string windScaleNight { get; set; }
        public string windSpeedNight { get; set; }
        public string humidity { get; set; }
        public string precip { get; set; }
        public string pressure { get; set; }
        public string vis { get; set; }
        public string cloud { get; set; }
        public string uvIndex { get; set; }
        public string tmp1 { get; set; }

        public override string ToString()
        {
            return "\r\n 日期：" + fxDate + "\n" + "白天：" + textDay + "\n" + "晚上："
           + textNight + "\n" + "最高气温：" + tempMax + "\n" + "最低气温：" + tempMin + "\n";
        }

    }





    public class Rootobject
    {
        public string code { get; set; }
        public string updateTime { get; set; }
        public string fxLink { get; set; }
        public Now now { get; set; }

        public Location[]location { get; set; }
        public Refer refer { get; set; }

        public Daily[] daily { get; set; }  //

        public override string ToString()    //
        {
            string str = "";
            foreach (Daily df in daily)
            {
                str += df.ToString();
            }
            return str;
        }
        public string locationid() //获取城市编号
        {
            return location[0].ToString();
        }

    }

    public class Location //地址类
    {
        public string name { get; set; }
        public string id { get; set; }
        public string lat { get; set; }
        public string lon { get; set; }
        public string adm2 { get; set; }
        public string adm1 { get; set; }
        public string country { get; set; }
        public string tz { get; set; }
        public string utcOffset { get; set; }
        public string isDst { get; set; }
        public string type { get; set; }
        public string rank { get; set; }
        public string fxLink { get; set; }
        public override string ToString()
        {
            return id;
        }
    }




    public class Now
    {
        public string obsTime { get; set; }
        public string temp { get; set; }
        public string feelsLike { get; set; }
        public string icon { get; set; }
        public string text { get; set; }
        public string wind360 { get; set; }
        public string windDir { get; set; }
        public string windScale { get; set; }
        public string windSpeed { get; set; }
        public string humidity { get; set; }
        public string precip { get; set; }
        public string pressure { get; set; }
        public string vis { get; set; }
        public string cloud { get; set; }
        public string dew { get; set; }

        public override String ToString()
        {
            return "当前时间：" + obsTime.ToString() + "温度:" + temp.ToString() + "," + "体感温度：" + feelsLike.ToString() + "," + "天气：" + text.ToString();
        }


    }










    public class Refer
    {
        public string[] sources { get; set; }
        public string[] license { get; set; }
    }


}
