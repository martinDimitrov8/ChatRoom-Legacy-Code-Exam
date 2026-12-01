namespace ChatRoom.Services.Models.ChatRoom
{
    public enum MembershipChangeResult
    {
        Success,
        RoomNotFound,
        UserNotFound,
        Forbidden,
        AlreadyMember,
        NotMember
    }
}
