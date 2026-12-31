# 3d-unity-business

What every simulator of a business counts with. Plain C#, without Unity, so it also runs in a test or in another thread.

### Install

In Unity open Window > Package Manager > + > Add package from git URL and enter the URL with the version tag:

```text
https://github.com/IT-Kamianets/3d-unity-business.git#v<version>
```

or add it to `Packages/manifest.json` of the game (pin a tag, never a branch):

```json
{
  "dependencies": {
    "com.itkamianets.3d-unity-business": "https://github.com/IT-Kamianets/3d-unity-business.git#v0.1.0"
  }
}
```

The versions are listed on the [releases page](https://github.com/IT-Kamianets/3d-unity-business/releases) with their changelog. Unity needs 6000.7 or newer.

### Logic

- `BusinessClock`: the time of a business as data: `new BusinessClock(8, 12, 30, 2)` opens at 8 for 12 hours, its night passes in 30 ticks and it has two shifts. `new BusinessClock(0, 24, 0, 3)` never closes and has three. Time is counted in ticks, and everything else is worked out from them.
- `BusinessCalendar`: day 1 of a business is a real date. Weekdays, months, Easter in Ukraine.
- `WeekPlan`: who works in which shift of the week, one bit for each.
- `Taxes2026`: what a sole trader pays in Ukraine, with the sources.

### Status

Used by Coffee Shop Business Simulator.
