using SkillBridge.Models;

namespace SkillBridge.Services;

public static class SkillExchangeStatusRules
{
    public static bool CanAccept(string receiverId, string currentUserId, RequestStatus status) =>
        receiverId == currentUserId && status == RequestStatus.Pending;

    public static bool CanReject(string receiverId, string currentUserId, RequestStatus status) =>
        receiverId == currentUserId && status == RequestStatus.Pending;

    public static bool CanCancel(string senderId, string currentUserId, RequestStatus status) =>
        senderId == currentUserId && status == RequestStatus.Pending;

    public static bool CanComplete(string senderId, string receiverId, string currentUserId, RequestStatus status) =>
        (senderId == currentUserId || receiverId == currentUserId) &&
        status == RequestStatus.Accepted;
}
