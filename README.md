# UnityProject
Unity 2022.3.62.f1 3D _tower defense game where you defend a village from waves of zombies using strategic tower placement.
# 🧟 Zombie Defense - Tower Defense Game

![Unity Version](https://img.shields.io/badge/Unity-2022.3.62f1-blue)
![License](https://img.shields.io/badge/License-MIT-green)

A challenging tower defense game where players defend their village against waves of zombies using strategic tower placement and resource management.

## 🎮 Features

- **Tower Defense Mechanics**: Place Machinegun Towers (left-click) and Laser Towers (right-click)
- **Zombie AI**: NavMesh-based pathfinding with two zombie types
- **Wave System**: 4 progressively challenging waves with different spawn patterns
- **Resource Management**: Earn resources by eliminating zombies
- **Polished UI**: Real-time resource, wave, and health tracking

## 🏗️ Tower System

| Tower Type | Cost | Damage Type | Special Features |
|------------|------|-------------|------------------|
| Machinegun | 30 | Single Target | Rapid fire, basic damage |
| Laser | 50 | Continuous | Area damage over time |

## 🧟 Enemy Types

| Zombie Type | Health | Speed | Resource Reward | Special Behavior |
|-------------|--------|-------|-----------------|------------------|
| Walker | High | Slow | 10 | Standard pathfinding |
| Runner | Low | Fast | 15 | Quick movement |

## 🛠️ Technical Implementation

- **Pathfinding**: Unity NavMesh AI
- **Wave Management**: Coroutine-based spawn system
- **Architecture**: Modular C# scripts with GameManager pattern
- **Audio**: Integrated sound effects with priority system

## 🎵 Assets Credits

- **Tower Models**: [Lindou - Tower Defense Pack]
- **Sound Effects**: [Pixabay]
- **UI/Background**: [Microsoft Copilot]
- **Zombie Animations**: [Mixamo]

## 🚀 Getting Started

### Prerequisites
- Unity 2022.3.62f1
- Git

### Installation
```bash
git clone https://github.com/YourUsername/Zombie-Defense-TD.git
cd Zombie-Defense-TD
# Open in Unity and build for your target platform
