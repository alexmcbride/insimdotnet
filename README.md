InSim.NET
=========

InSim.NET is a .NET InSim library for the online racing simulator [Live for Speed](https://www.lfs.net/). It allows you to connect to the game and share packets of data. These packets can be used to control Live for Speed, send commands, handle requests and receive car telemetry data.

The library has been designed to be simple, fast and flexible, and stays as close to the original InSim protocol as possible, while saving you from the nitty-gritty of socket programming directly. It includes full InSim, InSim Relay, OutSim and OutGauge support.

Versions
========

There are two versions of the library, one per branch and NuGet package:

| Branch | Target | NuGet package | API style |
|---|---|---|---|
| `master` (this branch) | .NET Framework 4.8 | [`InSimDotNet`](https://www.nuget.org/packages/InSimDotNet) | `InSim` class, `Bind<T>()` handlers, sync and async methods |
| [`net6`](https://github.com/alexmcbride/insimdotnet/tree/net6) | .NET 8 | [`InSimDotNet.NET`](https://www.nuget.org/packages/InSimDotNet.NET) | `InSimClient` class, C# events, async methods |

This documentation is for the **.NET Framework 4.8** version. Both versions require **LFS 0.8C or later** (InSim version 10).

Installation
============

Install the package with the .NET CLI:

```powershell
dotnet add package InSimDotNet
```

Or from the [Package Manager Console](https://learn.microsoft.com/nuget/consume-packages/install-use-packages-powershell):

```powershell
PM> Install-Package InSimDotNet
```

Donate
======

You can now donate using PayPal to help fund the development of InSim.NET. Any amount is welcome! Just click the image below.

[![alt Donate](https://www.paypalobjects.com/en_US/GB/i/btn/btn_donateCC_LG.gif)](https://www.paypal.com/cgi-bin/webscr?cmd=_donations&business=xandermcbride%40gmail%2ecom&lc=GB&item_name=The%20Alex%20McBride%20Philanthropic%20Fund&currency_code=GBP&bn=PP%2dDonationsBF%3abtn_donateCC_LG%2egif%3aNonHosted)

InSim
=====

This is the simplest InSim program you can write (that does something). We initialize InSim and send the message 'Hello, InSim!' to the game's chat.

```csharp
InSim insim = new InSim();

// Initialize InSim
insim.Initialize(new InSimSettings {
    Host = "127.0.0.1",
    Port = 29999,
    Admin = String.Empty,
});

// Send message to LFS
insim.Send("/msg Hello, InSim!");
```

`InSimSettings` also has `IName` (the name shown in LFS, default `InSim.NET`), `Flags` (`InSimFlags`), `Interval` (ms between `IS_MCI`/`IS_NLP` updates), `UdpPort` and `Prefix`.

To receive a packet bind a handler using the `InSim.Bind()` method. In this example we bind a handler for the `IS_MSO` (MeSsage Out) packet event.

```csharp
void RunInSim() {
    InSim insim = new InSim();

    // Bind MSO packet event.
    insim.Bind<IS_MSO>(MessageOut);

    // Initialize InSim
    insim.Initialize(new InSimSettings {
        Host = "127.0.0.1",
        Port = 29999,
        Admin = String.Empty,
    });
}

// Method called when MSO packet is received
void MessageOut(InSim insim, IS_MSO packet) {
    // Print contents of MSO message to the console.
    Console.WriteLine(packet.FullMsg);
}
```

To send a packet use the `InSim.Send(ISendable)` method.

```csharp
insim.Send(new IS_TINY {
    SubT = TinyType.TINY_NCN
});
```

To save bandwidth send multiple packets in a single call using the `InSim.Send(params ISendable[])` method.

```csharp
insim.Send(
    new IS_TINY {
        SubT = TinyType.TINY_NCN
    },
    new IS_SMALL {
        SubT = SmallType.SMALL_SSP,
    }
);
```

To keep a console program running.

```csharp
Thread.Sleep(Timeout.Infinite);
```

To reconnect or exit when the connection ends, handle the `InSim.Disconnected` and `InSim.InSimError` events: `Disconnected` is raised when LFS closes the connection or you call `Disconnect()`, while a broken connection (for example LFS crashing) raises only `InSimError`.

Here is it all together.

```csharp
void RunInSim() {
    InSim insim = new InSim();

    // Bind packet events.
    insim.Bind<IS_NCN>(NewConnection);
    insim.Bind<IS_NPL>(NewPlayer);

    // Initialize InSim
    insim.Initialize(new InSimSettings {
        Host = "127.0.0.1",
        Port = 29999,
        Admin = String.Empty,
    });

    // Request all connections and players to be sent.
    insim.Send(new [] {
        new IS_TINY { SubT = TinyType.TINY_NCN },
        new IS_TINY { SubT = TinyType.TINY_NPL },
    });

    // Keep the console program running.
    Thread.Sleep(Timeout.Infinite);
}

// Method called when NCN packet is received
void NewConnection(InSim insim, IS_NCN packet) {
    // Handle new connection.
}

// Method called when NPL packet is received
void NewPlayer(InSim insim, IS_NPL packet) {
    // Handle new player.
}
```

Async methods
-------------

Every `Initialize` and `Send` method has an async version that returns a `Task`: `InitializeAsync` and `SendAsync`.

```csharp
async Task RunInSimAsync() {
    InSim insim = new InSim();
    insim.Bind<IS_MSO>(MessageOut);

    await insim.InitializeAsync(new InSimSettings {
        Host = "127.0.0.1",
        Port = 29999,
        Admin = String.Empty,
    });

    await insim.SendAsync("/msg Hello, InSim!");
    await insim.SendAsync(new IS_TINY { SubT = TinyType.TINY_NCN });

    // Keep the program running.
    await Task.Delay(Timeout.Infinite);
}
```

By default packet handlers are marshalled back onto the synchronization context that initialized InSim (useful in UI programs, so handlers can update the UI). Set `insim.ContinueOnCapturedContext = false` to run them on a thread pool thread instead.

Messages (IS_MSO)
-----------------

`IS_MSO` gives you the message in two forms, plus the code page it was sent in:

| Property | Description |
|---|---|
| `FullMsg` | Player name and message, as shown in LFS (`Msg` is obsolete and returns the same) |
| `Text` | The message only, without the player name |
| `TextStart` | Index in `FullMsg` where `Text` starts (0 for system messages) |
| `UserType` | `MSO_SYSTEM`, `MSO_USER`, `MSO_PREFIX` or `MSO_O` |
| `CodePage` | Code page of the message (`LID` enum, LFS 0.8C27+). Used to decode translated system messages in non-Latin languages |

InSim Relay
===========

To use InSim Relay it's a matter of setting the `InSimSettings.IsRelayHost` property to true.

```csharp
InSim insim = new InSim();

// Initialize InSim relay
insim.Initialize(new InSimSettings {
    IsRelayHost = true,
});

// Send host select packet
insim.Send(new IR_SEL { HName = "<insert host name>" });
```

OutGauge & OutSim
=================

Using OutGauge (or OutSim) is just as simple! This example prints the currently viewed car's RPM to the console.

```csharp
OutGauge outgauge = new OutGauge();

// Attach OutGauge packet event
outgauge.PacketReceived += (sender, e) => {
    Console.WriteLine(e.RPM);
};

// Start listening for packets
outgauge.Connect("127.0.0.1", 30000);
```

Pass a timeout to the constructor (`new OutGauge(TimeSpan.FromSeconds(10))`) to get a `TimedOut` event when no packets arrive.

Car Setup Validation — CarSetupHelper
======================================

`CarSetupHelper` in the `InSimDotNet.Helpers` namespace compares car setups received via `IS_SET` against a reference `.set` file. Enable `InSimFlags.ISF_SET` in `InSimSettings.Flags` to receive `IS_SET` packets.

### Basic usage

```csharp
byte[] referenceSetBytes = File.ReadAllBytes("reference.set");

insim.Bind<IS_SET>(OnCarSetup);

void OnCarSetup(InSim insim, IS_SET packet) {
    var diffs = CarSetupHelper.CompareSetups(referenceSetBytes, packet);
    if (diffs.Count == 0) {
        Console.WriteLine("Setup matches the reference.");
    } else {
        foreach (var d in diffs)
            Console.WriteLine($"{d.Field}: expected {d.ExpectedValue}, got {d.ActualValue}");
    }
}
```

### SetupDifference

Each entry in the returned list has:

- `Field` (`SetupField`) — enum value identifying the differing field
- `ExpectedValue` (`string`) — human-readable value from the reference setup
- `ActualValue` (`string`) — human-readable value from the driver's setup

### SetupField enum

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

More documentation
==================

- The [documentation wiki](https://github.com/alexmcbride/insimdotnet/wiki) has longer guides for InSim, InSim Relay and OutSim/OutGauge. It was written in 2014 and only shows the sync API, but the `InSim` class usage still applies to this version.
- The NuGet package includes the XML documentation of the library, so IntelliSense shows the description of classes, members and packet fields.
- For the InSim protocol itself see `docs/InSim.txt` in your LFS folder.
