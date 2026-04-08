// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.ViewModels.UserSuggestionViewModels
{
    public class UserSuggestionViewModel
    {
        [StringLength(300)]
        public string Title { get; set; }

        [StringLength(900)]
        public string Description { get; set; }
    }

    public class UserSuggestionEditViewModel : UserSuggestionViewModel
    {
        public Guid Id { get; set; }
    }
}
