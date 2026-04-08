// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.LAURASSIA.Services.ProctorU.Models
{
    //public class EditTermExam
    //{
    //    public DateTime time_sent { get; set; }
    //    //public string? term_no { get; set; }
    //    public Guid term_id { get; set; }
    //    public string term_name { get; set; }
    //    public Guid exam_id { get; set; }
    //    //public string exam_no { get; set; }
    //    public string description { get; set; }
    //    public string exam_url { get; set; }
    //    //public string notes {get;set;}
    //    public string password { get; set; }
    //    public DateTime start_date { get; set; }
    //    public DateTime end_date { get; set; }
    //    public string instructors { get; set; }
    //    public string courseno { get; set; }
    //    public int max_attempt { get; set; }
    //    public int duration { get; set; }
    //    public bool active { get; set; }
    //    //whitelist_urls
    //    //preset medium
    //    //permitted_resources_list  
    //    //other_resources   
    //}
    public class Data
    {
        public int exam_no { get; set; }
        public string exam_id { get; set; }
        public string invite_url { get; set; }
    }

    public class EditTermExameResponse
    {
        public DateTime time_sent { get; set; }
        public int response_code { get; set; }
        public string message { get; set; }
        public Data data { get; set; }
    }
}
