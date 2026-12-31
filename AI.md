# AI.md: 3d-unity-business (for coding agents)

`com.itkamianets.3d-unity-business`: namespace and assembly `ITKamianets.Engine.Business`, no Unity and no other package in it. Unity 6000.7.

| File | Public API |
| --- | --- |
| `Runtime/BusinessClock.cs` | `BusinessClock(openingHour, openHours, nightTicks, shifts, hourTicks = 60)`: `DayTicks`, `OpenTicks`, `ShiftTicks`, `DayAt`, `TickOfDay`, `IsNight`, `HoursAt`, `HourIndex`, `ShiftAt`, `TickOn`, `Closes`; static `Passed` |
| `Runtime/BusinessCalendar.cs` | `BusinessCalendar`: `NumberOf`, `DateOf`, `Written`, `WeekdayOf`, `MonthNumber`, `EasterOf` |
| `Runtime/WeekPlan.cs` | `WeekPlan`: `Works`, `With`, `Shifts` |
| `Runtime/Taxes2026.cs` | the rates of 2026 and the limits |

## Usage rules

- A tick is one real second while the game is open. Save the tick, never the clock.
- The result must not depend on how time was cut into pieces: a night away gives what the same night with the game open gives.
- Taxes change every January: add a new class with the new numbers and their sources.

## Traps

- Close a day when `Closes(tick)` says so, before the tick is raised. After it `DayAt` is already the next day in a business that never closes, and the evening accounts would belong to the wrong day.
- Never change the numbers of a clock of a published game: `DayAt` of every save would change.
- The night belongs to the last shift.
