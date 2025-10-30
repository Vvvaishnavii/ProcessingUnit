# 🧠 ProcessingUnit — Windows ↔ VR Communication Bridge

## 🖥️ Overview
**ProcessingUnit** is a modular Windows application that acts as a **data processor** for a connected **VR client**.  
The VR device renders the visual output and can interact with UI buttons, sending input events back to the Windows app for further processing.  
This creates a complete **bi-directional communication loop** between the Windows host and the VR renderer.

---

## ⚙️ Architecture

+------------------------+ WebSocket +------------------------+
| Windows Application | <--------------------> | VR Device |
| (Processing Unit) | JSON-based Events | (Unity / Quest / etc.) |
+------------------------+ +------------------------+


**Flow Summary:**
1. The Windows app runs a **WebSocket server** (`Program.cs`) that sends processed scene data.
2. The VR device (Unity client) connects using a **WebSocket client script** (`WebSocketClient.cs`).
3. The VR device sends input events like `button_pressed` or `menu_click`.
4. The Windows app processes those inputs and responds with updated scene data in real time.

---

## 🧩 Key Features
- 🧠 Modular C# backend (no tight coupling)
- 🕹️ Unity VR client for real-time interactivity
- 🔁 Two-way WebSocket communication
- 🧾 Fully documented setup for easy integration
- 🧰 Version-controlled and extensible

---

## 🛠️ Tech Stack
| Component | Technology |
|------------|-------------|
| **Windows App** | .NET 8.0 (C#), ASP.NET Core WebSocket |
| **VR Client** | Unity (C# Script) |
| **Communication** | WebSockets (LAN or Wi-Fi) |
| **Version Control** | Git + GitHub |

---

## 🚀 Setup & Run

### 🖥️ Windows App (Processing Server)
   git clone 
   cd ProcessingUnit
Open the project in Visual Studio 6000.0.46f1 .
Build and Run the project (F5).
The WebSocket server starts at:
ws://<YOUR_PC_IP>:5000/ws

### 🥽 VR Client (Unity)
1. Add `WebSocketClient.cs` and 'VRInputManager.cs' on different Empty GameObject in your Unity project.
2. Update the `serverUrl` in the script:
WebSocketClient.cs
public string serverUrl = "ws://<YOUR_PC_IP>:5000/ws";
Enter Play Mode in Unity.
The Unity console should show:

Connecting to: ws://<YOUR_PC_IP>:5000/ws
✅ Connected to server.
📩 Received: {"type":"scene_update","payload":{"message":"Hello from server"}}
   git clone https://github.com/<your-username>/ProcessingUnit.git
   cd ProcessingUnit
