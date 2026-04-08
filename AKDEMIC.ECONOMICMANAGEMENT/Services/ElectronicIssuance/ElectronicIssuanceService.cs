using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ECONOMICMANAGEMENT.Services.ElectronicIssuance.Models;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;

namespace AKDEMIC.ECONOMICMANAGEMENT.Services.ElectronicIssuance
{
    public class ElectronicIssuanceService : IElectronicIssuanceService
    {
        private const string uriBase = ConstantHelpers.Efact.Uri.BASE;
        private readonly IMemoryCache _memoryCache;

        public ElectronicIssuanceService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public async Task<IssuanceResult> SendInvoice(Invoice invoice)
        {
            var result = await PostAsync(invoice, ConstantHelpers.Efact.Uri.SEND_INVOICE);
            return result;
        }

        public async Task<IssuanceResult> SendBallot(Invoice invoice)
        {
            var result = await PostAsync(invoice, ConstantHelpers.Efact.Uri.SEND_BALLOT);
            return result;
        }

        public async Task<IssuanceResult> QueryTicket(string ticket)
        {
            var utcExpiration = _memoryCache.Get<DateTime?>("expiration_efact");
            var token = !utcExpiration.HasValue || utcExpiration.Value < DateTime.UtcNow ? GetToken().Token : _memoryCache.Get<string>("token_efact");

            using (var client = new HttpClient { BaseAddress = new Uri(uriBase) })
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                using (var response = await client.GetAsync(string.Format(ConstantHelpers.Efact.Uri.QUERY_TICKETSTATUS, ticket)))
                {
                    var serviceResponse = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode) throw new Exception(serviceResponse.StartsWith('"') ? JsonConvert.DeserializeObject<string>(serviceResponse) : serviceResponse);

                    return JsonConvert.DeserializeObject<IssuanceResult>(serviceResponse);
                }
            }
        }

        public async Task<string> GetCdr(string ticket)
        {
            var utcExpiration = _memoryCache.Get<DateTime?>("expiration_efact");
            var token = !utcExpiration.HasValue || utcExpiration.Value < DateTime.UtcNow ? GetToken().Token : _memoryCache.Get<string>("token_efact");

            using (var client = new HttpClient { BaseAddress = new Uri(uriBase) })
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                using (var response = await client.GetAsync(string.Format(ConstantHelpers.Efact.Uri.QUERY_GETCDR, ticket)))
                {
                    var serviceResponse = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode) throw new Exception(serviceResponse.StartsWith('"') ? JsonConvert.DeserializeObject<string>(serviceResponse) : serviceResponse);

                    return serviceResponse.StartsWith('"') ? JsonConvert.DeserializeObject<string>(serviceResponse) : serviceResponse;
                }
            }
        }

        private AuthenticationResult GetToken()
        {
            var request = WebRequest.Create(ConstantHelpers.Efact.Uri.AUTH_URI);
            request.Proxy = WebRequest.DefaultWebProxy;
            request.Headers.Add("Authorization", ConstantHelpers.Efact.AUTH_KEY);
            request.ContentType = "application/x-www-form-urlencoded";
            request.Method = "POST";
            var response = request.GetResponse();
            var streamResponse = response.GetResponseStream();
            var stremReader = new StreamReader(streamResponse, Encoding.GetEncoding("utf-8"));
            var authenticationResponse = JsonConvert.DeserializeObject<AuthenticationResult>(stremReader.ReadToEnd());

            _memoryCache.GetOrCreate("expiration_efact", entry =>
            {
                entry.SlidingExpiration = new TimeSpan(0, 50, 0);
                return authenticationResponse.Expiration;
            });

            _memoryCache.GetOrCreate("token_efact", entry =>
            {
                entry.SlidingExpiration = new TimeSpan(0, 50, 0);
                return authenticationResponse.Token;
            });

            return authenticationResponse;
        }

        private async Task<IssuanceResult> PostAsync<T>(T data, string uri)
        {
            var utcExpiration = _memoryCache.Get<DateTime?>("expiration_efact");
            var token = !utcExpiration.HasValue || utcExpiration.Value < DateTime.UtcNow ? GetToken().Token : _memoryCache.Get<string>("token_efact");
            using (var client = new HttpClient { BaseAddress = new Uri(uriBase) })
            {
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var serializedEntity = JsonConvert.SerializeObject(data);
                var content = new StringContent(serializedEntity, Encoding.UTF8, "application/json");

                using (var response = await client.PostAsync(uri, content))
                {
                    var serviceResponse = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode) throw new Exception(serviceResponse.StartsWith('"') ? JsonConvert.DeserializeObject<string>(serviceResponse) : serviceResponse);

                    return JsonConvert.DeserializeObject<IssuanceResult>(serviceResponse);
                }
            }
        }

        public async Task<IssuanceResult> SendCreditNote(CreditNote creditNote)
        {
            var result = await PostAsync(creditNote, ConstantHelpers.Efact.Uri.SEND_CREDITNOTE);
            return result;
        }
    }
}