using Google.Apis.Calendar.v3.Data;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.ViewModels.Calendar
{
    public class GoogleCalendarViewModel
    {
        [JsonProperty("sectionId")]
        public Guid? SectionId { get; set; }

        [JsonProperty("events")]
        public ICollection<Event> Events { get; set; }
    }
}
