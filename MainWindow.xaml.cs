using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Printing;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WPF_Client.Models;
using WPF_Client.RR;

namespace WPF_Client
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        TcpClient tcpClient;
        Stream stream;
        StreamReader reader;
        StreamWriter writer;
        public MainWindow()
        {
            InitializeComponent();
            /// config combo box method
            cbMethods.Items.Add("GET");
            cbMethods.Items.Add("POST");
            cbMethods.Items.Add("PUT");
            cbMethods.Items.Add("DELETE");
            cbMethods.Items.Add("PATCH");

            cbMethods.SelectedIndex = 0;


            // config text path input

        }

        public void cbMethods_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = cbMethods.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(selected)) return;

            //Debug.Write(selected);
        }

        

        public async void Button_Click(object sender, RoutedEventArgs e)
        {
            //Debug.WriteLine("send called");
            string method = cbMethods.SelectedItem as string;
            string path = inputpath.Text;
            string? body = inputbody.Text;
            if(inputbody.Text.Length == 0 || inputbody.Text == null)
            {
                body = null;
            }

            // 127.0.0.1:8080/api/abc/xyz
            string[] ipSplit = path.Split(':');
            string[] portSplit = ipSplit[1].Split("/");
            //Debug.WriteLine(ipSplit[0] +"-"+ int.Parse(portSplit[0]));
            // get endpoint
            int indexOfPort = 0;
            StringBuilder endpoint = new StringBuilder();
            foreach (string subPath in portSplit)
            {
                if (indexOfPort == 0)
                {
                    indexOfPort++;
                    continue;
                }
                endpoint.Append("/" + subPath);
            }
            // khoi tao tcp client 
            if (tcpClient == null)
            {                
                /// khoi tao tcp connection
                tcpClient = new TcpClient(ipSplit[0], int.Parse(portSplit[0]));
                stream = tcpClient.GetStream();
                reader = new StreamReader(stream, Encoding.ASCII, leaveOpen: true);
                writer = new StreamWriter(stream, Encoding.ASCII, leaveOpen: true) { AutoFlush = true };             
            }
            var request = new {method, path = endpoint.ToString(), body};
            string jsonRequest = JsonSerializer.Serialize(request);
            string res = await SendAndReceiveAsync(jsonRequest);
            outputresponse.Text = res;
        }

        public async Task SendRequestToServer(string jsonRequest)
        {
            await writer.WriteLineAsync(jsonRequest);
            await writer.FlushAsync();

        }
        public async Task<string> ReceiveRawAsync()
        {
            var line = await reader.ReadLineAsync();
            if (line == null) throw new Exception("Disconnected");
            return line;
        }


        public async Task<T> SendAndReceiveAsync<T>(string jsonRequest)
        {
            await SendRequestToServer(jsonRequest);

            var raw = await ReceiveRawAsync();
            Debug.WriteLine("RAW JSON = " + raw);

            var res = JsonSerializer.Deserialize<T>(raw);
            if (res == null) throw new Exception("Invalid JSON for type " + typeof(T).Name);

            return res;
        }

        public async Task<string> SendAndReceiveAsync(string jsonRequest)
        {
            await SendRequestToServer(jsonRequest);

            var raw = await ReceiveRawAsync();
            Debug.WriteLine("RAW JSON = " + raw);
            return raw;
        }

        private async void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (tcpClient == null)
            {
                /// khoi tao tcp connection
                tcpClient = new TcpClient("127.0.0.1",8080);
                stream = tcpClient.GetStream();
                reader = new StreamReader(stream, Encoding.ASCII, leaveOpen: true);
                writer = new StreamWriter(stream, Encoding.ASCII, leaveOpen: true) { AutoFlush = true };
            }
            object? body = null;
            var jsonRequest = new { method = "GET", path = "/product/10products", body };
            var res =await SendAndReceiveAsync<BResponse<List<Product>>>(JsonSerializer.Serialize(jsonRequest));

            if(res != null && res.Data != null)
            {
                List<Product> products = res.Data;
                datagrid.ItemsSource = products;
            }

        }

        private async void Button_Click_2(object sender, RoutedEventArgs e)
        {
            var path = @"C:\Users\Admin\OneDrive\Desktop\c#.txt";
            using var sw = new StreamWriter(path, false, Encoding.UTF8);

            foreach (var item in datagrid.Items)
                await sw.WriteLineAsync(item?.ToString() ?? "");

            MessageBox.Show("Export xong: " + path);
        }

    }
}