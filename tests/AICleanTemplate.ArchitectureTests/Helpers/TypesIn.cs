using NetArchTest.Rules;

namespace AICleanTemplate.ArchitectureTests.Helpers;

public static class TypesIn
{
    public static Types ApplicationLayer =>
       Types.InAssembly(LayerAssemblies.Application);

    public static Types InfrastructureLayer =>
       Types.InAssembly(LayerAssemblies.Infrastructure);

    public static Types CoreLayer =>
        Types.InAssembly(LayerAssemblies.Core);

    public static Types PresentationLayer =>
        Types.InAssembly(LayerAssemblies.Presentation);

    public static Types SharedKernel =>
        Types.InAssembly(LayerAssemblies.SharedKernel);
}

public static class TypesNotIn
{
    public static Types ApplicationLayer =>
        Types.InAssemblies([
            LayerAssemblies.Infrastructure,
            LayerAssemblies.Core,
            LayerAssemblies.Presentation,
            LayerAssemblies.SharedKernel
        ]);

    public static Types InfrastructureLayer =>
        Types.InAssemblies([
            LayerAssemblies.Application,
            LayerAssemblies.Core,
            LayerAssemblies.Presentation,
            LayerAssemblies.SharedKernel
        ]);


    public static Types CoreLayer =>
        Types.InAssemblies([
            LayerAssemblies.Application,
            LayerAssemblies.Infrastructure,
            LayerAssemblies.Presentation,
            LayerAssemblies.SharedKernel
        ]);

    public static Types PresentationLayer =>
        Types.InAssemblies([
            LayerAssemblies.Application,
            LayerAssemblies.Infrastructure,
            LayerAssemblies.Core,
            LayerAssemblies.SharedKernel
        ]);

    public static Types SharedKernel =>
        Types.InAssemblies([
            LayerAssemblies.Application,
            LayerAssemblies.Infrastructure,
            LayerAssemblies.Core,
            LayerAssemblies.Presentation
        ]);
}
