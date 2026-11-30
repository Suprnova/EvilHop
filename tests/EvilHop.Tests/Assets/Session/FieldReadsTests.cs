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
}
