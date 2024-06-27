using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Common.Utilities.Results
{
    public interface IDataResult<out T> : IResult where T : class, IDto
    {
        T Data { get; }
    }
}
