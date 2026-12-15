using EvilHop.Assets.Serialization;

namespace EvilHop.Tests.Assets;

public class FieldReadsTests
{
    [Theory]
    [InlineData("v => asset.Seconds = v", "Seconds")]
    [InlineData("v => asset.Physical.Loop = v", "Physical.Loop")]
    [InlineData("v => motion.PaddleFlags = (PaddleBehavior)v", "PaddleFlags")]
    [InlineData("v => evt.Enabled = v != 0", "Enabled")]
    public void SetterPath_LambdaAssigningAMember_IsTheMembersPath(string setter, string path) =>
        Assert.Equal(path, FieldReads.SetterPath(setter));

    [Theory]
    [InlineData("setSeconds")]
    [InlineData("v => seconds = v")]
    [InlineData("v => { asset.Seconds = v; }")]
    [InlineData("v => value._exitCount = v")]
    public void SetterPath_NotALambdaAssigningAMember_ThrowsArgumentException(string setter) =>
        Assert.Throws<ArgumentException>(() => FieldReads.SetterPath(setter));

    // A setter that throws isn't kept as parsed, so it can't pass the second time.
    [Theory]
    [InlineData("v => seconds = v")]
    [InlineData("v => value._exitCount = v")]
    public void SetterPath_NotALambdaAssigningAMemberAgain_ThrowsAgain(string setter)
    {
        Assert.Throws<ArgumentException>(() => FieldReads.SetterPath(setter));

        Assert.Throws<ArgumentException>(() => FieldReads.SetterPath(setter));
    }

    // A map built reads every setter again for every field, so each is parsed once.
    [Theory]
    [InlineData("v => asset.Physical.Loop = v")]
    [InlineData("v => evt.Enabled = v != 0")]
    public void SetterPath_SetterSeenBefore_AllocatesNothing(string setter)
    {
        FieldReads.SetterPath(setter);

        Assert.Equal(0, Allocations.Of(() => FieldReads.SetterPath(setter)));
    }
}
