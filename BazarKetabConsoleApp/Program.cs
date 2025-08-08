using Microsoft.Extensions.Configuration;

namespace BazarKetabConsoleApp
{
    internal class Program
    {
        public static async Task Main(string[] args)
        {

            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()) // Ensure proper path
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var settings = config.GetSection("AppSettings");

            int vendorId = settings.GetValue<int>("VendorId");
            int pageNumber = settings.GetValue<int>("PageNumber");
            int pageSize = settings.GetValue<int>("PageSize");
            double minPrice = settings.GetValue<double>("MinPrice");
            double maxPrice = settings.GetValue<double>("MaxPrice");
            int sleeptime = settings.GetValue<int>("sleeptime");


            var list = new List<string>();
            try
            {
                var apiData = await GetBook(vendorId, pageNumber, pageSize);
                while (apiData != null && apiData.items.Count > 0)
                {
                    pageNumber++;
                    foreach (var item in apiData.items)
                    {
                        if (item.price >= minPrice && item.price <= maxPrice && item.quantity > 0)
                        {
                            list.Add($"{item.title},{item.price.ToString()}");
                        }
                    }

                    if (apiData.items.Count < pageSize)
                        break;
                    Thread.Sleep(sleeptime);
                    apiData = await GetBook(vendorId, pageNumber, pageSize);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            WriteListToFile(list, $"Vendor-{vendorId}.txt");
        }

        public static Task<MyApiResponse> GetBook(int vendorId, int pageNumber = 1, int pageSize = 10)
        {
            ApiCaller caller = new ApiCaller();
            var apiUrl = $"https://gateway.ketab.ir/stock/api/StockItem/AllStockItemsForCustomer?VendorId={vendorId}&PageNumber={pageNumber}&PageSize={pageSize}"; // Replace with your actual API URL
            return caller.CallApiAndDeserializeAsync(apiUrl);
        }
        public static void WriteListToFile(List<string> dataList, string filePath)
        {
            File.WriteAllLines(filePath, dataList);
        }
    }
}
