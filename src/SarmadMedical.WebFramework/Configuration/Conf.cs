using System.Reflection;
using SarmadMedical.Common.Entities.Abstracts;
using SarmadMedical.Common.Utilities.Settings;
using SarmadMedical.Data.Concretes.Context;
using SarmadMedical.Services.Concretes;
using SarmadMedical.WebFramework.Api;

namespace SarmadMedical.WebFramework.Configuration;

public static class Conf
{
    public static Assembly[] GetAllAssemblies()
    {
        var commonAssembly = typeof(Setting).Assembly;
        var entitiesAssembly = typeof(IEntity).Assembly;
        var coreEntitiesAssembly = typeof(IEntity).Assembly;
        var dataAssembly = typeof(AppDbContext).Assembly;
        var servicesAssembly = typeof(BaseService).Assembly;
        var frameworkAssembly = typeof(BaseController).Assembly;

        return new[] { commonAssembly, entitiesAssembly, coreEntitiesAssembly, dataAssembly, servicesAssembly, frameworkAssembly };
    }
}