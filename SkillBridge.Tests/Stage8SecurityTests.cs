using SkillBridge.Services;

namespace SkillBridge.Tests;

public class Stage8SecurityTests
{
    [Theory]
    [InlineData("", false)]
    [InlineData(" ", false)]
    [InlineData("Привет", true)]
    [InlineData("x", true)]
    public void Message_text_validation(string text, bool expected)
    {
        Assert.Equal(expected, MessagePolicy.IsValidText(text));
    }

    [Fact]
    public void Pair_key_is_stable_for_both_directions()
    {
        Assert.Equal(MessagePolicy.PairKey("a", "b"), MessagePolicy.PairKey("b", "a"));
    }

    [Fact]
    public void Access_is_limited_to_participants()
    {
        Assert.True(MessagePolicy.CanAccessConversation(["a", "b"], "b"));
        Assert.False(MessagePolicy.CanAccessConversation(["a", "b"], "c"));
    }

    [Fact]
    public void Blocking_in_any_direction_is_detected()
    {
        Assert.True(MessagePolicy.IsBlocked([("a", "b")], "b", "a"));
        Assert.False(MessagePolicy.IsBlocked([("a", "b")], "a", "c"));
    }

    [Fact]
    public void Rate_limit_blocks_fifth_or_more_messages()
    {
        Assert.False(MessagePolicy.IsRateLimited(4));
        Assert.True(MessagePolicy.IsRateLimited(5));
    }
}
