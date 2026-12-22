# SlotMachine setup and production guide

This guide records the project setup from a clean machine to a WebGL release. Use the validation gates below before publishing a production build.

## 1. Install Unity

1. Install Unity Hub and sign in.
2. In **Installs**, install Unity **6000.7.1f1**.
3. Add **Web Build Support** (Unity 6 names the WebGL target **Web** in Build Profiles).
4. Open the project once through Hub to resolve packages and import assets. Confirm the Console has no red errors before continuing.

## 2. Create and version the project

1. In Hub choose **New project → Universal 2D** with editor **6000.7.1f1**.
2. Set project name `SlotMachine`, location `C:\UnityDev`.
3. Choose GitHub source control, owner `yash1l`, repository `SlotMachine`, and Public visibility. Enable Git LFS for PNGs.
4. Open the project and confirm its Git remote points to `https://github.com/yash1l/SlotMachine.git`.
5. Commit each milestone with a clear message. Keep `Assets`, `Packages`, `ProjectSettings`, `.gitignore`, `.gitattributes`, README, and the requested build output in Git. Do not add `Library`, `Temp`, `Logs`, or `UserSettings`.

## 3. Add project content

Use the existing `Assets/Art`, `Scripts`, `UI`, `Prefabs`, `Scenes`, `Animations`, `Sounds`, `Data`, `Resources`, and `Build/WebGL` folders. Import supplied PNG files into the matching Art folders; leave the GIF reference and macOS `__MACOSX` metadata out. In Unity, set symbol and UI artwork to Sprite (2D and UI), use a suitable max texture size, and disable lossy compression for crisp symbols.

Open `Assets/Scenes/SampleScene.unity` as the startup scene. The game builds its Canvas at runtime at 1280 × 720 reference resolution. If Unity reports a missing script after import, reimport the affected script, then confirm the scene component references `SlotMachineGame`.

## 4. Understand and tune the game

`Assets/Scripts/Core/GameConfig.cs` contains the default weights, multipliers, starting credits, bet options, and free-spin award. `Logic` contains the weighted picker, win evaluator, payout calculator, wallet, and free-spin counter; `Reels` animates stops; `UI` owns the canvas and game flow; `Audio` synthesizes short cues. Keep one class per file and keep decisions in the logic classes rather than UI event handlers.

Current defaults are 1,000 credits; bets 10, 50, and 100; three independent weighted reel stops; a middle payline; Wild substitution for paying symbols; and five free spins for two or more Free symbols. Payout multipliers are in the README and GameConfig.

## 5. Compile and test in Editor

1. Open **Window → General → Console**, clear it, and wait for script compilation and package resolution.
2. Fix every compiler error before entering Play mode. Warnings should be reviewed; don’t silence them without cause.
3. Press Play and check the balance, bet controls, spin control, reel stop timing, win payouts, insufficient-balance case, and free-spin award/use.
4. Run `python Tools/rng-simulation.py` from the project root. This performs one million deterministic paid spins and reports win rate, paid-credit return, and free-spin awards. Treat it as a probability regression check; it does not replace Unity gameplay checks.
5. Exit Play mode and check the Console again for runtime exceptions.

## 6. Build a trial WebGL version

1. Open **File → Build Profiles**, add **Web**, and switch the active build profile to Web.
2. Add `Assets/Scenes/SampleScene.unity` to the scene list and ensure it is enabled.
3. Set landscape orientation and the desired WebGL compression. Keep threads disabled unless the host is configured for cross-origin isolation.
4. Build to a temporary folder first. Serve it over HTTP, not `file://`; for a quick local check run `python -m http.server 8000` in the build folder and open `http://localhost:8000`.
5. Test a desktop browser and a mobile browser at the production resolution. Check layout, button pointer input, audio after user interaction, console errors, and a complete spin.

## 7. Prepare the production build

1. Fix issues from the trial build and repeat Editor and browser checks.
2. Create a clean final Web build at `Build/WebGL`.
3. Confirm `index.html`, loader/framework/data files exist and load from the intended HTTPS host. Configure compression headers or enable Unity's decompression fallback as the host requires.
4. Test the actual hosted build, not only the local server. Check browser console and network responses.
5. Commit the final build and README, then push. Add a release tag only after the hosted build works.

## Production gate

Do not mark a build ready until Unity has compiled with no errors, the Play-mode checks pass, a WebGL trial runs in a browser, and the final hosted build is verified. The simulation currently measures about 80.02% return on paid spins for its seeded million-spin sample; follow-up free-spin value is excluded from that figure.
## Unity editor repair when required files are missing

The project requires these files from the selected 6000.7.1f1 installation:

- `Editor/Data/Resources/PackageManager/Server/UnityPackageManager.exe`
- `Editor/Data/UnityReferenceAssemblies/unity-4.8-api/Facades`
- `Editor/Data/PlaybackEngines/WebGLSupport/UnityEditor.WebGL.Extensions.dll`

If Hub reports **Install complete** but either of the first two is absent, Unity will fail before project scripts compile. Open Windows Security → **Virus & threat protection → Protection history** and check for a Unity item at the same time as the install. Restore only a file that Windows identifies as the signed Unity installer/editor component. Then reinstall the same editor in Hub and recheck the paths. Do not turn off antivirus globally. If there is no protection-history entry and a fresh Hub reinstall still leaves files missing, save the Hub and Editor logs and contact Unity Support; the local installation remains incomplete.
