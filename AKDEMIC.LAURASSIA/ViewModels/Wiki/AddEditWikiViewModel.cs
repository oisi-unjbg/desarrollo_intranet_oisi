using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.LAURASSIA.ViewModels.Wiki
{
    public class AddEditWikiViewModel
    {
        public Guid? Id { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public String Title { get; set; }

        [MaxLength(200, ErrorMessage = "FieldMaxLength")]
        public String Description { get; set; }

        public String Text { get; set; }

        public String Plain_Text { get; set; }

        public DateTime Date_Create { get; set; }

        public Boolean State { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public Guid SectionId { get; set; }

        public String UserId { get; set; }

        public Boolean IsOwner { get; set; }

        public Boolean isEditable { get; set; }
    }
}
