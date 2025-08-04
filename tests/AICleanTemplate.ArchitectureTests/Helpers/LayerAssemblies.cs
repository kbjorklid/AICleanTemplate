using System.Reflection;
using AICleanTemplate.Application;

namespace AICleanTemplate.ArchitectureTests.Helpers;

public static class LayerAssemblies
{
    public static Assembly Application => typeof(ServiceCollectionExtensions).Assembly;
    public static Assembly Core => typeof(Core.AssemblyReference).Assembly;
    public static Assembly Infrastructure => typeof(Infrastructure.ServiceCollectionExtensions).Assembly;
    public static Assembly Presentation => typeof(Presentation.ServiceCollectionExtensions).Assembly;
    public static Assembly SharedKernel => typeof(SharedKernel.AssemblyReference).Assembly;
}
