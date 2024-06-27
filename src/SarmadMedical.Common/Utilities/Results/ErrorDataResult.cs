using SarmadMedical.Common.Entities.Abstracts;
using SarmadMedical.Common.Utilities.Enums;

namespace SarmadMedical.Common.Utilities.Results
{
    public class ErrorDataResult<T> : DataResult<T> where T : class, IDto
    {
        public ErrorDataResult(T data, Messages messageId) : base(data, false, messageId)
        {

        }

        public ErrorDataResult(T data) : base(data, false)
        {

        }

        public ErrorDataResult(Messages messageId) : base(default, false, messageId)
        {

        }

        public ErrorDataResult() : base(default, false)
        {

        }
    }
}
