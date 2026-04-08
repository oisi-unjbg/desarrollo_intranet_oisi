using System;
using System.Net;
using System.Text;
using AKDEMIC.ENROLLMENT.Utility.Request;
using AKDEMIC.ENROLLMENT.Utility.Result;
using Newtonsoft.Json;

namespace AKDEMIC.ENROLLMENT.Utility
{
    public class ChatAPI
    {
        private static string URL = "http://akdemic-chat.azurewebsites.net";
        private static string URL_CHAT_ADD(byte system) => $"{URL}/{system}/chat/agregar";
        private static string URL_CHATS_GET(byte system, string userId) => $"{URL}/{system}/chats/{userId}/get";
        private static string URL_MESSAGE_ADD(byte system) => $"{URL}/{system}/mensaje/agregar";
        private static string URL_MESSAGES_GET(byte system, Guid chatId) => $"{URL}/{system}/mensajes/{chatId}/get";

        private static string JsonStringPorGet(string url)
        {
            try
            {
                WebClient client = new WebClient
                {
                    Encoding = Encoding.UTF8
                };
                return client.DownloadString(url);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static string JsonStringPost(string url, string parameters)
        {
            try
            {
                WebClient client = new WebClient
                {
                    Headers = { [HttpRequestHeader.ContentType] = "application/json" },
                    Encoding = Encoding.UTF8
                };
                return client.UploadString(url, parameters);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static AddChatResult AddChat(AddChatRequest model)
        {
            try
            {
                var parameters = JsonConvert.SerializeObject(model);
                var jsonString = JsonStringPost(URL_CHAT_ADD(CORE.Helpers.ConstantHelpers.Chat.System.Enrollment), parameters);
                if (jsonString == null) return null;
                return JsonConvert.DeserializeObject<AddChatResult>(jsonString);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static AddChatResult AddMessage(AddMessageRequest model)
        {
            try
            {
                var parameters = JsonConvert.SerializeObject(model);
                var jsonString = JsonStringPost(URL_MESSAGE_ADD(CORE.Helpers.ConstantHelpers.Chat.System.Enrollment), parameters);
                if (jsonString == null) return null;
                return JsonConvert.DeserializeObject<AddChatResult>(jsonString);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static GetChatsResult GetChats(string userId)
        {
            try
            {
                var jsonString = JsonStringPorGet(URL_CHATS_GET(CORE.Helpers.ConstantHelpers.Chat.System.Enrollment, userId));
                if (jsonString == null) return null;
                return JsonConvert.DeserializeObject<GetChatsResult>(jsonString);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static GetMessagesResult GetMessages(Guid chatId)
        {
            try
            {
                var jsonString = JsonStringPorGet(URL_MESSAGES_GET(CORE.Helpers.ConstantHelpers.Chat.System.Enrollment, chatId));
                if (jsonString == null) return null;
                return JsonConvert.DeserializeObject<GetMessagesResult>(jsonString);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
