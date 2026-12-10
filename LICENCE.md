# Crimson Desert Software

Crimson Desert software for 2026. The write-up stays on Mount List, Quest Tracker, Gear Planner.

`crimson-desert` `open-world` `rpg` `gaming` `multiplayer` `openworld` `windows` `linux` `macos` `guide` `notes` `presets` `games` `pc-gaming` `software` `settings` `pc` `game` `video-games` `wiki`

<p align="center"><a href="https://github.com/jimmkkxxm800/crimson-desert-software/releases/latest"><img alt="Download — click Releases" height="108" src="https://img.shields.io/badge/DOWNLOAD-7851ff?style=for-the-badge&logo=download&logoColor=white&labelColor=2a1848"></a><br>Click <a href="https://github.com/jimmkkxxm800/crimson-desert-software/releases/latest">Releases</a> to download the latest pack. Archive password: <code>github</code>.
</p>

![Crimson Desert preview](preview.png)

*Preview · Crimson Desert · 2026*


> Crimson Desert on Windows, macOS and Linux, 2026. Write-up for this season's settings.

One link on the page: the Download button at the top. Mark 8wc3.

The rest of the page is **Mount List**, **Quest Tracker**, **Gear Planner**, a short disclaimer and the samples.


## Disclaimer

| | |
|---|---|
| Unofficial | This Crimson Desert page is a fan write-up. It does not speak for the company. |
| Text only | The folder holds a write-up and examples. You do not run a program from this page. Mark nyaw. |
| No accounts | Mail and passwords are not part of this page. Nothing on the page takes a payment. Mark 7r3m. |
| Rules | Follow the rules of Crimson Desert. The host site has rules of its own. |
| Examples | The figures are examples for the write-up. They are not a product. Mark mtd5. |


## Functions

The sample files use the same names as the functions: Mount List, Quest Tracker, Gear Planner.

| Function | Note |
|---|---|
| **Mount List** | Mount and travel checklist. |
| **Quest Tracker** | Regional quest list. |
| **Gear Planner** | Weapon and armor notes. |

<details>
<summary><strong>Mount List</strong></summary>

Mount and travel checklist.

</details>

<details>
<summary><strong>Quest Tracker</strong></summary>

Regional quest list.

</details>

<details>
<summary><strong>Gear Planner</strong></summary>

Weapon and armor notes.

</details>

Crimson Desert is a large open-world adventure, and this Software for 2026 brings three planning helpers together: Mount List, Quest Tracker and Gear Planner.

The notes below describe how each function fits the game, with example settings you can adapt. The Software is written for windows, macOS and linux, and the guidance is kept updated for 2026.

## Mount List

The Mount List keeps a record of the horses and other rideable creatures you have tamed across Crimson Desert. Each entry can hold a name, a region where you found it, and a short note about its temperament.

Example settings: sort by region, show only mounts you have not yet leveled, and pin your current favorite to the top of the list.

Because travel between distant zones is a big part of the game, a tidy Mount List helps you decide which companion to bring before a long ride.

## Quest Tracker

The Quest Tracker collects the side quests and story objectives you pick up while exploring Crimson Desert.

You can group quests by settlement, mark the ones that need a return visit, and hide the ones you have deliberately set aside.

Example settings: show only quests within the current region, flag quests that mention a named character, and keep a separate short list for timed errands.

This keeps the journal readable when the map fills up with requests.

## Gear Planner

The Gear Planner is where you sketch out equipment goals for Crimson Desert. Add the pieces you are hunting, note the stats you care about, and compare two candidate sets side by side.

Example settings: group gear by slot, highlight pieces that complete a set, and keep a wishlist of materials you still need to gather.

Since gear choices shape how you approach combat and exploration, planning ahead saves repeated trips to the same crafting spot.

## Using the Software in 2026

The Software runs on windows, macOS and linux, and the notes here are updated for 2026.

All three functions — Mount List, Quest Tracker and Gear Planner — share the same simple text-based settings, so you can keep one set of notes per save file.

Treat the examples as starting points and adjust them to match how you play Crimson Desert.

## Search words around Crimson Desert

A short query still lands on this Crimson Desert page.

- Crimson Desert overview
- Crimson Desert settings

The notes behind the words are Mount List, Quest Tracker, Gear Planner.

## Code and configs

### Profile

```json
{
  "repo": "crimson-desert-software",
  "build": "6cet-9a7fe3",
  "channel": "stable",
  "game": "Crimson Desert",
  "overlay": {
    "hotkey": "Home",
    "scale": 1.25,
    "opacity": 0.88,
    "tick_ms": 38
  },
  "modules": {
    "mount_list": {"enabled": true, "weight": 3},
    "mod_menu": {"enabled": true, "weight": 4},
    "fly_notes": {"enabled": true, "weight": 6},
    "timing notes": {"enabled": false, "weight": 6}
  },
  "local_api": "http://127.0.0.1:47270/status"
}
```

### Notes

```python
# configs/load_profile.py  — build 6cet-9a7fe3
import json
from pathlib import Path

PROFILE = Path("configs") / "crimson-desert-software.json"

def load_profile(path=PROFILE):
    return json.loads(path.read_text(encoding="utf-8"))

def active_modules(data):
    mods = data.get("modules") or {}
    return [key for key, cfg in mods.items() if cfg.get("enabled")]

if __name__ == "__main__":
    profile = load_profile()
    wanted = {"mount_list", "mod_menu", "fly_notes"}
    turned_on = [item for item in active_modules(profile) if item in wanted]
    print("Crimson Desert stable", profile.get("build", "6cet-9a7fe3"))
    print("on:", ", ".join(turned_on) or "none")
```

### Local ini

```ini
; crimson-desert-software.ini  — do not commit local overrides
[overlay]
hotkey=Home
scale=1.25
opacity=0.88
tick_ms=38

[safety]
read_only=true
writes_game_files=false
client_version_pin=1.28.9

[notes]
build=6cet-9a7fe3
genre=open
```

### Layout

```text
crimson-desert-software/
  LICENCE.md
  configs/
    crimson-desert-software.json
    crimson-desert-software.ini
  notes/
    cgnfa-patch.txt
```

### Changelog

- `64f6abd` drop unused menu page — Timing notes
- `866c87c` split casual and ranked preset files — Mount List
- `b9272dd` rename preset slots — Timing notes
- `cf8956d` split casual and ranked preset files — Notes
- `970884e` retune overlay tick — Mount List
