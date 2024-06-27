using Microsoft.EntityFrameworkCore;
using SarmadMedical.Common.Entities.Abstracts;
using SarmadMedical.Data.Concretes.Context;

namespace SarmadMedical.Data.Abstracts;

public interface IViewRepository<TView> where TView : class, ITableView
{
    AppDbContext DbContext { get; init; }
    DbSet<TView> Entities { get; }
    IQueryable<TView> View { get; }
    IQueryable<TView> ViewNoTracking { get; }
}