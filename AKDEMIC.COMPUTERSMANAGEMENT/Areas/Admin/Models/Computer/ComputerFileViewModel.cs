using Microsoft.AspNetCore.Http;
using System;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.Computer
{
    public class ComputerFileViewModel
    {
        public Guid? Id { get; set; }
        public byte? ToDo { get; set; }
        public FormFileWrapper File { get; set; }
    }

    public class FormFileWrapper
    {
        public IFormFile FileWrapper { get; set; }

    }
}
