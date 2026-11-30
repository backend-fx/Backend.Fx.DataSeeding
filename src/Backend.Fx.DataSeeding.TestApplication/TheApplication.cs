using System;
using System.Collections.Generic;
using System.Reflection;
using Backend.Fx.Execution;
using Backend.Fx.Execution.Features;
using Backend.Fx.Execution.SimpleInjector;
using Backend.Fx.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace Backend.Fx.DataSeeding.TestApplication;

public sealed class TheApplication : BackendFxApplication
{
    private readonly List<Type> _invocations = new();

    public Type[] GetInvocations() => _invocations.ToArray();

    public TheApplication()
        : base(new SimpleInjectorCompositionRoot(), new DebugExceptionLogger())
    {
        CompositionRoot.Register(ServiceDescriptor.Singleton<IList<Type>>(_invocations));

        EnableFeature(new TestFeature());
    }

    private class TestFeature : IFeature
    {
        public void Enable(IBackendFxApplication application) { }

        public IEnumerable<Assembly> Assemblies => [typeof(TheApplication).Assembly];
    }
}
