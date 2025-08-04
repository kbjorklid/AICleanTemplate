using NetArchTest.Rules;

namespace AICleanTemplate.ArchitectureTests.Helpers;
public static class ArchitectureTestExtensions
{

    public static ConditionList ResideInApplicationLayer(this Conditions conditions)
    {
        return conditions.ResideInAtLeastOneNamespace(GetNamespaces(TypesIn.ApplicationLayer));
    }

    public static PredicateList ResideInApplicationLayer(this Predicates predicates)
    {
        return predicates.ResideInAtLeastOneNamespace(GetNamespaces(TypesIn.ApplicationLayer));
    }


    public static PredicateList ResideInInfrastructureLayer(this Predicates predicates)
    {
        return predicates.ResideInAtLeastOneNamespace(GetNamespaces(TypesIn.InfrastructureLayer));
    }

    public static ConditionList ResideInInfrastructureLayer(this Conditions conditions)
    {
        return conditions.ResideInAtLeastOneNamespace(GetNamespaces(TypesIn.InfrastructureLayer));
    }

    public static PredicateList ResideInCoreLayer(this Predicates predicates)
    {
        return predicates.ResideInAtLeastOneNamespace(GetNamespaces(TypesIn.CoreLayer));
    }

    public static ConditionList ResideInCoreLayer(this Conditions conditions)
    {
        return conditions.ResideInAtLeastOneNamespace(GetNamespaces(TypesIn.CoreLayer));
    }

    public static PredicateList ResideInPresentationLayer(this Predicates predicates)
    {
        return predicates.ResideInAtLeastOneNamespace(GetNamespaces(TypesIn.PresentationLayer));
    }

    public static ConditionList ResideInPresentationLayer(this Conditions conditions)
    {
        return conditions.ResideInAtLeastOneNamespace(GetNamespaces(TypesIn.PresentationLayer));
    }

    public static ConditionList HaveDependencyOnApplicationLayer(this Conditions conditions)
    {
        return conditions.HaveDependencyOnAny(GetNamespaces(TypesIn.ApplicationLayer));
    }

    public static ConditionList HaveDependencyOnInfrastructureLayer(this Conditions conditions)
    {
        return conditions.HaveDependencyOnAny(GetNamespaces(TypesIn.InfrastructureLayer));
    }

    public static ConditionList HaveDependencyOnPresentationLayer(this Conditions conditions)
    {
        return conditions.HaveDependencyOnAny(GetNamespaces(TypesIn.PresentationLayer));
    }

    public static ConditionList HaveDependencyOnCoreLayer(this Conditions conditions)
    {
        return conditions.HaveDependencyOnAny(GetNamespaces(TypesIn.CoreLayer));
    }

    public static PredicateList ResideInAtLeastOneNamespace(this Predicates predicates, string[] namespaces)
    {
        Predicates p = predicates;
        PredicateList predicateList = p.ResideInNamespace(namespaces[0]);
        for (int i = 1; i < namespaces.Length; i++)
        {
            p = predicateList.Or();
            predicateList = p.ResideInNamespace(namespaces[i]);
        }

        return predicateList;
    }

    public static ConditionList ResideInAtLeastOneNamespace(this Conditions conditions, string[] namespaces)
    {
        Conditions c = conditions;
        ConditionList conditionList = c.ResideInNamespace(namespaces[0]);
        for (int i = 1; i < namespaces.Length; i++)
        {
            c = conditionList.Or();
            conditionList = c.ResideInNamespace(namespaces[i]);
        }

        return conditionList;
    }

    public static ConditionList HaveConcreteClassesWithNameEndingWith(this Conditions conditions, string nameSuffix)
    {
        return conditions.HaveNameEndingWith(nameSuffix)
            .And()
            .BeClasses()
            .And()
            .NotBeAbstract();
    }

    public static ConditionList HaveClassesWithNameEndingWith(this Conditions conditions, string nameSuffix)
    {
        return conditions.HaveNameEndingWith(nameSuffix)
            .And()
            .BeClasses();
    }

    public static ConditionList HaveInterfacesWithNameEndingWith(this Conditions conditions, string nameSuffix)
    {
        return conditions.HaveNameEndingWith(nameSuffix)
            .And()
            .BeInterfaces();
    }

    private static string[] GetNamespaces(Types types)
    {
        return types.GetTypes()
            .Select(t => t.Namespace)
            .Distinct()
            .Where(n => n != null)
            .Select(n => n!)
            .ToArray();
    }
}
