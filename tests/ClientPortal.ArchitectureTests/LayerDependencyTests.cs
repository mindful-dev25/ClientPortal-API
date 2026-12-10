using System.Reflection;
using ClientPortal.Application.Common.Exceptions;
using ClientPortal.Domain;

namespace ClientPortal.ArchitectureTests;

/// <summary>
/// The dependency rule (plan §5.1): Domain ← Application ← Infrastructure ← Api. Checked on the compiled
/// assemblies' references, which the compiler only records for types the code actually uses.
/// </summary>
public sealed class LayerDependencyTests
{
    private static readonly Assembly Domain = typeof(DomainAssembly).Assembly;
    private static readonly Assembly Application = typeof(ClientPortal.Application.DependencyInjection).Assembly;
    private static readonly Assembly Infrastructure = typeof(ClientPortal.Infrastructure.DependencyInjection).Assembly;
    private static readonly Assembly Api = typeof(Program).Assembly;

    /// <summary>Web, data-access and hosting frameworks that the inner layers must not know about.</summary>
    private static readonly string[] FrameworkPrefixes =
    {
        "Microsoft.AspNetCore",
        "Microsoft.EntityFrameworkCore",
        "Microsoft.Data.SqlClient",
        "System.Data.SqlClient",
        "Microsoft.Extensions.Http",
        "Microsoft.Extensions.Caching",
    };

    [Fact]
    public void Assembly_names_are_as_expected()
    {
        // The deploy runs ClientPortal-API.dll; the rules below rely on these names.
        Assert.Equal("ClientPortal.Domain", Domain.GetName().Name);
        Assert.Equal("ClientPortal.Application", Application.GetName().Name);
        Assert.Equal("ClientPortal.Infrastructure", Infrastructure.GetName().Name);
        Assert.Equal("ClientPortal-API", Api.GetName().Name);
    }

    [Fact]
    public void Domain_depends_on_nothing_in_the_solution_and_no_frameworks()
    {
        var references = ReferenceNames(Domain);

        Assert.DoesNotContain(references, name => name.StartsWith("ClientPortal", StringComparison.Ordinal));
        AssertNoFrameworks(references);
    }

    [Fact]
    public void Application_depends_only_on_Domain()
    {
        var references = ReferenceNames(Application);

        Assert.DoesNotContain(Infrastructure.GetName().Name!, references);
        Assert.DoesNotContain(Api.GetName().Name!, references);
        AssertNoFrameworks(references);
    }

    [Fact]
    public void Infrastructure_does_not_depend_on_Api()
    {
        Assert.DoesNotContain(Api.GetName().Name!, ReferenceNames(Infrastructure));
    }

    [Theory]
    [InlineData("ClientPortal.Domain")]
    [InlineData("ClientPortal.Application")]
    [InlineData("ClientPortal.Infrastructure")]
    public void Types_live_under_their_assemblys_namespace(string assemblyName)
    {
        var assembly = new[] { Domain, Application, Infrastructure }.Single(a => a.GetName().Name == assemblyName);

        var misplaced = assembly.GetTypes()
            .Where(t => !IsCompilerGenerated(t))
            .Where(t => t.Namespace is null || !(t.Namespace == assemblyName || t.Namespace.StartsWith(assemblyName + ".", StringComparison.Ordinal)))
            .Select(t => t.FullName)
            .ToList();

        Assert.Empty(misplaced);
    }

    [Fact]
    public void Application_exceptions_derive_from_AppException()
    {
        // ApiExceptionHandler returns AppException messages to callers and maps each subclass to a status.
        var exceptions = Application.GetTypes()
            .Where(t => typeof(Exception).IsAssignableFrom(t) && !t.IsAbstract)
            .ToList();

        Assert.NotEmpty(exceptions);
        Assert.All(exceptions, t => Assert.True(typeof(AppException).IsAssignableFrom(t), $"{t.FullName} must derive from AppException."));
    }

    [Fact]
    public void Migrated_controllers_depend_only_on_Application()
    {
        // Phase 4: controllers in ClientPortal.Api.Controllers are thin and use Application services only,
        // never Infrastructure or the legacy ClientPortal_API code.
        var controllers = Api.GetTypes()
            .Where(t => t.Namespace == "ClientPortal.Api.Controllers" && t.Name.EndsWith("Controller", StringComparison.Ordinal))
            .ToList();

        Assert.NotEmpty(controllers);

        foreach (var controller in controllers)
        {
            var dependencies = controller.GetConstructors().SelectMany(c => c.GetParameters()).Select(p => p.ParameterType).ToList();

            Assert.All(dependencies, type =>
            {
                Assert.NotEqual(Infrastructure, type.Assembly);
                Assert.False(type.Namespace?.StartsWith("ClientPortal_API", StringComparison.Ordinal) == true,
                    $"{controller.Name} depends on legacy type {type.FullName}.");
            });
        }
    }

    [Fact]
    public void Repositories_are_internal()
    {
        // Callers use the Application interfaces through DI, never the SQL implementations.
        var publicClasses = Infrastructure.GetTypes()
            .Where(t => t.IsPublic && t.IsClass && !t.IsAbstract)
            .Where(t => t.Namespace?.EndsWith(".Repositories", StringComparison.Ordinal) == true)
            .Select(t => t.FullName)
            .ToList();

        Assert.Empty(publicClasses);
    }

    private static List<string> ReferenceNames(Assembly assembly) =>
        assembly.GetReferencedAssemblies().Select(a => a.Name!).ToList();

    private static void AssertNoFrameworks(IEnumerable<string> references)
    {
        var forbidden = references.Where(name => FrameworkPrefixes.Any(prefix => name.StartsWith(prefix, StringComparison.Ordinal))).ToList();
        Assert.Empty(forbidden);
    }

    private static bool IsCompilerGenerated(Type type) =>
        type.Name.StartsWith('<') || type.FullName?.Contains("<>", StringComparison.Ordinal) == true ||
        type.Namespace?.StartsWith("Microsoft.CodeAnalysis", StringComparison.Ordinal) == true ||
        type.Namespace?.StartsWith("System.Runtime.CompilerServices", StringComparison.Ordinal) == true;
}
