using System;

namespace AKDEMIC.LAURASSIA.ViewModels.Unit
{
    public class CredentialViewModel
    {
        public Guid? Id { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ZoomUserId { get; set; }
        public byte Integration { get; set; }
    }
}
