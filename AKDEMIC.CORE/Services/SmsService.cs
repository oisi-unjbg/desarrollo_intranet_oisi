using iTextSharp.xmp.options;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
//using Twilio.Types;
//using Twilio;
using AKDEMIC.CORE.Models;
//using Twilio.Rest.Api.V2010.Account;

namespace AKDEMIC.CORE.Services
{
    public class SmsService : ISmsService
    {
        //public SmsService(IOptions<SMSoptions> optionsAccessor)
        //{
        //    Options = optionsAccessor.Value;
        //}

        //public SMSoptions Options { get; }  // set only via Secret Manager

        public Task SendSmsAsync(SMSOptions options, string number, string message)
        {
            // Plug in your SMS service here to send a text message.
            // Your Account SID from twilio.com/console
            var accountSid = options.AccountIdentification;
            // Your Auth Token from twilio.com/console
            var authToken = options.AccountPassword;

            return Task.FromResult(0);
            //TwilioClient.Init(accountSid, authToken);

            //return MessageResource.CreateAsync(
            //  to: new PhoneNumber(number),
            //  from: new PhoneNumber(options.AccountFrom),
            //  body: message);
        }
    }
}
