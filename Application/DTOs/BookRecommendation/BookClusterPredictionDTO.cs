using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.BookRecommendation
{
    public class BookClusterPredictionDTO
    {
        [ColumnName("PredictedLabel")]
        public uint ClusterId { get; set; }
        [ColumnName("Score")]
        public float[] Score { get; set; } = Array.Empty<float>();
        [ColumnName("Features")]
        public float[] Features { get; set; } = Array.Empty<float>();
    }
}
