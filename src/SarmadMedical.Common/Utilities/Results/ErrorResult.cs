using SarmadMedical.Common.Utilities.Enums;

namespace SarmadMedical.Common.Utilities.Results
{
    public class ErrorResult : Result
    {
        public ErrorResult(Messages messageId) : base(false, messageId)
        {

        }

        public ErrorResult() : base(false)
        {

        }
    }
}
