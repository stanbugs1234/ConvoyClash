# ConvoyClash — Unity Setup Guide

All C# source files and folder structure are pre-built. Follow these steps to get the project running in Unity.

---

## Step 1: Install Unity

1. Download **Unity Hub** from [unity.com/download](https://unity.com/download)
2. In Unity Hub → Installs → Install Editor
3. Select **Unity 6 (6000.0 LTS)** — use the "LTS" tag to find it
4. During install, tick these modules:
   - iOS Build Support
   - Android Build Support (with Android SDK & NDK Tools)

---

## Step 2: Open the Project

1. Unity Hub → Projects → **Open**
2. Navigate to this folder: `ConvoyClash/ConvoyClash/`
3. Unity will import all packages from `Packages/manifest.json` — this takes 2–5 minutes

---

## Step 3: Install Photon Fusion

1. Go to [photonengine.com](https://www.photonengine.com) → Sign up (free)
2. Create a new **Fusion** app → copy the **App Id**
3. In Unity: **Window → Photon Fusion → Fusion Hub** → paste App Id
4. Download Fusion SDK from the Fusion Hub window
5. After import, add `PHOTON_FUSION_AVAILABLE` to **Project Settings → Player → Scripting Define Symbols**

---

## Step 4: Install Firebase Unity SDK

1. Go to [console.firebase.google.com](https://console.firebase.google.com) → Create project "ConvoyClash"
2. Enable these services: **Authentication**, **Firestore**, **Realtime Database**, **Cloud Functions**
3. Download the [Firebase Unity SDK](https://firebase.google.com/docs/unity/setup)
4. Unzip and import these packages:
   - `FirebaseAuth.unitypackage`
   - `FirebaseFirestore.unitypackage`
   - `FirebaseDatabase.unitypackage`
   - `FirebaseFunctions.unitypackage`
5. Download `GoogleService-Info.plist` (iOS) → place in `Assets/`
6. Download `google-services.json` (Android) → place in `Assets/StreamingAssets/`
7. Add `FIREBASE_AVAILABLE` to **Project Settings → Player → Scripting Define Symbols**

---

## Step 5: Create Scenes

Unity scenes must be created through the Editor. Create 5 scenes at `Assets/_Project/Scenes/`:

| Scene | Purpose |
|---|---|
| `Boot.unity` | Persistent bootstrapper — add `BootstrapLoader` component |
| `MainMenu.unity` | Main menu with BATTLE button |
| `DeckBuilder.unity` | Deck editing screen |
| `Battle.unity` | The 3D battle arena |
| `MatchResult.unity` | Win/loss result screen |

In **File → Build Settings**, add scenes in this order:
1. `Boot.unity` (index 0)
2. `MainMenu.unity`
3. `Battle.unity`
4. `DeckBuilder.unity`
5. `MatchResult.unity`

---

## Step 6: Create Card ScriptableObjects

For each of the 12 cards, create a `UnitCardData`/`SpellCardData`/`BuildingCardData` asset:

Right-click in `Assets/_Project/Data/Cards/` → **Create → ConvoyClash → Cards → Unit Card**

| Card | Type | File Name |
|---|---|---|
| Tank | Unit | `Card_Tank.asset` |
| Scout Biker | Unit | `Card_ScoutBiker.asset` |
| Road Warriors | Unit | `Card_RoadWarriors.asset` |
| Rocket Launcher Truck | Unit | `Card_RocketLauncherTruck.asset` |
| Mechanic | Unit | `Card_Mechanic.asset` |
| Armored Van | Unit | `Card_ArmoredVan.asset` |
| Gunship Drone | Unit | `Card_GunshipDrone.asset` |
| Airstrike Bomber | Spell | `Card_AirStrikeBomber.asset` |
| EMP Blast | Spell | `Card_EMPBlast.asset` |
| Fuel Ignite | Spell | `Card_FuelIgnite.asset` |
| Guard Tower | Building | `Card_GuardTower.asset` |
| Minefield | Building | `Card_Minefield.asset` |

Stats for each are in the implementation plan: `.claude/plans/create-a-tower-defense-delegated-avalanche.md`

---

## Step 7: iOS Build

```
Unity → ConvoyClash → Build iOS
```
This triggers `ConvoyClashBuildPipeline.cs` which copies `GoogleService-Info.plist` automatically.
Then open the generated Xcode project and archive for TestFlight.

## Step 8: Android Build

```
Unity → ConvoyClash → Build Android
```
Generates a signed APK/AAB. For Play Store, set your keystore in **Project Settings → Player → Android → Publishing Settings**.

---

## Architecture Quick Reference

```
Boot.unity (never unloads)
  └── BootstrapLoader → GameManager + NetworkManager + AudioManager
      └── Routes to MainMenu.unity

Match lifecycle: Connecting → Countdown → Battle → (Overtime) → Victory
Fuel: local-only, FixedUpdate, deterministic — never synced
Networking: Photon Fusion Shared Mode
Persistence: Firebase Auth + Firestore
Matchmaking queue: Firebase Realtime DB + Cloud Function
```
