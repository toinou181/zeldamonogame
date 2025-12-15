# Pokémon MonoGame - Game Features Documentation

## Game Overview
This is a fully functional Pokémon-style game built with MonoGame. The game implements core Pokémon mechanics including wild encounters, turn-based battles, and a party management system.

## Core Game Mechanics

### 1. Overworld System
- **Free Movement**: Player can move in all directions using WASD or arrow keys
- **Grass Encounters**: Walking in designated grass areas triggers random Pokémon encounters
- **Encounter Rate**: 10% chance per step after 30 steps in grass
- **Real-time Position Tracking**: Player position is tracked and clamped to screen bounds

### 2. Battle System

#### Turn-Based Combat
- Player selects a move from their Pokémon's moveset
- Enemy Pokémon randomly selects an available move
- Turns alternate between player and enemy

#### Damage Calculation
The damage formula considers:
- Pokémon level
- Attack and Defense stats
- Move power
- Type effectiveness multipliers
- Random variance (0.85x - 1.0x)

Formula: `((2 * Level / 5 + 2) * Power * (Attack / Defense) / 50 + 2) * TypeEffectiveness * Random`

#### Type System
Implemented type advantages/disadvantages:
- Fire → Grass: 2x (Super Effective)
- Fire → Water: 0.5x (Not Very Effective)
- Water → Fire: 2x (Super Effective)
- Water → Grass: 0.5x (Not Very Effective)
- Grass → Water: 2x (Super Effective)
- Grass → Fire: 0.5x (Not Very Effective)
- Electric → Water: 2x (Super Effective)
- Electric → Flying: 2x (Super Effective)

### 3. Pokémon System

#### Pokémon Stats
Each Pokémon has:
- **Name**: Unique identifier
- **Type**: One of 15 types (Normal, Fire, Water, Grass, Electric, etc.)
- **Level**: Experience level (affects damage calculations)
- **HP**: Current and Maximum health points
- **Attack**: Physical/Special attack strength
- **Defense**: Physical/Special defense strength
- **Speed**: Turn order (not yet implemented)

#### Available Pokémon
**Starter Pokémon**:
- Charmander (Fire Type, Level 5)
  - Moves: Ember, Scratch

**Wild Pokémon** (Levels 2-6):
- Rattata (Normal Type)
- Pidgey (Flying Type)
- Caterpie (Bug Type)
- Weedle (Bug Type)
- Zubat (Flying Type)

### 4. Move System

#### Move Properties
- **Name**: Move identifier
- **Type**: Pokémon type for effectiveness calculations
- **Category**: Physical, Special, or Status
- **Power**: Base damage value
- **Accuracy**: Hit chance percentage (0-100)
- **PP**: Power Points - usage limit per move
- **CurrentPP**: Remaining uses

#### Available Moves
- **Tackle**: Normal, Physical, 40 Power, 100 Accuracy, 35 PP
- **Scratch**: Normal, Physical, 40 Power, 100 Accuracy, 35 PP
- **Ember**: Fire, Special, 40 Power, 100 Accuracy, 25 PP
- **Water Gun**: Water, Special, 40 Power, 100 Accuracy, 25 PP
- **Vine Whip**: Grass, Physical, 45 Power, 100 Accuracy, 25 PP

### 5. Player System

#### Party Management
- Maximum of 6 Pokémon in party
- Automatic selection of first non-fainted Pokémon as active
- Track health status of all party members

#### Active Pokémon
- First non-fainted Pokémon is automatically selected
- Active Pokémon is used in battles
- Party display shows all Pokémon with HP status

### 6. User Interface

#### Overworld UI
- Player character displayed as colored square (red)
- Grass areas displayed in darker green
- Party information panel showing:
  - Pokémon names
  - Levels
  - Current/Max HP
  - Fainted status (grayed out)
- Instructions overlay

#### Battle UI
- Enemy Pokémon display (top right)
  - Sprite visualization (colored by type)
  - Name and level
  - HP bar with percentage-based coloring (Green > Yellow > Red)
  - Numeric HP display

- Player Pokémon display (bottom left)
  - Same visualization as enemy
  - Shows active party member

