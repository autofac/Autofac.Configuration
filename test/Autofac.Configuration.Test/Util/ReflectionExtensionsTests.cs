// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Configuration.Util;

namespace Autofac.Configuration.Test.Util;

public class ReflectionExtensionsTests
{
    [Fact]
    public void TryGetDeclaringProperty_NonSetterParameter()
    {
        var valueParameter = typeof(HasProperty).GetMethod("NotSetter")!.GetParameters()[0];
        Assert.False(valueParameter.TryGetDeclaringProperty(out var actual));
        Assert.Null(actual);
    }

    [Fact]
    public void TryGetDeclaringProperty_SetterParameter()
    {
        var expected = typeof(HasProperty).GetProperty("Property");
        var setter = expected!.GetSetMethod();
        var valueParameter = setter!.GetParameters()[0];
        Assert.True(valueParameter.TryGetDeclaringProperty(out var actual));
        Assert.Equal(expected, actual);
    }

    [SuppressMessage("CA1812", "CA1812", Justification = "Class instantiated through configuration.")]
    private class HasProperty
    {
        public string NotSetter(string value)
        {
            return value;
        }

        public string Property { get; set; } = null!;
    }
}
