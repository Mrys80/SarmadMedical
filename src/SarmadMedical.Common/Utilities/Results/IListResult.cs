using SarmadMedical.Common.Entities.Abstracts;

namespace SarmadMedical.Common.Utilities.Results
{
    public interface IListResult<out T> : IResult where T : class?, IEnumerable<IDto>?
    {
        T Data { get; }
    }
}
