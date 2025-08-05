using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Utils.Helpers
{
    public class MathHelper
    {

        //Yamane's Formula help for calculating a good sample size based on the population size and margin of error
        public static int YamanesFormula(int n, float e)
        {
            return (int)(n / (1 + (n * Math.Pow(e, 2))));
        }

        //Cosine Similarity calculation between two vectors
        public static float CosineSimilarity(float[] vectorA, float[] vectorB)
        {
            float dotProduct = 0f;
            float magnitudeA = 0f;
            float magnitudeB = 0f;

            for (int i = 0; i < vectorA.Length; i++)
            {
                dotProduct += vectorA[i] * vectorB[i];
                magnitudeA += vectorA[i] * vectorA[i];
                magnitudeB += vectorB[i] * vectorB[i];
            }

            if (magnitudeA == 0 || magnitudeB == 0)
            {
                return 0f;
            }

            return dotProduct / (float)(Math.Sqrt(magnitudeA) * Math.Sqrt(magnitudeB));
        }

    }
}
