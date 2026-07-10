using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace SwValidade.API
{
    public class API_Server
    {
        public static async Task<SwValidade.Models_API.SERVER> GetServer(string URI)
        {
            var httpClient = new HttpClient();            

            try
            {
                    var response = await httpClient.GetAsync(URI);
                    if (response.IsSuccessStatusCode)
                    {
                        var UsuarioJsonString =  await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<SwValidade.Models_API.SERVER>(UsuarioJsonString);
                    }
                    else
                    {
                        throw new Exception("Falha ao obter o server : " + response.StatusCode);
                    }
                }
                catch (Exception)
                {
                    return null;
                }
            
        }
        
    }
}
