using static System.Net.WebRequestMethods;

namespace EduMzguler.WebUI.Helpers
{
    public static class HttpClientInstance
    {
        public static HttpClient CreateClient()
     {
        HttpClient client = new HttpClient();
           
        client.BaseAddress = new Uri("https://localhost:7038/api/");
          
        return client;


     }
    }
}
