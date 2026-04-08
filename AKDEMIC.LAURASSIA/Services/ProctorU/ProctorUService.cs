// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using AKDEMIC.LAURASSIA.Services.ProctorU.Models;
using Newtonsoft.Json;

namespace AKDEMIC.LAURASSIA.Services.ProctorU
{
    public class ProctorUService : IProctorUService
    {
        #region Constants 
        private readonly string API_KEY = "c3fa1e50-c98c-4694-863a-4fb98156194c";
        private readonly string URL = "https://demo.proctoru.com/";

        private string EditTermExam() => $"{URL}/api/editTermExam";

        #endregion Constants

        #region Methods

        public async Task<string> WebRequest(HttpMethod method, string url, IEnumerable<KeyValuePair<string, string>> data = null)
        {

            var client = new HttpClient();
            var request = new HttpRequestMessage(method, url);
            request.Headers.Add("Authorization-Token", API_KEY);
            request.Content = new FormUrlEncodedContent(data);
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<EditTermExameResponse> EditTermExam(Guid termId, string termName, Guid examId, string description, string url, DateTime start, DateTime end, string teacher, string course, int attempts, int duration, bool active, string exam_no = null)
        {
            var random = new Random();
            var data = new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("time_sent", DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssz")),
                new KeyValuePair<string, string>("start_date", start.ToString("yyyy-MM-ddTHH:mm:ssz")),
                new KeyValuePair<string, string>("end_date", end.ToString("yyyy-MM-ddTHH:mm:ssz")),
                new KeyValuePair<string, string>("term_id", termId.ToString()),
                new KeyValuePair<string, string>("term_name", termName.ToString()),
                new KeyValuePair<string, string>("exam_id", examId.ToString()),
                new KeyValuePair<string, string>("description", description),


                //new KeyValuePair<string, string>("exam_url", url),
                new KeyValuePair<string, string>("exam_url", "https://aulavirtual.unica.edu.pe/"),


                new KeyValuePair<string, string>("instructors", teacher),
                new KeyValuePair<string, string>("courseno", course),
                new KeyValuePair<string, string>("max_attempt", attempts.ToString()),
                new KeyValuePair<string, string>("duration", duration.ToString()),
                new KeyValuePair<string, string>("active", active ? "Y" : "N"),
                new KeyValuePair<string, string>("password", random.Next(1000000000, 1999999999).ToString())
            };

            if (exam_no != null)
            {
                data.Add(new KeyValuePair<string, string>("exam_no", exam_no));
            }

            var jsonString = await WebRequest(HttpMethod.Post, EditTermExam(), data);

            if (jsonString == null) return null;

            return JsonConvert.DeserializeObject<EditTermExameResponse>(jsonString);
        }

        #endregion Methods
    }
}
