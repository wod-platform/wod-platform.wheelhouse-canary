using WheelhouseCanary.Api.Configurations;
using WoD.Sdk.Beta.Be.Meta;

// Answer a verb, or build, configure and serve the host. `migrate` and `config check` are the be sdk's own: each runs
// on the built host and exits with its code before any startup work runs.
return await ServiceHost.RunAsync(args, builder => builder.Configure(), app => app.ConfigureAsync());

public partial class Program;
