using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using ERP.API;
using Microsoft.Extensions.Configuration;



public class FactoryService : IFactoryService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration; // ✅ Add this
    private readonly Dictionary<string, FactoryModel> _factories;

    public FactoryService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration; // ✅ Assign it here

        // ✅ Read factories from appsettings.json
        _factories = configuration.GetSection("Factories").GetChildren()
            .ToDictionary(
                x => x.Key,
                x => x.Get<FactoryModel>()
            );
    }

    public async Task<bool> SendToFactoriesAsync(string urlKey, object entity, List<string> selectedFactoryKeys = null)
    {
        bool allSuccess = true;
        var factoriesToSend = selectedFactoryKeys ?? _factories.Values.Select(f => f.DB).ToList();

        foreach (var factoryKey in factoriesToSend)
        {
            // ✅ value (DB) se match karna
            var factory = _factories.Values.FirstOrDefault(f => f.DB.Equals(factoryKey, StringComparison.OrdinalIgnoreCase));
            if (factory == null)
            {
                Console.WriteLine($"[ERROR] No factory found with DB '{factoryKey}'.");
                allSuccess = false;
                continue;
            }

            var url = GetFullUrlForFactory(factory, urlKey);
            if (string.IsNullOrEmpty(url))
            {
                Console.WriteLine($"[ERROR] No endpoint found for {urlKey} at {factory.Name}.");
                allSuccess = false;
                continue;
            }

            // ✅ Inject FactoryId
            int factoryIdFromConfig = Convert.ToInt32(_configuration["AppSettings:FactoryId"]);
            var factoryIdProp = entity.GetType().GetProperty("FactoryId");
            if (factoryIdProp != null && factoryIdProp.CanWrite)
            {
                factoryIdProp.SetValue(entity, factoryIdFromConfig);
            }

            // ✅ Send data
            bool success = await SendToUrlAsync(url, factory.DB, entity);
            if (!success)
            {
                Console.WriteLine($"[ERROR] Failed to transfer entity to {factory.Name}.");
                allSuccess = false;
            }
            else
            {
                Console.WriteLine($"[INFO] Entity transferred successfully to {factory.Name}.");
            }
        }

        return allSuccess;
    }



    private string GetFullUrlForFactory(FactoryModel factory, string endpointKey)
    {
        if (factory.Endpoints.TryGetValue(endpointKey, out var endpointPath))
        {
            return $"{factory.BaseUrl}{endpointPath}";
        }
        return null;
    }
    public async Task<bool> SendToUrlAsync(string url, string db, object entity)
    {
        using (var client = new HttpClient())
        {
            try
            {
                // ✅ Step 1: Get FactoryId from appsettings
                int factoryId = Convert.ToInt32(_configuration["AppSettings:FactoryId"]);

                // ✅ Step 2: Create final payload with FactoryId and Data
                var payload = new
                {
                    FactoryId = factoryId,
                    Data = entity
                };

                // ✅ Step 3: Serialize the full payload
                var json = JsonConvert.SerializeObject(payload, Formatting.Indented, new JsonSerializerSettings
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    PreserveReferencesHandling = PreserveReferencesHandling.None
                });

                Console.WriteLine("📤 Final JSON Sending:\n" + json);

                // ✅ Step 4: Send as HTTP content
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                using var request = new HttpRequestMessage(HttpMethod.Post, url)
                {
                    Content = content
                };

                // ✅ Step 5: Add DB header if needed
                request.Headers.Add("DBConnectionStringName", db);

                var response = await client.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("✅ Sent Successfully: " + await response.Content.ReadAsStringAsync());
                    return true;
                }
                else
                {
                    Console.WriteLine("❌ Failed to Send: " + await response.Content.ReadAsStringAsync());
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Exception during send: " + ex.Message);
                return false;
            }
        }
    }




    //public async Task<bool> SendToUrlAsync(string url, string db, object entity)
    //{
    //    using (var client = new HttpClient())
    //    {
    //        try
    //        {
    //            var json = JsonConvert.SerializeObject(entity, Formatting.Indented, new JsonSerializerSettings
    //            {
    //                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
    //                PreserveReferencesHandling = PreserveReferencesHandling.None
    //            });

    //            Console.WriteLine("📤 Final JSON Sending:\n" + json);

    //            var content = new StringContent(json, Encoding.UTF8, "application/json");

    //            using var request = new HttpRequestMessage(HttpMethod.Post, url)
    //            {
    //                Content = content
    //            };

    //            request.Headers.Add("DBConnectionStringName", db);

    //            var response = await client.SendAsync(request);

    //            if (response.IsSuccessStatusCode)
    //            {
    //                Console.WriteLine("✅ Sent Successfully: " + await response.Content.ReadAsStringAsync());
    //                return true;
    //            }
    //            else
    //            {
    //                Console.WriteLine("❌ Failed to Send: " + await response.Content.ReadAsStringAsync());
    //                return false;
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            Console.WriteLine("❌ Exception during send: " + ex.Message);
    //            return false;
    //        }
    //    }
    //}


}


































