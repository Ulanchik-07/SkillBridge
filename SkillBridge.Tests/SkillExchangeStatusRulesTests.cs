using SkillBridge.Models;
using SkillBridge.Services;

namespace SkillBridge.Tests;

public class SkillExchangeStatusRulesTests
{
    [Fact]
    public void Only_receiver_can_accept_or_reject_pending_request()
    {
        Assert.True(SkillExchangeStatusRules.CanAccept("b", "b", RequestStatus.Pending));
        Assert.False(SkillExchangeStatusRules.CanAccept("b", "a", RequestStatus.Pending));
        Assert.True(SkillExchangeStatusRules.CanReject("b", "b", RequestStatus.Pending));
        Assert.False(SkillExchangeStatusRules.CanReject("b", "a", RequestStatus.Accepted));
    }

    [Fact]
    public void Only_sender_can_cancel_pending_request()
    {
        Assert.True(SkillExchangeStatusRules.CanCancel("a", "a", RequestStatus.Pending));
        Assert.False(SkillExchangeStatusRules.CanCancel("a", "b", RequestStatus.Pending));
        Assert.False(SkillExchangeStatusRules.CanCancel("a", "a", RequestStatus.Accepted));
    }

    [Fact]
    public void Only_participant_can_complete_accepted_exchange()
    {
        Assert.True(SkillExchangeStatusRules.CanComplete("a", "b", "a", RequestStatus.Accepted));
        Assert.True(SkillExchangeStatusRules.CanComplete("a", "b", "b", RequestStatus.Accepted));
        Assert.False(SkillExchangeStatusRules.CanComplete("a", "b", "c", RequestStatus.Accepted));
        Assert.False(SkillExchangeStatusRules.CanComplete("a", "b", "a", RequestStatus.Pending));
    }
}
