using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.Models
{
    public class Dataset
    {
        public string Label { get; set; }
        public List<int> Data { get; set; } = new List<int>();
    }

    public class DatasetHighChartPie
    {
        public string Name { get; set; }
        public decimal Y { get; set; }
    }


}
