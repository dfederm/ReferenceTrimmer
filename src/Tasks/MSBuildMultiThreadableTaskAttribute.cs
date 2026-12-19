namespace Microsoft.Build.Framework;

/// <summary>
/// Marks a task as safe to run in-process in MSBuild's multithreaded mode (<c>-mt</c>).
/// </summary>
/// <remarks>
/// MSBuild 18.6+ matches this attribute by namespace and name only, so defining it locally keeps the task loadable
/// on older MSBuild versions, which ignore it.
/// </remarks>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
internal sealed class MSBuildMultiThreadableTaskAttribute : Attribute
{
}
