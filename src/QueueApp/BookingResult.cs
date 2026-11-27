namespace QueueApp;

public class BookingResult
{
    public const int Booked = 1;
    public const int AddedToWaitingList = 2;
    public const int InvalidSlot = 3;
    public const int LimitReached = 4;
    public const int WaitingListFull = 5;
    public const int UnknownClient = 6;
}
