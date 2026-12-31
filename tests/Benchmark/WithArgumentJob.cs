using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Jobs;

namespace Benchmark;

public class WithArgumentJob : ManualConfig
{
    internal const string BaselineVersion = "1.4.1";

    public WithArgumentJob()
    {
        var job = Job.Default.WithRuntime(CoreRuntime.Core10_0).WithWarmupCount(3).WithIterationCount(10);

        AddJob(
            job.WithId($"LightProto-{BaselineVersion}")
                .WithArguments([new MsBuildArgument($"/p:LightProtoBenchmarkVersion={BaselineVersion}")])
                .WithEnvironmentVariable("LIGHTPROTO_BENCHMARK_REFERENCE", BaselineVersion)
                .AsBaseline()
        );
        AddJob(
            job.WithId("ProjectReference")
                .WithArguments([new MsBuildArgument("/p:LightProtoBenchmarkVersion=ProjectReference")])
                .WithEnvironmentVariable("LIGHTPROTO_BENCHMARK_REFERENCE", "ProjectReference")
        );
    }
}
