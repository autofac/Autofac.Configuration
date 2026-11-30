// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Configuration.Core;
using Microsoft.Extensions.Configuration;

namespace Autofac.Configuration.Test.Core;

public class ComponentRegistrarTests
{
    [SuppressMessage("CA1812", "CA1812", Justification = "Class instantiated through configuration.")]
    private class ComponentConsumer : BaseComponentConsumer
    {
        public ITestComponent Component { get; set; } = null!;
    }

    private class BaseComponentConsumer
    {
        // Issue #2 - Ensure properties in base classes can be set by config.
        public string Message { get; set; } = null!;
    }

    private interface ITestComponent
    {
    }

    [SuppressMessage("CA1812", "CA1812", Justification = "Class instantiated through configuration.")]
    private class SimpleComponent : BaseComponent, ITestComponent
    {
        public SimpleComponent()
        {
        }

        public SimpleComponent(double input)
        {
            Input = input;
        }

        public bool ABool
        {
            get; set;
        }

        public double Input
        {
            get; set;
        }
    }

    private class BaseComponent
    {
        // Issue #2 - Ensure properties in base classes can be set by config.
        public string Message { get; set; } = null!;
    }

    [Fact]
    public void RegisterConfiguredComponents_ComponentsMissingName()
    {
        var builder = EmbeddedConfiguration.ConfigureContainerWithXml("ComponentRegistrar_ComponentsMissingName.xml");
        var exception = Assert.Throws<InvalidOperationException>(() => builder.Build());
        Assert.Equal("The 'components' collection should be ordinal (like an array) with items that have numeric names to indicate the index in the collection. 'components' didn't have a numeric name so couldn't be parsed. Check https://autofac.readthedocs.io/en/latest/configuration/xml.html for configuration examples.", exception.Message);
    }

    [Fact]
    public void RegisterConfiguredComponents_MetadataMissingName()
    {
        var builder = EmbeddedConfiguration.ConfigureContainerWithXml("ComponentRegistrar_MetadataMissingName.xml");
        var exception = Assert.Throws<InvalidOperationException>(() => builder.Build());
        Assert.Equal("The 'metadata' collection should be ordinal (like an array) with items that have numeric names to indicate the index in the collection. 'components:0:metadata' didn't have a numeric name so couldn't be parsed. Check https://autofac.readthedocs.io/en/latest/configuration/xml.html for configuration examples.", exception.Message);
    }

    [Fact]
    public void RegisterConfiguredComponents_NullConfiguration()
    {
        var registrar = new ComponentRegistrar();
        var builder = new ContainerBuilder();
        Assert.Throws<ArgumentNullException>(() => registrar.RegisterConfiguredComponents(builder, null!));
    }

    [Fact]
    public void RegisterConfiguredComponents_NullContainerBuilder()
    {
        var registrar = new ComponentRegistrar();
        var config = new ConfigurationBuilder().Build();
        Assert.Throws<ArgumentNullException>(() => registrar.RegisterConfiguredComponents(null!, config));
    }

    [Fact]
    public void RegisterConfiguredComponents_ServicesMissingName()
    {
        var builder = EmbeddedConfiguration.ConfigureContainerWithXml("ComponentRegistrar_ServicesMissingName.xml");
        var exception = Assert.Throws<InvalidOperationException>(() => builder.Build());
        Assert.Equal("The 'services' collection should be ordinal (like an array) with items that have numeric names to indicate the index in the collection. 'components:0:services' didn't have a numeric name so couldn't be parsed. Check https://autofac.readthedocs.io/en/latest/configuration/xml.html for configuration examples.", exception.Message);
    }
}