- Battle Log (bottom panel)
  - Last 4 messages displayed
  - Action descriptions
  - Effectiveness messages
  - Battle results

- Move Selection Menu
  - List of available moves
  - Shows current PP / max PP
  - Highlighted selection
  - Arrow navigation

### 7. Game States

#### State Management
The game uses a stack-based state system:
- **OverworldState**: Exploration and movement
- **BattleState**: Combat encounters
- States can be pushed/popped/changed

#### Battle Phases
1. **Start**: Initial battle message
2. **PlayerTurn**: Player selects and executes move
3. **EnemyTurn**: Enemy automatically selects and executes move
4. **Victory**: Player wins, returns to overworld
5. **Defeat**: All player Pokémon fainted

### 8. Visual Design

#### Color Coding
- **Fire Type**: Orange-Red (#FF6432)
- **Water Type**: Light Blue (#3296FF)
- **Grass Type**: Green (#64C864)
- **Electric Type**: Yellow (#FFDC32)
- **Normal Type**: Beige (#B4B496)
- **Flying Type**: Light Purple (#96B4FF)
- **Bug Type**: Yellow-Green (#A0B432)

#### HP Bar Colors
- Green: > 50% HP
- Yellow: 20-50% HP
- Red: < 20% HP

## Technical Implementation

### Architecture
- **Model-View-Controller pattern**
- **State pattern** for game flow
- **Component-based** Pokémon/Move system

### Code Structure
```
Models/          - Data structures (Pokemon, Move, Types)
GameStates/      - Game state management and logic
Systems/         - Game systems (Battle, Player, Database)
Content/         - Game assets (Fonts, future: sprites, audio)
```

### Dependencies
- MonoGame 3.8.4.1
- .NET 9.0

### Performance
- Efficient state-based rendering
- Minimal memory allocation during gameplay
- Texture caching for UI elements

## Future Enhancement Ideas

### High Priority
1. **Pokémon Capture System**
   - Pokéballs and capture mechanics
   - Capture rate based on HP percentage
   - Add caught Pokémon to party

2. **Experience and Leveling**
   - XP gain from battles
   - Level up system
   - Stat increases on level up
   - Move learning

3. **Evolution System**
   - Level-based evolution
   - Evolution animations
   - New Pokémon forms

### Medium Priority
4. **Items System**
   - Potions for healing
   - Status effect items
   - Pokéballs for capturing
   - Inventory management UI

5. **Save/Load System**
   - Save game progress
   - Multiple save slots
   - Auto-save feature

6. **Audio**
   - Background music
   - Battle music
   - Sound effects for moves
   - Victory/defeat music

### Low Priority
7. **Advanced Features**
   - Multiple areas/maps
   - NPC Trainers
   - Pokémon Centers for healing
   - Shops for buying items
   - More Pokémon species (150+)
   - Status effects (Burn, Poison, Paralysis)
   - Weather system
   - Day/night cycle
   - Legendary Pokémon

8. **Graphics Enhancements**
   - Custom sprite artwork
   - Animation system
   - Particle effects
   - Battle backgrounds
   - Map tilesets

## Testing

### Current Test Coverage
- Pokémon creation and stats
- Battle system damage calculation
- Type effectiveness system
- Player party management
- Pokémon database generation

### Test Output Example
```
=== Pokemon Game Logic Tests ===

Testing Pokemon Creation...
  Created: Pikachu Lv.5 HP:20/20
  ✓ Pokemon creation works correctly

Testing Battle System...
  Fire vs Water effectiveness: 0.5x
  Fire vs Grass effectiveness: 2x
  ✓ Battle system working correctly

Testing Player System...
  Player has 1 Pokemon in party
  Active Pokemon: Charmander
  ✓ Player system working correctly

Testing Pokemon Database...
  Generated wild Pokemon: Weedle Lv.2, Pidgey Lv.2, Weedle Lv.3
  ✓ Pokemon database working correctly

=== All Tests Passed! ===
```

## Conclusion
This implementation provides a solid foundation for a Pokémon-style game with all core mechanics in place. The codebase is well-structured, tested, and ready for expansion with additional features.
