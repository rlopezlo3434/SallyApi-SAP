using AppVentasAPI.Integrations.SAP.DTOs;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using System.Net.Security;
using System.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using RestSharp;
using System.Security.Cryptography.X509Certificates;
using AppVentasAPI.Integrations.SAP.DTOs;


namespace AppVentasAPI.Integrations.SAP
{
    public class SAPCaller
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public SAPCaller(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }


        public string ConexionSAP(string UserSAP, string PassSAP, string oCompanyDB, int TipoConexion = 0)
        {
            try
            {
                var oLogin = new LoginSAP
                {
                    CompanyDB = string.IsNullOrEmpty(oCompanyDB) ? UtilsSAP.BD_SAP_DEV : oCompanyDB,
                    UserName = string.IsNullOrEmpty(UserSAP) ? UtilsSAP.UserSAP : UserSAP,
                    Password = string.IsNullOrEmpty(PassSAP) ? UtilsSAP.PassSAP : PassSAP,
                    Language = 25
                };

                var url = ((TipoConexion == 0) ? UtilsSAP.URL_SAP_PRU : UtilsSAP.URL_SAP_PRU) + "Login";
                var json = JsonConvert.SerializeObject(oLogin);

                var respuesta = PostConexion(url, json);

                if (string.IsNullOrEmpty(respuesta))
                    return "- Error en la Conexión";

                // 👇 NUEVO: ya no se intenta deserializar, simplemente se devuelve el token
                if (respuesta.StartsWith("-"))
                    return respuesta;

                // ✅ respuesta ya es el token (por ejemplo: fd7fd332-a558-11f0-8000-98f2b32d418c)
                return respuesta;
            }
            catch (Exception ex)
            {
                return "- " + ex.Message;
            }
        }



        private static bool ValidarCertificado(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        public static string PostConexion(string url, string json, string autorizacion = "")
        {
            try
            {
                // Configurar cliente con contenedor de cookies y SSL flexible
                var options = new RestClientOptions(url)
                {
                    RemoteCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true,
                    ThrowOnAnyError = false,
                    MaxTimeout = 20000,
                    CookieContainer = new CookieContainer()
                };

                var client = new RestClient(options);

                // Crear request correctamente (sin ToString())
                var request = new RestRequest("", Method.Post);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Cache-Control", "no-cache");

                if (!string.IsNullOrEmpty(autorizacion))
                    request.AddHeader("Authorization", autorizacion);

                request.AddStringBody(json, DataFormat.Json);

                // Ejecutar SIN async
                var response = client.Execute(request);
                string oToken = "";

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    // Extraer cookies desde el contenedor
                    var cookies = options.CookieContainer.GetCookies(new Uri(url)).Cast<Cookie>().ToList();

                    if (cookies.Any(x => x.Name == "B1SESSION"))
                        oToken = cookies.First(x => x.Name == "B1SESSION").Value;
                }

                return oToken;
            }
            catch (Exception ex)
            {
                return "- " + ex.Message;
            }
        }


        public dynamic Post(string url, string json, string autorizacion)
        {
            try
            {
                Console.WriteLine("➡️ Iniciando POST hacia: " + url);

                var options = new RestClientOptions(url)
                {
                    RemoteCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true,
                    ThrowOnAnyError = false,
                    Timeout = TimeSpan.FromSeconds(100)
                };

                var client = new RestClient(options);
                var request = new RestRequest();
                request.Method = Method.Post;

                // 🔹 Headers y cookie
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Cache-Control", "no-cache");
                request.CookieContainer = new CookieContainer();
                request.CookieContainer.Add(new Uri(url), new Cookie("B1SESSION", autorizacion.Trim()));

                // 🔹 Cuerpo del POST
                request.AddStringBody(json, DataFormat.Json);

                Console.WriteLine("📦 JSON enviado:");
                Console.WriteLine(json);

                var response = client.Execute(request);

                Console.WriteLine($"📡 Respuesta recibida: StatusCode={response.StatusCode}");
                Console.WriteLine($"🔍 Response.Content: {response.Content}");

                if (response.ErrorException != null)
                {
                    Console.WriteLine("❌ Error interno de RestSharp:");
                    Console.WriteLine(response.ErrorException.ToString());
                }

                dynamic datos = null;
                if (!string.IsNullOrWhiteSpace(response.Content))
                {
                    datos = JsonConvert.DeserializeObject<dynamic>(response.Content);
                }

                return datos;
            }
            catch (Exception ex)
            {
                Console.WriteLine("🔥 Excepción capturada en Post:");
                Console.WriteLine(ex.ToString());
                return null;
            }
        }





        public dynamic Get(string URL, string autorizacion)
        {
            try
            {
                var client = new RestClient(URL);
                var request = new RestRequest(Method.Get.ToString());

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.DefaultConnectionLimit = 9999;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | (SecurityProtocolType)768 | SecurityProtocolType.Tls;
                ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(ValidarCertificado);

                request.AddHeader("content-type", "application/json");
                request.AddHeader("cache-control", "no-cache");
                request.CookieContainer = new CookieContainer();
                request.CookieContainer.Add(new Uri(URL), new Cookie("B1SESSION", autorizacion.Trim()));

                RestResponse response = client.Execute(request);

                var oRespuesta = response.Content;

                dynamic datos = oRespuesta; // JsonConvert.DeserializeObject(response.Content);

                return datos;
            }
            catch (Exception ex)
            {
                return "- " + ex.Message;
            }
        }

        //APP VENTA
        public async Task<string> GetAsync(string url, string sessionId)
        {
            try
            {
                var options = new RestClientOptions(url)
                {
                    RemoteCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true,
                    ThrowOnAnyError = false
                };

                var client = new RestClient(options);

                var request = new RestRequest("", Method.Get);

                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Cache-Control", "no-cache");
                request.AddHeader("Cookie", $"B1SESSION={sessionId.Trim()}"); // ✅ esta línea reemplaza AddCookie()

                var response = await client.ExecuteAsync(request);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return $"- Error SAP: {response.StatusCode} - {response.ErrorMessage}";
                }

                return response.Content ?? "";
            }
            catch (Exception ex)
            {
                return "- " + ex.Message;
            }
        }

    }
}
