// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using AKDEMIC.LAURASSIA.Services.Turnitin.Models;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace AKDEMIC.LAURASSIA.Services.Turnitin
{
    public class TurnitinService : ITurnitinService
    {
        #region Constants 
        private readonly string API_KEY = "0b00e4a7ec8542adac7e708aad439577";
        private readonly string TII_API_URL = "enchufate.tii-sandbox.com";
        private readonly string EULA_VERSION = "v1beta";
        private readonly string LANG = "es-MX";

        private string AcceptEulaVersion() => $"https://{TII_API_URL}/api/v1/eula/{EULA_VERSION}/accept";
        private string CreateSubmission() => $"https://{TII_API_URL}/api/v1/submissions";
        private string UploadSumissionFiles(Guid submissionId) => $"https://{TII_API_URL}/api/v1/submissions/{submissionId}/original";
        private string GetSubmissionInfo(Guid submissionId) => $"https://{TII_API_URL}/api/v1/submissions/{submissionId}";
        private string GenerateSimilarityReportURL(Guid submissionId) => $"https://{TII_API_URL}/api/v1/submissions/{submissionId}/similarity";
        private string GetSimilarityReportInfo(Guid submissionId) => $"https://{TII_API_URL}/api/v1/submissions/{submissionId}/similarity";
        private string CreateViewerLaunchURL(Guid submissionId) => $"https://{TII_API_URL}/api/v1/submissions/{submissionId}/viewer-url";

        #endregion Constants

        #region Methods

        public async Task<string> WebRequest(HttpMethod method, string url, string parameters = null)
        {
            try
            {
                var webRequest = (HttpWebRequest)System.Net.WebRequest.Create(url);
                webRequest.Method = method.ToString();
                webRequest.ContentType = "application/json";
                webRequest.Headers.Add(HttpRequestHeader.Authorization, $"Bearer {API_KEY}");
                webRequest.Headers.Add("X-Turnitin-Integration-Name", "Laurassia");
                webRequest.Headers.Add("X-Turnitin-Integration-Version", "1.0.0");

                if (!string.IsNullOrEmpty(parameters))
                {
                    using (var stream = new StreamWriter(webRequest.GetRequestStream()))
                    {
                        stream.Write(parameters);
                    }
                }

                var response = (HttpWebResponse)(await webRequest.GetResponseAsync());
                var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
                return responseString;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<string> WebRequestFile(HttpMethod method, string url, IFormFile file)
        {
            try
            {
                byte[] fileBytes;
                using (var ms = new MemoryStream())
                {
                    file.CopyTo(ms);
                    fileBytes = ms.ToArray();
                }

                using var fileContent = new ByteArrayContent(fileBytes);
                fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("binary/octet-stream");
                fileContent.Headers.ContentDisposition = ContentDispositionHeaderValue.Parse($"inline; filename=\"{file.FileName}\"");

                var httpClient = new HttpClient();

                using (var request = new HttpRequestMessage())
                {
                    request.RequestUri = new Uri(url);
                    request.Method = HttpMethod.Put;
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", API_KEY);
                    request.Headers.Add("X-Turnitin-Integration-Name", "Laurassia");
                    request.Headers.Add("X-Turnitin-Integration-Version", "1.0.0");
                    request.Content = fileContent;
                    var result = await httpClient.SendAsync(request);
                    return await result.Content.ReadAsStringAsync();
                };
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<AcceptEULA> AcceptEULA(string userId)
        {
            var data = new AcceptEULA()
            {
                accepted_timestamp = DateTime.UtcNow,
                version = EULA_VERSION,
                user_id = userId,
                language = LANG
            };

            var parameters = JsonConvert.SerializeObject(data);

            var jsonString = await WebRequest(HttpMethod.Post, AcceptEulaVersion(), parameters);

            if (jsonString == null) return null;

            return JsonConvert.DeserializeObject<AcceptEULA>(jsonString);
        }

        public async Task<CreateSubmissionResponse> CreateSubmission(string title, string userId, string email, string firstName, string lastName)
        {
            var data = new CreateSubmissionRequest()
            {
                owner = userId,
                title = title,
                metadata = new Metadata()
                {
                    owners = new List<Owner>() {
                        new Owner(){
                            email = email,
                            family_name = lastName,
                            given_name = firstName,
                            id = userId
                        }
                    },
                    original_submitted_time = DateTime.UtcNow
                }
            };

            var parameters = JsonConvert.SerializeObject(data);

            var jsonString = await WebRequest(HttpMethod.Post, CreateSubmission(), parameters);

            if (jsonString == null) return null;

            return JsonConvert.DeserializeObject<CreateSubmissionResponse>(jsonString);
        }

        public async Task<UploadSubmissionResponse> UploadSubmission(Guid submissionId, IFormFile file)
        {
            var jsonString = await WebRequestFile(HttpMethod.Put, UploadSumissionFiles(submissionId), file);

            if (jsonString == null) return null;

            return JsonConvert.DeserializeObject<UploadSubmissionResponse>(jsonString);
        }

        public async Task<GetSubmissionInfoResponse> GetSumissionInfo(Guid submissionId)
        {
            var jsonString = await WebRequest(HttpMethod.Get, GetSubmissionInfo(submissionId));

            if (jsonString == null) return null;

            return JsonConvert.DeserializeObject<GetSubmissionInfoResponse>(jsonString);
        }

        public async Task<GetSimilarityReportResponse> GenerateSimilarityReport(Guid submissionId)
        {
            var data = new GenerateSimilarityReportRequest()
            {
                generation_settings = new GenerationSettings()
                {
                    search_repositories = new List<string> { "INTERNET", "SUBMITTED_WORK", "PUBLICATION", "CROSSREF", "CROSSREF_POSTED_CONTENT" }
                }
            };

            var parameters = JsonConvert.SerializeObject(data);

            var jsonString = await WebRequest(HttpMethod.Put, GenerateSimilarityReportURL(submissionId), parameters);

            if (jsonString == null) return null;

            return JsonConvert.DeserializeObject<GetSimilarityReportResponse>(jsonString);
        }

        public async Task<GetSimilarityReportInfoResponse> GetSimilarityInfo(Guid submissionId)
        {
            var jsonString = await WebRequest(HttpMethod.Get, GetSimilarityReportInfo(submissionId));

            if (jsonString == null) return null;

            return JsonConvert.DeserializeObject<GetSimilarityReportInfoResponse>(jsonString);
        }

        public async Task<CreateViewerLaunchResponse> CreateViewerLaunch(Guid submissionId, string currentUserId, string permission, string firstName, string lastName)
        {
            var data = new CreateViewerLaunchRequest()
            {
                viewer_user_id = currentUserId,
                locale = LANG,
                viewer_default_permission_set = permission,
                author_metadata_override = new AuthorMetadataOverride()
                {
                    family_name = lastName,
                    given_name = firstName
                }
            };

            var parameters = JsonConvert.SerializeObject(data);

            var jsonString = await WebRequest(HttpMethod.Post, CreateViewerLaunchURL(submissionId), parameters);

            if (jsonString == null) return null;

            return JsonConvert.DeserializeObject<CreateViewerLaunchResponse>(jsonString);
        }

        #endregion Methods
    }
}
