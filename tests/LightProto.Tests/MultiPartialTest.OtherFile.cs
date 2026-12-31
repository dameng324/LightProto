namespace LightProto.Tests;

// Both parts declare a member with an initializer, so whichever file the compiler sees first,
// the generator has to read an initializer that lives in the other syntax tree.
partial class MultiFilePartialTestMessage
{
    [ProtoMember(2)]
    public List<string> Part2 { get; set; } = new();
}
