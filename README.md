# wsfu-calculator

Lightweight C# utility for calculating **Water Supply Fixture Units (WSFU)** per **Florida Building Code (FBC) Plumbing, Table AP103.3(2)**.

Part of the MEP Compliance toolkit developed by [BIM Lab Studio](https://www.bimlabstudio.com).

---

## What it does

Given a set of fixture counts for a residential unit, it returns the combined, cold-only, and hot-only WSFU values required for pipe sizing under FBC.

## Usage

```csharp
var fixtures = new FixtureCount
{
    WaterCloset   = 2,
    Lavatory      = 2,
    Shower        = 1,
    Bathtub       = 1,
    KitchenSink   = 1,
    Dishwasher    = 1,
    ClothesWasher = 1
    // HoseBibb defaults to 2 per FBC R306.4
};

WsfuResult result = WsfuCalculator.Calculate(fixtures);

Console.WriteLine($"Combined WSFU : {result.Combined}");
Console.WriteLine($"Cold WSFU     : {result.Cold}");
Console.WriteLine($"Hot WSFU      : {result.Hot}");
```

**Output:**
```
Combined WSFU : 14.6
Cold WSFU     : 11.2
Hot WSFU      : 8.4
```

## Fixture WSFU values (FBC Table AP103.3(2))

| Fixture        | Combined | Cold | Hot |
|----------------|----------|------|-----|
| Water Closet   | 2.2      | 2.2  | 0.0 |
| Lavatory       | 0.7      | 0.5  | 0.5 |
| Shower         | 1.4      | 1.0  | 1.0 |
| Bathtub        | 1.4      | 1.0  | 1.0 |
| Kitchen Sink   | 1.4      | 1.0  | 1.0 |
| Dishwasher     | 1.4      | 0.0  | 1.4 |
| Clothes Washer | 1.4      | 1.0  | 1.0 |
| Hose Bibb      | 2.5      | 2.5  | 0.0 |

> Hose Bibb defaults to 2 units per dwelling (FBC R306.4 minimum).

## Scope

This library calculates WSFU only. Pipe sizing, pressure loss, and full plumbing compliance verification are handled by the complete MEP Compliance plugin for Autodesk Revit.

For inquiries: karen.sanchez@bimlabstudio.com

## License

MIT © BIM Lab Studio
