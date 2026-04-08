using System;
using System.Collections.Generic;

namespace AKDEMIC.INDICATORS.Areas.Admin.Models.ScoreCardViewModels
{
    public class ScoreCardViewModel
    {
        public List<CardViewModel> Cards { get; set; }
    }
    public class CardViewModel
    {
        public Guid Id { get; set; }
        public decimal Value { get; set; }
        public bool Quantity { get; set; }
    }
}
