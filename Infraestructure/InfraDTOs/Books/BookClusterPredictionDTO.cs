using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.InfraDTOs.BookRecommendation
{
    public class BookClusterPredictionDTO
    {
        [ColumnName("Features")]
        public float[] Features { get; set; } = Array.Empty<float>();
    }
}
