# [PL] Shoo Zone - Customizable Animal Ejection Zones

![RimWorld](https://img.shields.io/badge/RimWorld-1.6-blue.svg)
![Status](https://img.shields.io/badge/Status-Stable-green.svg)
![Languages](https://img.shields.io/badge/Languages-7-brightgreen.svg)
![License](https://img.shields.io/badge/License-MIT-yellow.svg)


A RimWorld mod that allows you to create customizable zones where colonists will automatically shoo away unwanted animals. Perfect for keeping livestock areas, gardens, and dining rooms animal-free!

**🌍 Available in 7 languages** - Full translation support for global accessibility.

Steam Workshop Url: https://steamcommunity.com/sharedfiles/filedetails/?id=3540602823

## 🌟 Features

### 🎯 Smart Animal Management
- **Directional Shooing**: Animals flee in 30-tile bursts toward the nearest zone edge
- **Persistent Removal**: After 4 failed attempts, animals are forcibly ejected (even over barriers)
- **Per-Zone Filtering**: Configure each zone to target specific animal types
- **Silent Operation**: No notification spam - just effective animal management

### 🔧 Customizable Settings
- **Animal Type Filters**: Choose to shoo wild, tamed, or bonded animals per zone
- **Skill Experience**: Configurable rewards for Animals and Social skills
- **Behavior Tweaking**: Adjust flee distance, attempt limits, and aggression reactions
- **Default Preferences**: Set your preferred settings for new zones

### 👁️ Clean Visual Design
- **Invisible Zones**: Shoo zones are hidden by default to avoid visual clutter
- **Toggle Overlay**: Bottom-right screen button to show/hide all zones when needed
- **Smart Visibility**: Zones automatically appear during placement and editing

## 🌍 Language Support

**Full translations available in 7 languages:**

| Language | Status | Notes |
|----------|--------|-------|
| 🇺🇸 **English** | ✅ Complete | Original language |
| 🇪🇸 **Spanish (Latin America)** | ✅ Complete | Natural regional phrasing |
| 🇫🇷 **French** | ✅ Complete | Full localization |
| 🇩🇪 **German** | ✅ Complete | Compound word terminology |
| 🇯🇵 **Japanese** | ✅ Complete | Formal language style |
| 🇷🇺 **Russian** | ✅ Complete | Cyrillic character support |
| 🇨🇳 **Chinese Simplified** | ✅ Complete | Gaming terminology |

All interface elements, settings, and messages are fully translated. The mod automatically uses your RimWorld language setting.

## 🚀 How to Use

### Basic Setup
1. **Install the mod** and start/load your game
2. **Open Architect menu** → **Zone tab**
3. **Find "Shoo Zone"** alongside other zone tools
4. **Paint zones** where you want animals removed

### Zone Configuration
1. **Select any Shoo zone**
2. **Click "Shoo Settings"** button
3. **Configure animal types** (wild/tamed/bonded)
4. **Click Accept** to save changes

### Visibility Toggle
- **Find the toggle button** in the bottom-right corner of the screen
- **Click to show/hide** all Shoo zones
- **Use during planning** to see zone coverage, then hide for clean gameplay

## ⚙️ Mod Settings

Access via **Options → Mod Settings → Shoo Zone**:

### Default Zone Settings
- **New Zone Behavior**: Set default animal type filters for newly created zones
- **Quick Setup**: Automatically configure new zones to your preferences

### Behavior Settings
- **Flee Distance**: How far animals run when shooed (10-50 tiles)
- **Max Attempts**: Shoo attempts before forced ejection (1-10 times)
- **Fence Override**: Allow forced ejection to ignore barriers
- **Aggression Reactions**: Enable animals to become hostile when repeatedly shooed

### Experience Settings
- **Skill Rewards**: Toggle experience gain from shooing
- **Animals Skill**: XP gained for Animals skill (0-100)
- **Social Skill**: XP gained for Social skill (0-100)

## 🏗️ Technical Details

### Integration
- **Work Type**: Integrated with the "Handling" work priority system
- **Job Priority**: Appears between Milking and Training tasks
- **Requirements**: Colonists need Manipulation and Moving capabilities
- **Compatibility**: Uses Harmony patching for clean mod compatibility

### Performance
- **Efficient Scanning**: Only checks animals in zone areas
- **Smart Prioritization**: Targets dangerous/wild animals first
- **Minimal Overhead**: Designed for large colony performance

### Files Structure
```
├── About/
│   └── About.xml              # Mod metadata
├── Assemblies/
│   └── ShooZone.dll          # Compiled mod code
├── Defs/
│   └── JobDefs/
│       └── Jobs_Shoo.xml     # Job and work definitions
├── Languages/                 # Multi-language support (7 languages)
│   ├── English/
│   ├── Spanish(Latin America)/
│   ├── French/
│   ├── German/
│   ├── Japanese/
│   ├── Russian/
│   └── ChineseSimplified/
│       └── Keyed/
│           └── ShooZone.xml  # Translation strings
├── Source/                   # C# source code
├── Textures/                 # UI icons and graphics
└── Patches/                  # Harmony patches
```

## 🔧 Development

### Building from Source
```bash
# Clone the repository
git clone https://github.com/ProgrammerLily/ShooZone

# Build with Visual Studio or dotnet CLI
dotnet build Source/Project.csproj --configuration Release
```

### Key Classes
- **`Zone_Shoo`**: Main zone implementation with animal filtering
- **`WorkGiver_ShooAnimal`**: Finds animals to shoo and assigns jobs
- **`JobDriver_ShooAnimal`**: Handles shooing animation and flee logic
- **`ShooZoneOverlayHandler`**: Manages global zone visibility
- **`Dialog_ShooZoneSettings`**: Per-zone configuration interface

## 🤝 Compatibility

### Requirements
- **RimWorld 1.6** or newer
- **No dependencies** - works with base game

### Mod Compatibility
- **Harmony Framework**: Uses non-destructive patching
- **Animal Mods**: Compatible with modded animals
- **Zone Mods**: Plays nicely with other zone-adding mods
- **Save Compatible**: Can be added to existing saves

### Known Conflicts
- No known incompatibilities

## 📝 Changelog

### Version 1.0.0 (Current)
- ✅ **Initial Release**: Full featured Shoo zone implementation
- ✅ **Zone Creation**: Paint zones like any other zone type
- ✅ **Animal Filtering**: Configure wild/tamed/bonded animal targeting
- ✅ **Smart Shooing**: Directional fleeing toward zone edges
- ✅ **Forced Ejection**: Persistent removal after multiple attempts
- ✅ **Overlay Toggle**: Clean visibility system for zone management
- ✅ **Mod Settings**: Comprehensive configuration options
- ✅ **Experience Gain**: Skill rewards for shooing actions
- ✅ **Multi-Language Support**: Complete translations for 7 languages
- ✅ **Taming Respect**: Won't shoo animals marked for taming

### Recent Updates
- 🌍 **Added**: Spanish, French, German, Japanese, Russian, Chinese translations
- 🔧 **Improved**: Spanish translation for more natural phrasing  
- 🐛 **Fixed**: Encoding errors with missing translation keys
- 🐛 **Fixed**: Zone visibility bugs on save/load
- 🐛 **Fixed**: Dialog spacing and button layout improvements
- 🚫 **Fixed**: Animals marked for taming are now properly excluded

## 👤 Author

**ProgrammerLily**
- Mod development and maintenance
## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- **Ludeon Studios** for RimWorld and modding framework
- **RimWorld Modding Community** for tools and knowledge sharing
- **Harmony Library** for runtime patching capabilities

---

*Keep your colonies animal-free with smart, customizable Shoo zones! 🐾*
