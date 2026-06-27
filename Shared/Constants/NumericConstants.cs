namespace Shared.Constants
{
    public class NumericConstants
    {
        //Default values
        public static int DEFAULT_PAGE_SIZE = 10;
        public static float DEFAULT_ERROR_MARGIN = 0.04f;
        public static int DEFAULT_MAX_BOOKS = 50;

        //Time thresholds in minutes
        public static int MINS_SINCE_LAST_BASIC_RECO = 1;
        public static int MINS_SINCE_LAST_ADVANCED_RECO = 5;
        public static int MINS_SINCE_LAST_COMPLETE_RECO = 30;

        //PREDETERMINED values
        public static int NUM_RECENT_REVIEWS = 10;

        public static int POINTS_PER_REVIEW = 10;
        public static int POINTS_PER_RECOMMENDATION_REQUEST_BASIC = 50;
        public static int POINTS_PER_RECOMMENDATION_REQUEST_ADVANCED = 75;
        public static int POINTS_PER_RECOMMENDATION_REQUEST_COMPLETE = 100;
    }
}
