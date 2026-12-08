# Bounce Quest 3D

## Project Overview
Bounce Quest 3D is a 3D reinforcement learning game developed using Unity and ML-Agents. The main objective is to control a ball that collects five randomly spawned stars, jumps over obstacles, and reaches the finish point.

The project includes both Human Mode and AI Mode.

## Features
- 3D environment with walls and obstacles
- Five randomly spawned collectible stars
- Human-controlled gameplay
- AI-controlled gameplay using a trained reinforcement learning agent
- Automatic jumping over low walls in AI Mode
- Third-person camera
- Finish point and win condition

## AI Implementation
The AI agent was developed using Unity ML-Agents and trained with the Proximal Policy Optimization (PPO) algorithm.

The agent learns to:
1. Navigate through the environment.
2. Detect and avoid obstacles.
3. Collect all five stars.
4. Jump over low walls.
5. Reach the finish point.

The trained model is exported as an ONNX file and used for AI inference in Unity.

## Technologies Used
- Unity 3D
- C#
- Unity ML-Agents
- Python
- PyTorch
- PPO Reinforcement Learning
- ONNX
- TensorBoard

## Controls

| Key | Action |
|---|---|
| 1 | Human Mode |
| 2 | AI Mode |
| W / A / S / D | Move the ball |
| Arrow Keys | Move the ball |
| Space | Jump (Human Mode) |

## How to Run
1. Clone or download this repository.
2. Open the project using Unity Hub.
3. Open the main scene in `Assets/Scenes`.
4. Press Play.
5. Select Human Mode or AI Mode using the keyboard.

## Project Goal
The goal of this project is to demonstrate how reinforcement learning can train an AI agent to navigate a 3D environment, collect objects, overcome obstacles, and complete a task.

---

**Author:** Baterdene Ganjiguur  
**Project:** Individual Reinforcement Learning Project
