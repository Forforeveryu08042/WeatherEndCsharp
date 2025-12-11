using System;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Linq;
using System.Threading.Tasks;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private Province py = new Province();
        private Dictionary dy = new Dictionary();
        private string cid = "";
        private string key = Properties.Resources.key;

        // 【修复点1：修改C#字段名，避免与XAML控件名重复】
        private FrameworkElement _firstWeather;
        private FrameworkElement _secondWeather;
        private FrameworkElement _thirdWeather;
        private FrameworkElement _fourthWeather;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            InitializeControlReferences();
        }

        private void InitializeControlReferences()
        {
            try
            {
                // 【修复点2：匹配修改后的字段名】
                _firstWeather = this.FindName("firstWeather") as FrameworkElement;
                _secondWeather = this.FindName("secondWeather") as FrameworkElement;
                _thirdWeather = this.FindName("thirdWeather") as FrameworkElement;
                _fourthWeather = this.FindName("fourthWeather") as FrameworkElement;

                Console.WriteLine($"控件初始化: firstWeather={_firstWeather != null}, secondWeather={_secondWeather != null}, thirdWeather={_thirdWeather != null}, fourthWeather={_fourthWeather != null}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"初始化控件引用时出错: {ex.Message}");
            }
        }

        private T DeserializeJson<T>(string jsonString)
        {
            try
            {
                DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(T));
                byte[] buffer = Encoding.UTF8.GetBytes(jsonString);
                using (MemoryStream stream = new MemoryStream(buffer))
                {
                    return (T)serializer.ReadObject(stream);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"JSON反序列化错误: {ex.Message}");
                throw;
            }
        }

        private void ClientGzip(string baseUrl, string endpoint, string city, string apiKey)
        {
            try
            {
                Console.WriteLine($"请求URL: {baseUrl}{endpoint}?location={city}&key={apiKey}");

                ShowLoading(true, $"正在获取{city}的天气数据...");

                GzipWebClient client = new GzipWebClient();
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                client.Encoding = Encoding.GetEncoding("GB2312");
                client.DownloadDataCompleted += Client_DownloadDataCompleted;

                string url = $"{baseUrl}{endpoint}?location={city}&key={apiKey}";
                Uri uri = new Uri(url, UriKind.Absolute);
                client.DownloadDataAsync(uri, city);
            }
            catch (Exception ex)
            {
                ShowLoading(false);
                MessageBox.Show($"请求错误: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Client_DownloadDataCompleted(object sender, System.Net.DownloadDataCompletedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                try
                {
                    if (e.Error != null)
                    {
                        ShowLoading(false);
                        tbZone.Text = $"请求错误: {e.Error.Message}";
                        EnableControls(true);
                        return;
                    }

                    if (e.Cancelled)
                    {
                        ShowLoading(false);
                        tbZone.Text = "请求已取消";
                        EnableControls(true);
                        return;
                    }

                    string jsonString = Encoding.UTF8.GetString(e.Result);
                    Console.WriteLine($"收到响应长度: {jsonString.Length}");

                    if (jsonString.Contains("location") && !jsonString.Contains("now") && !jsonString.Contains("daily"))
                    {
                        HandleLocationResponse(jsonString);
                    }
                    else if (jsonString.Contains("now"))
                    {
                        HandleNowWeatherResponse(jsonString);
                    }
                    else if (jsonString.Contains("daily"))
                    {
                        HandleForecastResponse(jsonString);
                    }
                }
                catch (Exception ex)
                {
                    ShowLoading(false);
                    tbZone.Text = $"数据处理错误: {ex.Message}";
                    EnableControls(true);
                    Console.WriteLine($"数据处理异常: {ex.Message}\n{ex.StackTrace}");
                }
            });
        }

        private void HandleLocationResponse(string jsonString)
        {
            try
            {
                Rootobject locationData = DeserializeJson<Rootobject>(jsonString);

                if (locationData.location != null && locationData.location.Length > 0)
                {
                    var loc = locationData.location[0];
                    cid = loc.id;

                    if (!string.IsNullOrEmpty(cid))
                    {
                        tbZone.Text = $"正在获取 {loc.name} 的详细天气...";
                        ClientGzip("https://devapi.qweather.com/v7/weather/", "now", cid, key);
                        ClientGzip("https://devapi.qweather.com/v7/weather/", "3d", cid, key);
                    }
                    else
                    {
                        tbZone.Text = $"无法获取 {loc.name} 的ID";
                        EnableControls(true);
                        ShowLoading(false);
                    }
                }
                else
                {
                    tbZone.Text = "未找到位置信息";
                    EnableControls(true);
                    ShowLoading(false);
                }
            }
            catch (Exception ex)
            {
                tbZone.Text = $"位置数据解析错误: {ex.Message}";
                EnableControls(true);
                ShowLoading(false);
            }
        }

        private void HandleNowWeatherResponse(string jsonString)
        {
            try
            {
                Rootobject weatherData = DeserializeJson<Rootobject>(jsonString);
                dy.getWeatherItem(weatherData);

                Console.WriteLine($"当前天气: {weatherData.now?.text}, 温度: {weatherData.now?.temp}");

                if (weatherData.now != null)
                {
                    // 【修复点3：使用修改后的字段名】
                    if (_firstWeather != null)
                    {
                        _firstWeather.DataContext = weatherData.now;
                        Console.WriteLine("已设置firstWeather的DataContext");
                    }
                    else
                    {
                        Console.WriteLine("firstWeather控件未找到");
                    }

                    if (weatherData.location != null && weatherData.location.Length > 0)
                    {
                        var loc = weatherData.location[0];
                        tbZone.Text = $"{loc.name} | {weatherData.now.text} {weatherData.now.temp}°C";
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"当前天气处理错误: {ex.Message}");
            }
        }

        private void HandleForecastResponse(string jsonString)
        {
            try
            {
                Rootobject forecastData = DeserializeJson<Rootobject>(jsonString);
                dy.getWeatherItem(forecastData);

                Console.WriteLine($"天气预报天数: {forecastData.daily?.Length ?? 0}");

                if (forecastData.daily != null && forecastData.daily.Length >= 3)
                {
                    // 【修复点4：使用修改后的字段名】
                    if (_secondWeather != null)
                    {
                        _secondWeather.DataContext = forecastData.daily[0];
                        Console.WriteLine($"第一天: {forecastData.daily[0].textDay}, 温度: {forecastData.daily[0].tempMax}/{forecastData.daily[0].tempMin}");
                    }

                    if (_thirdWeather != null)
                    {
                        _thirdWeather.DataContext = forecastData.daily[1];
                        Console.WriteLine($"第二天: {forecastData.daily[1].textDay}, 温度: {forecastData.daily[1].tempMax}/{forecastData.daily[1].tempMin}");
                    }

                    if (_fourthWeather != null)
                    {
                        _fourthWeather.DataContext = forecastData.daily[2];
                        Console.WriteLine($"第三天: {forecastData.daily[2].textDay}, 温度: {forecastData.daily[2].tempMax}/{forecastData.daily[2].tempMin}");
                    }

                    ShowLoading(false);
                    EnableControls(true);
                    Console.WriteLine("天气预报数据已设置完成");
                }
                else
                {
                    ShowLoading(false);
                    EnableControls(true);
                    tbZone.Text = "天气预报数据不完整";
                }
            }
            catch (Exception ex)
            {
                ShowLoading(false);
                EnableControls(true);
                Console.WriteLine($"天气预报处理错误: {ex.Message}");
            }
        }

        private void ShowLoading(bool show, string message = "正在加载...")
        {
            Dispatcher.Invoke(() =>
            {
                loadingOverlay.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
                if (show && loadingText != null)
                {
                    loadingText.Text = message;
                }

                if (!show)
                {
                    loadingText.Text = "正在加载天气数据...";
                }
            });
        }

        private void EnableControls(bool enable)
        {
            Dispatcher.Invoke(() =>
            {
                cbProvince.IsEnabled = enable;
                lsCities.IsEnabled = enable;
            });
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                py.getZones();
                dy.getIcons();

                if (py.zones?.provinces != null)
                {
                    cbProvince.ItemsSource = py.zones.provinces
                        .Where(p => p != null && !string.IsNullOrEmpty(p.province))
                        .Select(p => p.province)
                        .ToList();

                    Console.WriteLine($"已加载 {py.zones.provinces.Count} 个省份");
                }
                else
                {
                    tbZone.Text = "无法加载省份数据";
                }
            }
            catch (Exception ex)
            {
                tbZone.Text = $"初始化错误: {ex.Message}";
                Console.WriteLine($"初始化异常: {ex.Message}");
            }
        }

        private void cbProvince_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
            if (cbProvince.SelectedIndex >= 0 && py.zones?.provinces != null)
            {
                try
                {
                    int index = cbProvince.SelectedIndex;
                    if (index < py.zones.provinces.Count)
                    {
                        var selectedProvince = py.zones.provinces[index];
                        if (selectedProvince?.cities != null)
                        {
                            lsCities.ItemsSource = selectedProvince.cities
                                .Where(c => !string.IsNullOrEmpty(c))
                                .ToList();

                            tbZone.Text = $"已选择: {selectedProvince.province}";
                            Console.WriteLine($"已加载 {selectedProvince.cities.Count} 个城市");
                        }
                        else
                        {
                            lsCities.ItemsSource = null;
                            tbZone.Text = $"{selectedProvince?.province} 没有城市数据";
                        }
                    }
                }
                catch (Exception ex)
                {
                    tbZone.Text = $"加载城市数据时出错: {ex.Message}";
                    Console.WriteLine($"加载城市异常: {ex.Message}");
                }
            }
            else
            {
                lsCities.ItemsSource = null;
            }
        }

        private void lsCities_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lsCities.SelectedIndex >= 0 && lsCities.SelectedItem != null)
            {
                try
                {
                    string selectedCity = lsCities.SelectedItem.ToString();
                    if (!string.IsNullOrEmpty(selectedCity))
                    {
                        Console.WriteLine($"选择了城市: {selectedCity}");
                        ClearWeatherData();
                        tbZone.Text = $"正在获取 {selectedCity} 的位置信息...";
                        EnableControls(false);
                        ClientGzip("https://geoapi.qweather.com/v2/city/", "lookup", selectedCity, key);
                    }
                }
                catch (Exception ex)
                {
                    tbZone.Text = $"选择城市时出错: {ex.Message}";
                    EnableControls(true);
                    Console.WriteLine($"选择城市异常: {ex.Message}");
                }
            }
        }

        private void ClearWeatherData()
        {
            try
            {
                // 【修复点5：使用修改后的字段名】
                if (_firstWeather != null) _firstWeather.DataContext = null;
                if (_secondWeather != null) _secondWeather.DataContext = null;
                if (_thirdWeather != null) _thirdWeather.DataContext = null;
                if (_fourthWeather != null) _fourthWeather.DataContext = null;

                Console.WriteLine("已清空天气数据");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"清空数据时出错: {ex.Message}");
            }
        }

        private void TestWeatherDisplay()
        {
            try
            {
                var testNow = new Now
                {
                    text = "晴",
                    temp = "25",
                    icon = "100",
                    windDir = "东北风",
                    windScale = "3",
                    humidity = "65",
                    pressure = "1013"
                };

                var testDaily1 = new Daily
                {
                    fxDate = DateTime.Now.AddDays(1).ToString("MM/dd"),
                    textDay = "多云",
                    textNight = "晴",
                    tempMax = "28",
                    tempMin = "20",
                    iconDay = "101"
                };

                var testDaily2 = new Daily
                {
                    fxDate = DateTime.Now.AddDays(2).ToString("MM/dd"),
                    textDay = "小雨",
                    textNight = "阴",
                    tempMax = "22",
                    tempMin = "18",
                    iconDay = "305"
                };

                var testDaily3 = new Daily
                {
                    fxDate = DateTime.Now.AddDays(3).ToString("MM/dd"),
                    textDay = "晴",
                    textNight = "多云",
                    tempMax = "26",
                    tempMin = "19",
                    iconDay = "100"
                };

                // 【修复点6：使用修改后的字段名】
                if (_firstWeather != null) _firstWeather.DataContext = testNow;
                if (_secondWeather != null) _secondWeather.DataContext = testDaily1;
                if (_thirdWeather != null) _thirdWeather.DataContext = testDaily2;
                if (_fourthWeather != null) _fourthWeather.DataContext = testDaily3;

                tbZone.Text = "武汉 | 测试数据";
                Console.WriteLine("测试数据已显示");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"测试数据显示错误: {ex.Message}");
            }
        }
    }
}