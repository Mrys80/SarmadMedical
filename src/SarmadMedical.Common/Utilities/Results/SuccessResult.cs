using SarmadMedical.Common.Utilities.Enums;

namespace SarmadMedical.Common.Utilities.Results
{
    public class SuccessResult : Result
    {
        public SuccessResult(Messages messageId) : base(true, messageId)
        {

        }

        public SuccessResult() : base(true)
        {

        }
    }
}
