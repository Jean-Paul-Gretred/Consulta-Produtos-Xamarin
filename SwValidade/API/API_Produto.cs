using Newtonsoft.Json;
using SwValidade.Models_DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace SwValidade.API
{
    internal class API_Produto
    {
        public static async Task<List<T_PRODUTO>> GetProdutos(string URI)
        {
            var client = new HttpClient();
            
                try
                {
                    using (var response = await client.GetAsync(URI))
                    {
                        if (response.IsSuccessStatusCode)
                        {
                            var ProdutoJsonString = await response.Content.ReadAsStringAsync();
                            return JsonConvert.DeserializeObject<T_PRODUTO[]>(ProdutoJsonString).ToList();
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
                catch (Exception)
                {
                    return null;
                }
            
        }
        public static async Task<List<T_PRODUTO_CONSULTA>> GetProdutosConsulta(string URI)
        {
            var client = new HttpClient();

            try
            {
                using (var response = await client.GetAsync(URI))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var ProdutoJsonString = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<T_PRODUTO_CONSULTA[]>(ProdutoJsonString).ToList();
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            catch (Exception e)
            {
                var result = e;
                return null;
            }

        }
        public static async Task<List<T_PRODUTO_ETIQUETA>> GetProdutosEtiqueta(string URI)
        {
            var client = new HttpClient();

            try
            {
                using (var response = await client.GetAsync(URI))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var ProdutoJsonString = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<T_PRODUTO_ETIQUETA[]>(ProdutoJsonString).ToList();
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            catch (Exception e)
            {
                var result = e;
                return null;
            }

        }
        public static async Task<bool> AtualizarData(string URI)
        {
            var client = new HttpClient();
            
                using (var response = await client.GetAsync(URI))
                {
                    //App.StatusCode = (int)response.StatusCode;
                    if (response.IsSuccessStatusCode)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            
        }
        public static async Task<bool> MarcarEtiqueta(string URI)
        {
            var client = new HttpClient();

            using (var response = await client.GetAsync(URI))
            {
                //App.StatusCode = (int)response.StatusCode;
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

        }
        public static async Task<bool> AtualizarPreco(string URI)
        {
            var client = new HttpClient();

            using (var response = await client.GetAsync(URI))
            {
                //App.StatusCode = (int)response.StatusCode;
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

        }
        
        public static async Task<bool> AtualizarEstoque(string URI)
        {
            var client = new HttpClient();

            using (var response = await client.GetAsync(URI))
            {
                //App.StatusCode = (int)response.StatusCode;
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

        }
        public static async Task<Permissao> PermitirAcesso(string URI)
        {
            var client = new HttpClient();

            try
            {
                using (var response = await client.GetAsync(URI))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var ProdutoJsonString = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<Permissao>(ProdutoJsonString);
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            catch (Exception)
            {
                return null;
            }

        }

        public static async Task<T_LOGIN> GetLogin(string URI)
        {
            var client = new HttpClient();
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(URI);
                    if (response.IsSuccessStatusCode)
                    {
                        var UsuarioJsonString = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<T_LOGIN>(UsuarioJsonString);
                    }
                    else
                    {
                        throw new Exception("Falha ao obter o produto : " + response.StatusCode);
                    }
                }
                catch (Exception)
                {
                    return null;
                }
            }
        }
    }
}
