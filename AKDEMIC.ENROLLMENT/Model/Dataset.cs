using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Model
{
    public class Dataset
    {
        public string Label { get; set; }
        public List<int> Data { get; set; } = new List<int>();
    }
}
