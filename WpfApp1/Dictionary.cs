using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    public class Dictionary //创建字典类
    {
        Dictionary<String, String> icons;
        public void getIcons()
        {
            icons = new Dictionary<String, String>();
            icons.Add("晴", "a_0.gif");
            icons.Add("多云", "a_1.gif");
            icons.Add("阴", "a_2.gif");
            icons.Add("阵雨", "a_3.gif");
            icons.Add("雷阵雨", "a_4.gif");
            icons.Add("雷阵雨并伴有冰雹", "a_5.gif");
            icons.Add("雨加雪", "a_6.gif");
            icons.Add("小雨", "a_7.gif");
            icons.Add("中雨", "a_8.gif");
            icons.Add("大雨", "a_9.gif");
            icons.Add("暴雨", "a_10.gif");
            icons.Add("大暴雨", "a_11.gif");
            icons.Add("特大暴雨", "a_12.gif");
            icons.Add("阵雪", "a_13.gif");
            icons.Add("小雪", "a_14.gif");
            icons.Add("中雪", "a_15.gif");
            icons.Add("大雪", "a_16.gif");
            icons.Add("暴雪", "a_17.gif");
            icons.Add("雾", "a_18.gif");
            icons.Add("冻雨", "a_19.gif");
            icons.Add("沙尘暴", "a_20.gif");
            icons.Add("小雨-中雨", "a_21.gif");
            icons.Add("中雨-大雨", "a_22.gif");
            icons.Add("大雨-暴雨", "a_23.gif");
            icons.Add("暴雨-大暴雨", "a_24.gif");
            icons.Add("大暴雨-特大暴雨", "a_25.gif");
            icons.Add("小雪-中雪", "a_26.gif");
            icons.Add("中雪-大雪", "a_27.gif");
            icons.Add("大雪-暴雪", "a_28.gif");
            icons.Add("浮尘", "a_29.gif");
            icons.Add("扬沙", "a_30.gif");
            icons.Add("强沙尘暴", "a_31.gif");
            icons.Add("没有数据", "a_nothing.gif");


        }


        public void getWeatherItem(Rootobject w)  //36下 获取天气信息
        {
            if (w.now != null)
            {
                KeyValuePair<String, String> obj = icons.FirstOrDefault(x => x.Key.IndexOf(w.now.text) >= 0 || w.now.text.IndexOf(x.Key) >= 0);
                if (!obj.Equals(null))
                {
                    w.now.icon = "icon\\" + obj.Value;
                }
                else
                {
                    w.now.icon = null;
                }
                w.now.text = "天气状况：" + w.now.text;
                w.now.temp = "现在温度：" + w.now.temp;


            }
            if (w.daily != null)
            {
                foreach (Daily df in w.daily)
                {
                    KeyValuePair<String, String> objdf = icons.FirstOrDefault(x => x.Key.IndexOf(df.textDay) >= 0 || df.textDay.IndexOf(x.Key) >= 0);
                    if (!objdf.Equals(null))
                    {
                        df.iconDay = "icon\\" + objdf.Value;
                    }
                    else
                    {
                        df.iconDay = null;
                    }
                    df.textDay = "天气状况：" + df.textDay;
                    df.tmp1 = "温度：" + df.tempMin + "-" + df.tempMax;



                }
            }
        }

            }

}
