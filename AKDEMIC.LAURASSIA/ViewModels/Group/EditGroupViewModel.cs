using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.LAURASSIA.ViewModels.Group
{
    public class EditGroupViewModel
    {
        public Guid? GroupId { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MinLength(1, ErrorMessage = "FieldMinLength")]
        [MaxLength(120, ErrorMessage = "FieldMaxLength")]
        public String Name { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MinLength(1, ErrorMessage = "FieldMinLength")]
        [MaxLength(200, ErrorMessage = "FieldMaxLength")]
        public String Description { get; set; }

        public Boolean State { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public Guid SectionId { get; set; }

        public List<String> Users { get; set; }

        public IEnumerable<ListUserModel> ListUsers { get; set; }

    }

    public class ListUserModel
    {
        public String id { get; set; }
        public String text { get; set; }
        public Boolean selected { get; set; }
    }
}