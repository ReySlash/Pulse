using Xunit;

namespace api.tests;

[CollectionDefinition("Running database")]
public sealed class RunningDatabaseCollection : ICollectionFixture<RunningDatabaseApiFactory>
{
}
