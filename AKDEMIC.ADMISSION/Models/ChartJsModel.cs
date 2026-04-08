using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.Models
{
    public class ChartJsModel
    {
        public List<string> Labels { get; set; } = new List<string>();
        public List<Dataset> Datasets { get; set; } = new List<Dataset>();
    }
}
