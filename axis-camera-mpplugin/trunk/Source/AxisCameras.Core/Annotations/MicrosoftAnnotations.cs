using System;
using System.Runtime;

// ReSharper disable once CheckNamespace
namespace System.Diagnostics.CodeAnalysis
{
    /// <summary>
    /// Attribute telling the Visual Studio Code Analyzer that the specified parameter cannot be
    /// null.
    /// </summary>
    internal sealed class ValidatedNotNullAttribute : Attribute
    {
    }
}

internal sealed class __DynamicallyInvokableAttribute : Attribute
{
    [TargetedPatchingOptOut("Performance critical to inline this type of method across NGen image boundaries")]
    public __DynamicallyInvokableAttribute()
    {
    }
}
