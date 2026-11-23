# QueueApp

A small console application for booking appointments at a service office with two clerks.

## Run
Open `QueueApp.sln` in Visual Studio and press F5.

## Tests
Open Test Explorer and run all tests (Ctrl+R, A), or from a terminal:

```
dotnet test
```

## Rules
- The office is open 08:00–16:00. Appointments are 20 minutes long and start every 20 minutes (08:00, 08:20, ...). An appointment must end by 16:00, so the last one starts at 15:40.
- There are two clerks. Each clerk has their own appointments: the same time can be booked once with clerk 1 and once with clerk 2.
- A client can hold at most 2 future appointments. Appointments whose time has already passed do not count.
- Booking a taken slot adds the client to that slot's waiting list (up to 5 people). When the appointment is cancelled, the first person on the waiting list gets the slot.
- Cancelling at least 24 hours before the appointment is free. Cancelling less than 24 hours before costs 30 NIS. An appointment cannot be cancelled once its time has arrived.
- Times are entered as HH:MM. Days are numbered 1, 2, 3, ... Use option 1 to set the current day and time.
