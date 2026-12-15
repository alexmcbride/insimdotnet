# InSim.NET for .NET 8

InSim.NET is a .NET InSim library for the online racing simulator [Live for Speed](https://www.lfs.net/). It allows you to connect to the game and share packets of data. These packets can be used to control Live for Speed, send commands, handle requests and receive car telemetry data.

## Versions

There are two versions of the library, one per branch and NuGet package:

| Branch | Target | NuGet package | API style |
|---|---|---|---|
| [`master`](https://github.com/alexmcbride/insimdotnet/tree/master) | .NET Framework 4.8 | [`InSimDotNet`](https://www.nuget.org/packages/InSimDotNet) | `InSim` class, `Bind<T>()` handlers, sync and async methods |
| `net6` (this branch) | .NET 8 | [`InSimDotNet.NET`](https://www.nuget.org/packages/InSimDotNet.NET) | `InSimClient` class, C# events, async methods |

This documentation is for the **.NET 8** version. Both versions require **LFS 0.8C or later** (InSim version 10).

> The [wiki](https://github.com/alexmcbride/insimdotnet/wiki) and older examples you may find online use the .NET Framework API (`InSim`, `Bind<T>()`, `Initialize()`, `Send()`). In this version use `InSimClient`, its events, `InitializeAsync()` and `SendAsync()` instead, as shown below.

---

## Installation

```powershell
dotnet add package InSimDotNet.NET
```

---

## Quick start

Connect to LFS, print every chat message and say hello:

```csharp
using InSimDotNet;
using InSimDotNet.Packets;

using var client = new InSimClient();

// Packet events: one event per packet type.
client.IS_MSO += (sender, e) => Console.WriteLine(e.Packet.FullMsg);

await client.InitializeAsync(new InSimSettings {
    Host = "127.0.0.1",
    Port = 29999,
    Admin = string.Empty,
});

await client.SendAsync("/msg Hello, InSim!");

// Keep the program running.
await Task.Delay(Timeout.Infinite);
```

`InSimSettings` also has `IName` (the name shown in LFS, default `InSim.NET`), `Flags` (`InSimFlags`), `Interval` (ms between `IS_MCI`/`IS_NLP` updates), `UdpPort` and `Prefix`. Type `/insim 29999` in LFS to open the InSim port.

---

## Receiving packets

Every packet LFS can send has its own event on `InSimClient`, named like the packet (`IS_VER`, `IS_NCN`, `IS_NPL`, `IS_MSO`, `IS_MCI`, ...). The packet is in `e.Packet`:

```csharp
client.IS_NCN += (sender, e) => {
    IS_NCN ncn = e.Packet;
    Console.WriteLine($"{ncn.PName} connected (UCID {ncn.UCID})");
};
```

Handlers can be async:

```csharp
client.IS_NPL += async (sender, e) => {
    var insim = (InSimClient)sender;
    await insim.SendAsync($"^7Player joining with ^3{e.Packet.CName}");
};
```

Other events: `Initialized`, `Disconnected` and `InSimError`. To reconnect or exit when the connection ends, handle both of the last two: `Disconnected` is raised when LFS closes the connection or you call `Disconnect()`, while a broken connection (for example LFS crashing) raises only `InSimError`.

By default handlers are marshalled back onto the synchronization context that initialized InSim (useful in UI programs). Set `client.ContinueOnCapturedContext = false` to run them on a thread pool thread instead.

To handle packets in a class of your own, derive from `InSimClient` and override the `OnIS_X` methods (for example `OnIS_MSO`).

---

## Sending packets

| Method | Sends |
|---|---|
| `SendAsync(ISendable packet)` | A packet, for example `new IS_TINY { SubT = TinyType.TINY_NCN }` |
| `SendAsync(params ISendable[] packets)` | Several packets in one call (saves bandwidth) |
| `SendAsync(TinyType tinyType)` | An `IS_TINY` request, for example `TinyType.TINY_NPL` |
| `SendAsync(string message, params object[] args)` | A chat message or command (`/msg ...`, `/rcm ...`) |
| `SendAsync(byte ucid, string message, ...)` | A message to one connection |
| `SendAsync(byte ucid, byte plid, string message, ...)` | A message to one connection or player |

```csharp
// Request all connections and players.
await client.SendAsync(TinyType.TINY_NCN);
await client.SendAsync(TinyType.TINY_NPL);

// Several packets at once.
await client.SendAsync(
    new IS_TINY { SubT = TinyType.TINY_NCN },
    new IS_SMALL { SubT = SmallType.SMALL_SSP });
```

---

## Messages (IS_MSO)

`IS_MSO` gives you the message in two forms, plus the code page it was sent in:

| Property | Description |
|---|---|
| `FullMsg` | Player name and message, as shown in LFS (`Msg` is obsolete and returns the same) |
| `Text` | The message only, without the player name |
| `TextStart` | Index in `FullMsg` where `Text` starts (0 for system messages) |
| `UserType` | `MSO_SYSTEM`, `MSO_USER`, `MSO_PREFIX` or `MSO_O` |
| `CodePage` | Code page of the message (`LID` enum, LFS 0.8C27+). Used to decode translated system messages in non-Latin languages |

---

## OutGauge & OutSim

This example prints the currently viewed car's RPM to the console.

```csharp
using InSimDotNet.Out;

var outgauge = new OutGauge();
outgauge.PacketReceived += (sender, e) => Console.WriteLine(e.RPM);
outgauge.Connect("127.0.0.1", 30000);
```

Pass a timeout to the constructor (`new OutGauge(TimeSpan.FromSeconds(10))`) to get a `TimedOut` event when no packets arrive. `OutSim` works the same way.

---

## Car Setup Validation — `CarSetupHelper`

`CarSetupHelper` in the `InSimDotNet.Helpers` namespace compares car setups received via `IS_SET` against a reference `.set` file. Enable `InSimFlags.ISF_SET` in `InSimSettings.Flags` to receive `IS_SET` packets.

### Basic usage

```csharp
using InSimDotNet.Helpers;

// Load the reference .set file bytes
byte[] referenceSetBytes = File.ReadAllBytes("reference.set");

client.IS_SET += (sender, e) => {
    var diffs = CarSetupHelper.CompareSetups(referenceSetBytes, e.Packet);
    if (diffs.Count == 0) {
        Console.WriteLine("Setup matches the reference.");
    } else {
        foreach (var d in diffs)
            Console.WriteLine($"{d.Field}: expected {d.ExpectedValue}, got {d.ActualValue}");
    }
};
```

### `SetupDifference`

Each entry in the returned list has:

| Property | Type | Description |
|---|---|---|
| `Field` | `SetupField` | Enum value identifying the differing field |
| `ExpectedValue` | `string` | Human-readable value from the reference setup |
| `ActualValue` | `string` | Human-readable value from the driver's setup |

### `SetupField` enum

All comparable fields:

```
ExtraWeight, IntakeRestriction, ExtraWeightDistribution
RearWing, FrontWing
BrakePower, BrakeDistribution, EngineBrakeReduction, Handbrake, AntiLockBrakesActive
MaxSteeringAngle, SteeringParallel, FrontToe, RearToe, Caster
FinalDriveRatio, Gear1–Gear7
FrontDifferentialType, FrontDifferentialPreload, FrontDifferentialPowerLock,
  FrontDifferentialCoastLock, FrontDifferentialViscosity
RearDifferentialType, RearDifferentialPreload, RearDifferentialPowerLock,
  RearDifferentialCoastLock, RearDifferentialViscosity
CenterDifferentialType, CenterDifferentialViscosity, CenterDifferentialPowerSplit
TractionControlActive, TractionControlSlipAllowed, TractionControlMinSpeed
FrontSuspensionHeight, FrontSuspensionStiffness, FrontSuspensionBumpDamper,
  FrontSuspensionReboundDamper, FrontSuspensionAntiRollBar
RearSuspensionHeight, RearSuspensionStiffness, RearSuspensionBumpDamper,
  RearSuspensionReboundDamper, RearSuspensionAntiRollBar
WheelManufacturer
FrontTyreCompound, RearTyreCompound, FrontTyreSize, RearTyreSize
FrontLeftTyrePressure, FrontRightTyrePressure, RearLeftTyrePressure, RearRightTyrePressure
FrontLeftCamber, FrontRightCamber, RearLeftCamber, RearRightCamber
Passenger, CarConfig
```

### Parsing a setup file directly

```csharp
byte[] bytes = File.ReadAllBytes("mysetup.set");
CarSetupHelper.ParsedCarSetup parsed = CarSetupHelper.ParseSetup(bytes, isFile: true);
Console.WriteLine($"Rear wing: {parsed.RearWing}");
Console.WriteLine($"TC min speed: {parsed.TractionControlMinSpeed} m/s");
```

### Comparing two parsed setups

```csharp
var expected = CarSetupHelper.ParseSetup(refBytes, isFile: true);
var actual   = CarSetupHelper.ParseSetup(actualBytes, isFile: true);
var diffs    = CarSetupHelper.CompareSetups(expected, actual);
```

---

## More documentation

- The NuGet package includes the XML documentation of the library, so IntelliSense shows the description of classes, members and packet fields.
- For the InSim protocol itself see `docs/InSim.txt` in your LFS folder.