//namespace ERP.API
//{
//    public class FactoryService : IFactoryService
//    {
//        private readonly IHttpClientFactory _httpClientFactory;
//        private readonly Dictionary<string, FactoryModel> _factories;

//        public FactoryService(IHttpClientFactory httpClientFactory, Dictionary<string, FactoryModel> factories)
//        {
//            _httpClientFactory = httpClientFactory;
//            _factories = factories;
//        }
//        public async Task<bool> SendToFactoriesAsync(string endpointKey, object entity, List<string> selectedFactoryKeys = null)
//        {
//            bool allSuccess = true;

//            // If selectedFactoryKeys is null, send to all factories
//            var factoriesToSend = selectedFactoryKeys ?? _factories.Keys.ToList();

//            foreach (var factoryKey in factoriesToSend)
//            {
//                if (!_factories.ContainsKey(factoryKey))
//                {
//                    Console.WriteLine($"[ERROR] Factory key '{factoryKey}' not found. Skipping.");
//                    allSuccess = false;
//                    continue;
//                }

//                var factory = _factories[factoryKey];

//                try
//                {
//                    // Get the full URL for this endpoint
//                    var url = GetFullUrlForFactory(factory, endpointKey);

//                    // Check if the URL is null or empty, handle the error
//                    if (string.IsNullOrEmpty(url))
//                    {
//                        Console.WriteLine($"[ERROR] No endpoint found for {endpointKey} at {factory.Name}. Skipping this factory.");
//                        allSuccess = false;
//                        continue; // Skip this factory and move to the next
//                    }

//                    bool success = await SendToUrlAsync(url, factory.DB, entity);
//                    if (!success)
//                    {
//                        Console.WriteLine($"[ERROR] Failed to transfer entity to {factory.Name}.");
//                        allSuccess = false;
//                    }
//                    else
//                    {
//                        Console.WriteLine($"[INFO] Entity transferred successfully to {factory.Name}.");
//                    }
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine($"[EXCEPTION] Error transferring entity to {factory.Name}: {ex.Message}");
//                    allSuccess = false;
//                }
//            }

//            return allSuccess;
//        }


//        //public async Task<bool> SendToFactoriesAsync(string endpointKey, object entity)
//        //{
//        //    bool allSuccess = true;

//        //    foreach (var factory in _factories.Values)
//        //    {
//        //        try
//        //        {
//        //            // Get the full URL for this endpoint
//        //            var url = GetFullUrlForFactory(factory, endpointKey);

//        //            // Check if the URL is null or empty, handle the error
//        //            if (string.IsNullOrEmpty(url))
//        //            {
//        //                Console.WriteLine($"[ERROR] No endpoint found for {endpointKey} at {factory.Name}. Skipping this factory.");
//        //                allSuccess = false;
//        //                continue; // Skip this factory and move to the next
//        //            }

//        //            bool success = await SendToUrlAsync(url, factory.DB, entity);
//        //            if (!success)
//        //            {
//        //                Console.WriteLine($"[ERROR] Failed to transfer entity to {factory.Name}.");
//        //                allSuccess = false;
//        //            }
//        //            else
//        //            {
//        //                Console.WriteLine($"[INFO] Entity transferred successfully to {factory.Name}.");
//        //            }
//        //        }
//        //        catch (Exception ex)
//        //        {
//        //            Console.WriteLine($"[EXCEPTION] Error transferring entity to {factory.Name}: {ex.Message}");
//        //            allSuccess = false;
//        //        }
//        //    }

//        //    return allSuccess;
//        //}

//        private string GetFullUrlForFactory(FactoryModel factory, string endpointKey)
//        {
//            if (factory.Endpoints.TryGetValue(endpointKey, out var endpointPath))
//            {
//                return $"{factory.BaseUrl}{endpointPath}";
//            }

//            Console.WriteLine($"[ERROR] Endpoint key '{endpointKey}' not found for factory {factory.Name}.");
//            return null;
//        }

//        private async Task<bool> SendToUrlAsync(string url, string db, object entity)
//        {
//            try
//            {
//                var jsonContent = new StringContent(JsonConvert.SerializeObject(entity, new JsonSerializerSettings
//                {
//                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore
//                }), Encoding.UTF8, "application/json");

//                using var request = new HttpRequestMessage(HttpMethod.Post, url)
//                {
//                    Content = jsonContent
//                };

//                request.Headers.Add("DBConnectionStringName", db);

//                HttpResponseMessage response = await _httpClientFactory.CreateClient().SendAsync(request);

//                if (response.IsSuccessStatusCode)
//                {
//                    Console.WriteLine($"[SUCCESS] Entity sent to {url}.");
//                }
//                else
//                {
//                    Console.WriteLine($"[FAILURE] Failed to send entity to {url}. Status Code: {response.StatusCode}");
//                }

//                return response.IsSuccessStatusCode;
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"[EXCEPTION] Error sending entity to {url}: {ex.Message}");
//                return false;
//            }
//        }
//    }
//}
