using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Newtonsoft.Json;

namespace WpfApp1
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        // 收藏城市列表（存储城市名称）
        private List<string> _favoriteCities = new List<string>();
        // 本地收藏数据存储路径
        private string _favoriteFilePath;

        // 省份城市数据
        private Dictionary<string, List<string>> _provinceCities = new Dictionary<string, List<string>>
        {
            { "北京市", new List<string> { "北京市" } },
            { "上海市", new List<string> { "上海市" } },
            { "广东省", new List<string> { "广州市", "深圳市", "东莞市", "佛山市", "中山市", "珠海市" } },
            { "湖北省", new List<string> { "武汉市", "宜昌市", "襄阳市", "荆州市", "十堰市" } },
            { "四川省", new List<string> { "成都市", "绵阳市", "宜宾市", "南充市", "泸州市" } },
            { "浙江省", new List<string> { "杭州市", "宁波市", "温州市", "嘉兴市", "绍兴市" } }
        };

        // 天气图标映射
        private Dictionary<string, string> _weatherIcons = new Dictionary<string, string>
        {
            { "晴", "a_0.gif" },
            { "多云", "a_1.gif" },
            { "阴", "a_2.gif" },
            { "小雨", "a_3.gif" },
            { "中雨", "a_4.gif" },
            { "大雨", "a_5.gif" },
            { "暴雨", "a_6.gif" },
            { "雷阵雨", "a_7.gif" },
            { "小雪", "a_8.gif" },
            { "中雪", "a_9.gif" },
            { "大雪", "a_10.gif" },
            { "雾", "a_11.gif" },
            { "霾", "a_12.gif" }
        };

        // API配置
        private readonly string _apiKey = Properties.Resources.key;
        private readonly string _geoBaseUrl = "https://geoapi.qweather.com/v2/city/";
        private readonly string _weatherBaseUrl = "https://devapi.qweather.com/v7/weather/";

        // 临时存储城市ID
        private string _currentCityId = "";

        public MainWindow()
        {
            InitializeComponent();

            // 初始化收藏文件路径
            InitFavoritePath();
            // 加载本地收藏数据
            LoadFavorites();
            // 初始化省份下拉框
            InitProvinceComboBox();
        }

        #region 收藏功能相关方法
        /// <summary>
        /// 初始化收藏文件存储路径
        /// </summary>
        private void InitFavoritePath()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string appFolder = Path.Combine(appDataPath, "WeatherApp");
            Directory.CreateDirectory(appFolder);
            _favoriteFilePath = Path.Combine(appFolder, "favorites.txt");
        }

        /// <summary>
        /// 加载本地收藏的城市数据
        /// </summary>
        private void LoadFavorites()
        {
            try
            {
                if (File.Exists(_favoriteFilePath))
                {
                    string[] cities = File.ReadAllLines(_favoriteFilePath, Encoding.UTF8);
                    _favoriteCities = cities.Where(c => !string.IsNullOrEmpty(c)).ToList();
                    lsFavorites.ItemsSource = _favoriteCities;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载收藏失败：{ex.Message}", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// 保存收藏的城市到本地文件
        /// </summary>
        private void SaveFavorites()
        {
            try
            {
                File.WriteAllLines(_favoriteFilePath, _favoriteCities, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存收藏失败：{ex.Message}", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// 收藏列表选中项变化事件
        /// </summary>
        private void lsFavorites_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lsFavorites.SelectedItem != null)
            {
                string selectedCity = lsFavorites.SelectedItem.ToString();
                // 选中对应城市并触发天气查询
                if (cbProvince.SelectedItem != null)
                {
                    // 尝试在所有省份中查找该城市
                    foreach (var province in _provinceCities)
                    {
                        if (province.Value.Contains(selectedCity))
                        {
                            cbProvince.SelectedItem = province.Key;
                            break;
                        }
                    }
                }

                lsCities.SelectedItem = selectedCity;
                if (lsCities.SelectedItem != null)
                {
                    lsCities_SelectionChanged(lsCities, null);
                }
            }
        }

        /// <summary>
        /// 收藏按钮点击事件（添加/取消收藏）
        /// </summary>
        private void btnAddFavorite_Click(object sender, RoutedEventArgs e)
        {
            if (lsCities.SelectedItem == null)
            {
                MessageBox.Show("请先选择城市！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string currentCity = lsCities.SelectedItem.ToString();
            if (!_favoriteCities.Contains(currentCity))
            {
                // 添加收藏
                _favoriteCities.Add(currentCity);
                lsFavorites.ItemsSource = null;
                lsFavorites.ItemsSource = _favoriteCities;
                SaveFavorites();
                btnAddFavorite.Content = "取消收藏";
                MessageBox.Show($"已收藏 {currentCity}", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                // 取消收藏
                _favoriteCities.Remove(currentCity);
                lsFavorites.ItemsSource = null;
                lsFavorites.ItemsSource = _favoriteCities;
                SaveFavorites();
                btnAddFavorite.Content = "收藏城市";
                MessageBox.Show($"已取消收藏 {currentCity}", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// 移除收藏按钮点击事件
        /// </summary>
        private void btnRemoveFavorite_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn?.Tag is string city)
            {
                _favoriteCities.Remove(city);
                lsFavorites.ItemsSource = null;
                lsFavorites.ItemsSource = _favoriteCities;
                SaveFavorites();

                // 更新收藏按钮文本
                if (lsCities.SelectedItem?.ToString() == city)
                {
                    btnAddFavorite.Content = "收藏城市";
                }
            }
        }
        #endregion

        #region 省份城市选择相关方法
        /// <summary>
        /// 初始化省份下拉框
        /// </summary>
        private void InitProvinceComboBox()
        {
            cbProvince.ItemsSource = _provinceCities.Keys.ToList();
        }

        /// <summary>
        /// 省份选择变化事件
        /// </summary>
        private void cbProvince_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
            if (cbProvince.SelectedItem != null)
            {
                string selectedProvince = cbProvince.SelectedItem.ToString();
                lsCities.ItemsSource = _provinceCities[selectedProvince];
                tbZone.Text = selectedProvince;

                // 清空当前选中的城市
                lsCities.SelectedItem = null;

                // 清空天气显示
                ClearWeatherDisplay();
            }
        }
        #endregion

        #region 天气数据获取与展示
        /// <summary>
        /// 清空天气显示
        /// </summary>
        private void ClearWeatherDisplay()
        {
            gridCurrentWeather.DataContext = null;
            secondWeather.DataContext = null;
            thirdWeather.DataContext = null;
            fourthWeather.DataContext = null;
            tbZone.Text = cbProvince.SelectedItem?.ToString() ?? "请选择省份和城市";
        }

        /// <summary>
        /// 城市选择变化事件（触发天气查询）
        /// </summary>
        private void lsCities_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lsCities.SelectedItem == null) return;

            string selectedCity = lsCities.SelectedItem.ToString();
            string selectedProvince = cbProvince.SelectedItem?.ToString() ?? "";
            tbZone.Text = $"{selectedProvince} - {selectedCity}";

            // 更新收藏按钮文本
            btnAddFavorite.Content = _favoriteCities.Contains(selectedCity) ? "取消收藏" : "收藏城市";

            // 显示加载状态
            ShowLoading(true);

            try
            {
                // 第一步：调用地理编码API获取城市ID
                GetCityIdByGeoAPI(selectedCity);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"查询天气失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                ShowLoading(false);
            }
        }

        /// <summary>
        /// 调用地理编码API获取城市ID
        /// </summary>
        private void GetCityIdByGeoAPI(string cityName)
        {
            try
            {
                string url = $"{_geoBaseUrl}lookup?location={cityName}&key={_apiKey}";
                GzipWebClient client = new GzipWebClient();
                client.Encoding = Encoding.UTF8;
                client.DownloadStringCompleted += (s, e) =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        if (e.Error != null)
                        {
                            ShowLoading(false);
                            MessageBox.Show($"获取城市ID失败：{e.Error.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        // 解析地理编码返回结果
                        var geoResult = JsonConvert.DeserializeObject<GeoRootObject>(e.Result);
                        if (geoResult.code == "200" && geoResult.location != null && geoResult.location.Count > 0)
                        {
                            _currentCityId = geoResult.location[0].id;
                            // 第二步：获取实时天气和3天预报
                            GetWeatherData(_currentCityId);
                        }
                        else
                        {
                            ShowLoading(false);
                            MessageBox.Show($"未找到该城市的ID：{geoResult.code}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    });
                };
                client.DownloadStringAsync(new Uri(url));
            }
            catch (Exception ex)
            {
                ShowLoading(false);
                MessageBox.Show($"获取城市ID失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 获取实时天气和预报数据
        /// </summary>
        private void GetWeatherData(string cityId)
        {
            try
            {
                // 1. 获取实时天气
                string nowUrl = $"{_weatherBaseUrl}now?location={cityId}&key={_apiKey}";
                GzipWebClient nowClient = new GzipWebClient();
                nowClient.Encoding = Encoding.UTF8;
                nowClient.DownloadStringCompleted += (s, e) =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        if (e.Error != null)
                        {
                            ShowLoading(false);
                            MessageBox.Show($"获取实时天气失败：{e.Error.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        // 解析实时天气
                        var nowWeather = JsonConvert.DeserializeObject<NowWeatherRoot>(e.Result);
                        if (nowWeather.code == "200")
                        {
                            // 绑定实时天气数据
                            BindNowWeather(nowWeather);
                        }
                        else
                        {
                            ShowLoading(false);
                            MessageBox.Show($"实时天气API返回错误：{nowWeather.code}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    });
                };
                nowClient.DownloadStringAsync(new Uri(nowUrl));

                // 2. 获取3天预报
                string forecastUrl = $"{_weatherBaseUrl}3d?location={cityId}&key={_apiKey}";
                GzipWebClient forecastClient = new GzipWebClient();
                forecastClient.Encoding = Encoding.UTF8;
                forecastClient.DownloadStringCompleted += (s, e) =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        if (e.Error != null)
                        {
                            ShowLoading(false);
                            MessageBox.Show($"获取预报天气失败：{e.Error.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }

                        // 解析预报天气
                        var forecastWeather = JsonConvert.DeserializeObject<ForecastWeatherRoot>(e.Result);
                        if (forecastWeather.code == "200")
                        {
                            // 绑定预报天气数据
                            BindForecastWeather(forecastWeather);
                            // 隐藏加载状态
                            ShowLoading(false);
                        }
                        else
                        {
                            ShowLoading(false);
                            MessageBox.Show($"预报天气API返回错误：{forecastWeather.code}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    });
                };
                forecastClient.DownloadStringAsync(new Uri(forecastUrl));
            }
            catch (Exception ex)
            {
                ShowLoading(false);
                MessageBox.Show($"获取天气数据失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 绑定实时天气数据到界面
        /// </summary>
        private void BindNowWeather(NowWeatherRoot nowWeather)
        {
            var now = nowWeather.now;
            gridCurrentWeather.DataContext = new
            {
                text = now.text,
                temp = now.temp,
                windDir = now.windDir,
                windScale = now.windScale,
                humidity = now.humidity,
                pressure = now.pressure,
                icon = GetWeatherIcon(now.text)
            };

            // 更新标题栏的天气信息
            string cityName = lsCities.SelectedItem?.ToString() ?? "";
            tbZone.Text = $"{cityName} | {now.text} {now.temp}°C";
        }

        /// <summary>
        /// 绑定预报天气数据到界面
        /// </summary>
        private void BindForecastWeather(ForecastWeatherRoot forecastWeather)
        {
            var forecasts = forecastWeather.daily;

            // 第一天
            if (forecasts.Count >= 1)
            {
                secondWeather.DataContext = new
                {
                    fxDate = forecasts[0].fxDate,
                    textDay = forecasts[0].textDay,
                    textNight = forecasts[0].textNight,
                    tempMax = forecasts[0].tempMax,
                    tempMin = forecasts[0].tempMin,
                    iconSource = GetWeatherIcon(forecasts[0].textDay)
                };
            }

            // 第二天
            if (forecasts.Count >= 2)
            {
                thirdWeather.DataContext = new
                {
                    fxDate = forecasts[1].fxDate,
                    textDay = forecasts[1].textDay,
                    textNight = forecasts[1].textNight,
                    tempMax = forecasts[1].tempMax,
                    tempMin = forecasts[1].tempMin,
                    iconSource = GetWeatherIcon(forecasts[1].textDay)
                };
            }

            // 第三天
            if (forecasts.Count >= 3)
            {
                fourthWeather.DataContext = new
                {
                    fxDate = forecasts[2].fxDate,
                    textDay = forecasts[2].textDay,
                    textNight = forecasts[2].textNight,
                    tempMax = forecasts[2].tempMax,
                    tempMin = forecasts[2].tempMin,
                    iconSource = GetWeatherIcon(forecasts[2].textDay)
                };
            }
        }

        /// <summary>
        /// 获取天气图标（返回ImageSource对象，直接供Image控件使用）
        /// </summary>
        private ImageSource GetWeatherIcon(string weatherText)
        {
            // 1. 获取图标文件名
            string iconFileName = "a_2.gif"; // 默认显示阴的图标
            if (_weatherIcons.ContainsKey(weatherText))
            {
                iconFileName = _weatherIcons[weatherText];
            }

            // 2. 构建图标文件的完整路径
            string iconFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "icon");
            string iconPath = Path.Combine(iconFolder, iconFileName);

            // 3. 检查文件是否存在
            if (!Directory.Exists(iconFolder))
            {
                // 尝试在项目根目录下查找
                iconFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\icon");
                iconPath = Path.Combine(iconFolder, iconFileName);

                if (!Directory.Exists(iconFolder))
                {
                    Console.WriteLine($"图标文件夹不存在：{iconFolder}");
                    return null;
                }
            }

            if (!File.Exists(iconPath))
            {
                Console.WriteLine($"图标文件不存在：{iconPath}");
                return null;
            }

            // 4. 加载图片为ImageSource
            try
            {
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(iconPath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad; // 立即加载，避免文件锁定
                bitmap.EndInit();
                return bitmap;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载图标失败：{ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 显示/隐藏加载状态
        /// </summary>
        private void ShowLoading(bool isLoading)
        {
            loadingOverlay.Visibility = isLoading ? Visibility.Visible : Visibility.Collapsed;
        }
        #endregion

        #region API数据模型类
        /// <summary>
        /// 地理编码API返回根对象
        /// </summary>
        public class GeoRootObject
        {
            public string code { get; set; }
            public List<GeoLocation> location { get; set; }
        }

        /// <summary>
        /// 地理编码位置信息
        /// </summary>
        public class GeoLocation
        {
            public string id { get; set; }
            public string name { get; set; }
        }

        /// <summary>
        /// 实时天气根对象
        /// </summary>
        public class NowWeatherRoot
        {
            public string code { get; set; }
            public Now now { get; set; }
        }

        /// <summary>
        /// 实时天气信息
        /// </summary>
        public class Now
        {
            public string text { get; set; }
            public string temp { get; set; }
            public string windDir { get; set; }
            public string windScale { get; set; }
            public string humidity { get; set; }
            public string pressure { get; set; }
        }

        /// <summary>
        /// 预报天气根对象
        /// </summary>
        public class ForecastWeatherRoot
        {
            public string code { get; set; }
            public List<Daily> daily { get; set; }
        }

        /// <summary>
        /// 每日预报信息
        /// </summary>
        public class Daily
        {
            public string fxDate { get; set; }
            public string textDay { get; set; }
            public string textNight { get; set; }
            public string tempMax { get; set; }
            public string tempMin { get; set; }
            public string iconDay { get; set; }
        }
        #endregion

        /// <summary>
        /// 窗口加载事件
        /// </summary>
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // 可以选择在这里进行一些初始化操作
        }
    }
}

/// <summary>
/// 支持GZip解压的WebClient
/// </summary>
public class GzipWebClient : WebClient
{
    protected override WebRequest GetWebRequest(Uri address)
    {
        HttpWebRequest request = base.GetWebRequest(address) as HttpWebRequest;
        if (request != null)
        {
            request.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
        }
        return request;
    }
}