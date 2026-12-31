namespace LightProto.Tests;

[ProtoContract]
public partial class MultiPartialTestMessage
{
    [ProtoMember(1)]
    public int Part1 { get; set; }
}

partial class MultiPartialTestMessage
{
    [ProtoMember(2)]
    public string Part2 { get; set; } = "";
}

// The other part of this class lives in MultiPartialTest.OtherFile.cs.
[ProtoContract]
public partial class MultiFilePartialTestMessage
{
    [ProtoMember(1)]
    public List<int> Part1 { get; set; } = new();
}

public class MultiPartialTest
{
    [Test]
    public async Task MultiPartialClass_Should_SerializeAndDeserializeCorrectly()
    {
        var message = new MultiPartialTestMessage() { Part1 = 42, Part2 = "Hello, World!" };

#if NET7_0_OR_GREATER
        var cloned = Serializer.DeepClone(message);
#else
        var cloned = Serializer.DeepClone(message, MultiPartialTestMessage.ProtoReader, MultiPartialTestMessage.ProtoWriter);
#endif
        await Assert.That(cloned.Part1).IsEqualTo(message.Part1);
        await Assert.That(cloned.Part2).IsEqualTo(message.Part2);
    }

    [Test]
    public async Task MultiFilePartialClass_Should_SerializeAndDeserializeCorrectly()
    {
        var message = new MultiFilePartialTestMessage() { Part1 = [1, 2, 3], Part2 = ["a", "b"] };

#if NET7_0_OR_GREATER
        var cloned = Serializer.DeepClone(message);
#else
        var cloned = Serializer.DeepClone(message, MultiFilePartialTestMessage.ProtoReader, MultiFilePartialTestMessage.ProtoWriter);
#endif
        await Assert.That(cloned.Part1).IsEquivalentTo(message.Part1);
        await Assert.That(cloned.Part2).IsEquivalentTo(message.Part2);
    }
}
