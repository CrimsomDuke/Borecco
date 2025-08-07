using Shared.Constants;
using Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Helpers
{
    public class GlobalHelper
    {
        public static int GetCorrespondentTimeLapse(RecommendationType type)
        {
            if(type == RecommendationType.Basic)
            {
                return NumericConstants.MINS_SINCE_LAST_BASIC_RECO;
            }
            else if(type == RecommendationType.Advanced)
            {
                return NumericConstants.MINS_SINCE_LAST_ADVANCED_RECO;
            }
            else if(type == RecommendationType.Complete)
            {
                return NumericConstants.MINS_SINCE_LAST_COMPLETE_RECO;
            }

            return NumericConstants.MINS_SINCE_LAST_BASIC_RECO;
        }
    }
}
