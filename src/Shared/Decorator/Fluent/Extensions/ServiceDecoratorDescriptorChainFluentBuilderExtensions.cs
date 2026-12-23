using TabAmp.Shared.Decorator.Core.DescriptorChain;
using TabAmp.Shared.Decorator.Fluent.Descriptor;

namespace TabAmp.Shared.Decorator.Fluent.Extensions;

public static class ServiceDecoratorDescriptorChainFluentBuilderExtensions
{
    extension<TService, TImplementation>(ServiceDecoratorDescriptorChainFluentBuilder<TService, TImplementation> builder)
        where TService : class
        where TImplementation : class, TService
    {
        public bool IsDisposableContainerAllowed => builder.IsDisposableContainerAllowed;

        public bool UsePreRegistrationValidation => builder.UsePreRegistrationValidation;

        public bool IsEmpty => builder.IsEmpty;

        public bool UseStandaloneImplementationService => builder.UseStandaloneImplementationService;

        public ServiceDecoratorDescriptorChainFluentBuilder<TService, TImplementation> With(
            ServiceDecoratorDescriptor<TService>? descriptor) => builder.With(descriptor);

        public ServiceDecoratorDescriptorChainFluentBuilder<TService, TImplementation> AllowDisposableContainer(
            bool shouldAllow = true) => shouldAllow ? builder.AllowDisposableContainer() : builder;

        public ServiceDecoratorDescriptorChainFluentBuilder<TService, TImplementation> SkipPreRegistrationValidation(
            bool shouldSkip = true) => shouldSkip ? builder.SkipPreRegistrationValidation() : builder;

        public ServiceDecoratorDescriptorChain<TService, TImplementation> BuildDescriptorChain() => builder.BuildDescriptorChain();
    }
}
