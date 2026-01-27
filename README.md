# OpenROUTS3D - Ingolstadt Region Extension

[![Documentation](https://img.shields.io/badge/docs-wiki-blue.svg)](https://github.com/ishanbharadava-rgb/OpenROUTS3D-Ingolstadt/wiki)
[![License: GPL v3](https://img.shields.io/badge/License-GPLv3-blue.svg)](LICENSE)
[![Unity](https://img.shields.io/badge/Unity-2019.4.0f1-black.svg)](https://unity.com/)
[![SUMO](https://img.shields.io/badge/SUMO-1.5-green.svg)](https://sumo.dlr.de/)
[![Status](https://img.shields.io/badge/Status-Active-success.svg)]()

<p align="center">
  <img src="Docs/img/logo.png" alt="OpenROUTS3D Logo" width="200">
</p>

<p align="center">
  <b>Master's Thesis Project | Technische Hochschule Ingolstadt</b><br>
  <i>M.Eng. Automatisiertes Fahren und Fahrzeugsicherheit (Automated Driving and Vehicle Safety)</i>
</p>

---

## 📌 About This Project

This repository contains my **Master's thesis work** on enhancing the OpenROUTS3D driving simulator with regional traffic simulation coverage for the Ingolstadt-Munich area.

**Thesis Title:** *"Enhancement of a remote driving test framework based on OpenROUTS3D"*

**OpenROUTS3D** (**Open** **R**ealtime **O**SM- and **U**nity-based **T**raffic **S**imulator **3D**) is a multi-purpose driving simulator developed for Teleoperated Driving research. This work extends the [original framework](https://github.com/sneumeier/OpenROUTS3D) developed by Dr. Stefan Neumeier.

> [!NOTE]
> This project is part of ongoing research at the [Car2X Laboratory](https://www.thi.de/en/research/carissma/laboratories/car2x-laboratory) at CARISSMA, Technische Hochschule Ingolstadt.

---

## 🎯 Project Objectives

- Extend OpenROUTS3D with regional traffic simulation for Ingolstadt-Munich area
- Integrate SUMO traffic data with OpenStreetMap geographic data
- Fix bugs and enhance error handling for robust SUMO-Unity integration
- Create simulation scenes for multiple villages and districts

---

## 🖼️ Screenshots

### Unity Driving Simulation
<p align="center">
  <img src="Docs/img/screenshots/unity_simulation.png" alt="Unity Driving Simulation" width="800">
</p>

*First-person cockpit view in Unity showing the driving simulation environment*

### SUMO Traffic Network - Ingolstadt Region
<p align="center">
  <img src="Docs/img/screenshots/sumo_ingolstadt.jpg" alt="SUMO Ingolstadt Network" width="800">
</p>

*SUMO 1.5.0 showing the Ingolstadt Rathaus road network loaded from `ingolstadt_rathaus.sumocfg`*

### Overpass Turbo - OSM Data Extraction
<p align="center">
  <img src="Docs/img/screenshots/overpass_turbo.jpg" alt="Overpass Turbo Query" width="800">
</p>

*Overpass Turbo query extracting road network and building data from OpenStreetMap*

---

## ✨ Key Contributions

### Extensions Developed

| Feature | Description |
|---------|-------------|
| 🗺️ Regional Maps | Simulation scenes for Ingolstadt, Munich, Eichstätt, Geisenfeld, Frankfurt |
| 🔗 SUMO-OSM Integration | Seamless integration of SUMO traffic data with OpenStreetMap |
| 🐛 Bug Fixes | PhysX mesh collider fixes for short road segments |
| ⚙️ Error Handling | Enhanced `SumoStreetImporter.cs` for robust SUMO-Unity integration |
| 📐 Coordinate Fixes | Resolved `.net.xml` generation errors due to street coordinate collisions |

### Core Features (Inherited)

- 🗺️ Map and artificial traffic creation
- 🎮 Input/output management for teleoperated driving
- 📊 Logging system and replay feature
- 📡 Sensor simulation
- 👥 Multiplayer support
- 📋 User study mode
- 🔌 Addon system

---

## 🛠️ Technical Stack

| Technology | Purpose |
|------------|---------|
| **Unity 2019.4.0f1** | 3D simulation environment |
| **SUMO 1.5** | Traffic simulation |
| **OpenStreetMap** | Geographic data source |
| **Overpass Turbo** | OSM data extraction |
| **C#** | Primary programming language |
| **TraCI** | SUMO-Unity communication |

---

## 📋 System Requirements

| Component | Minimum | Recommended |
|-----------|---------|-------------|
| **OS** | Windows 10 / Linux | Windows 10/11 / Linux |
| **CPU** | Intel i5 / AMD Ryzen 5 | Intel i7 / AMD Ryzen 7 |
| **RAM** | 8 GB | 16 GB |
| **GPU** | Dedicated GPU with 2GB VRAM | NVIDIA GTX 1060 or better |
| **Storage** | 10 GB free space | 20 GB free space (SSD) |

---

## 🚀 Quick Start

### Prerequisites

| Software | Version | Download |
|----------|---------|----------|
| Unity Hub | Latest | [Download](https://unity.com/download) |
| Unity Editor | 2019.4.0f1 | Via Unity Hub Archive |
| SUMO | 1.5 | [Download](https://sumo.dlr.de/docs/Downloads.php) |
| Git | Latest | [Download](https://git-scm.com/downloads) |

### Installation

```bash
# Clone the repository
git clone https://github.com/ishanbharadava-rgb/OpenROUTS3D-Ingolstadt.git

# Navigate to project
cd OpenROUTS3D-Ingolstadt
```

### Running the Simulation

1. Open Unity Hub → **Add project from disk** → Select cloned folder
2. Wait for Unity to import assets (10-15 minutes first time)
3. Press **Play ▶️** button
4. Click **Load** → Select a map (e.g., `ingolstadt region`)
5. Drive using keyboard/mouse or steering wheel

> [!TIP]
> If errors occur, delete `Packages/manifest.json` and restart Unity.

---

## 🗺️ Available Maps

| Map | Description |
|-----|-------------|
| `ingolstadt region` | Greater Ingolstadt area |
| `Eichstaett` | Eichstätt city |
| `Geisenfeld` | Geisenfeld town |
| `Frankfurtcenter` | Frankfurt city center |
| `AmpelDemo` | Traffic light demo |
| `FussgaengerRadfahrerDemo2` | Pedestrian/cyclist demo |

---

## 🔧 Creating Custom Maps

### Using Overpass Turbo

1. Go to [overpass-turbo.eu](https://overpass-turbo.eu)
2. Navigate to your desired region
3. Run this query:

```
[out:xml][timeout:120];
(
  way["highway"~"^(motorway|trunk|primary|secondary|tertiary|residential|service)$"]({{bbox}});
  way["building"]({{bbox}});
);
(._;>;);
out body;
```

4. Export as raw OSM data
5. Convert to SUMO network:

```bash
netconvert --osm-files your_map.osm -o your_map.net.xml
```

---

## 📚 Reference Paper

This project builds upon the original OpenROUTS3D framework:

```bibtex
@inproceedings{Neumeier2019,
  title     = {Yet Another Driving Simulator OpenROUTS3D: The Driving Simulator for Teleoperated Driving},
  author    = {Neumeier, Stefan and Höpp, Manuel and Facchi, Christian},
  booktitle = {IEEE International Conference on Connected Vehicles and Expo (ICCVE)},
  year      = {2019},
  doi       = {10.1109/ICCVE45908.2019.8965037}
}
```

---

## 👨‍🎓 Author

<table>
  <tr>
    <td align="center">
      <b>Ishan Bharadava</b><br>
      M.Eng. Student<br>
      Automated Driving & Vehicle Safety<br>
      Technische Hochschule Ingolstadt<br><br>
      <a href="https://www.linkedin.com/in/ishan-bharadava/">
        <img src="https://img.shields.io/badge/LinkedIn-Connect-blue?style=flat&logo=linkedin" alt="LinkedIn">
      </a>
      <a href="https://github.com/ishanbharadava-rgb">
        <img src="https://img.shields.io/badge/GitHub-Follow-black?style=flat&logo=github" alt="GitHub">
      </a>
    </td>
  </tr>
</table>

### Supervisors

- **Prof. Dr. Andreas Festag** - THI
- **Prof. Dr. Christian Facchi** - THI
- **Silas Lobo** - CARISSMA

---

## 🏛️ Institution

<p align="center">
  <a href="https://www.thi.de/en/research/carissma/">
    <img src="https://img.shields.io/badge/THI-CARISSMA-blue?style=for-the-badge" alt="THI CARISSMA">
  </a>
</p>

<p align="center">
  <b>Technische Hochschule Ingolstadt</b><br>
  CARISSMA - Center of Automotive Research on Integrated Safety Systems and Measurement Area<br>
  Car2X Laboratory
</p>

---

## 📄 License

This project is licensed under the **GNU General Public License v3.0** - see the [LICENSE](LICENSE) file for details.

### External Libraries

| Library | License |
|---------|---------|
| [Triangle.NET](https://github.com/Geri-Borbas/Triangle.NET) | MIT |
| [csDelaunay](https://github.com/PouletFrit/csDelaunay) | MIT |

---

## 🙏 Acknowledgments

- **Dr. Stefan Neumeier** - Original OpenROUTS3D developer
- **Car2X Team** at THI for guidance and support
- **CARISSMA** research center
- **OpenStreetMap** contributors
- **SUMO** development team at DLR

---

<p align="center">
  <b>⭐ If you find this project useful, please consider giving it a star!</b>
</p>

<p align="center">
  <i>This project is part of my Master's thesis at THI (2025-2026)</i>
</p>
