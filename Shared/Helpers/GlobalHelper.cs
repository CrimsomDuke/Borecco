using Shared.Constants;
using Shared.Enums;

namespace Shared.Helpers
{
    public class GlobalHelper
    {
        public static int GetCorrespondentTimeLapse(RecommendationType type)
        {
            if (type == RecommendationType.Basic)
            {
                return NumericConstants.MINS_SINCE_LAST_BASIC_RECO;
            }
            else if (type == RecommendationType.Advanced)
            {
                return NumericConstants.MINS_SINCE_LAST_ADVANCED_RECO;
            }
            else if (type == RecommendationType.Complete)
            {
                return NumericConstants.MINS_SINCE_LAST_COMPLETE_RECO;
            }

            return NumericConstants.MINS_SINCE_LAST_BASIC_RECO;
        }

        public static int GetRequiredScoreForRecommendation(RecommendationType type)
        {
            if (type == RecommendationType.Basic)
            {
                return NumericConstants.POINTS_PER_RECOMMENDATION_REQUEST_BASIC;
            }
            else if (type == RecommendationType.Advanced)
            {
                return NumericConstants.POINTS_PER_RECOMMENDATION_REQUEST_ADVANCED;
            }
            else if (type == RecommendationType.Complete)
            {
                return NumericConstants.POINTS_PER_RECOMMENDATION_REQUEST_COMPLETE;
            }
            return NumericConstants.POINTS_PER_RECOMMENDATION_REQUEST_BASIC;
        }
    }
}
