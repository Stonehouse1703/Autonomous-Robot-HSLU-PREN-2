## 📌 Project Overview
This project was developed as part of the **Product Development 2 (PREN 2)** module at the Lucerne University of Applied Sciences and Arts (HSLU).  
The goal was to build an autonomous robot capable of navigating a predefined road network (graph) and reaching a specified target node — even when obstacles, blocked nodes, or missing paths are present.

The main focus was on **software development and integration**, combining sensor data, drive control, and artificial intelligence to achieve reliable navigation.

[🎥 Watch Demo Video](images/Demo.mp4)


---

## 🎯 Task Description
The track consisted of **nodes** connected by **lines** (edges).  
Before each run, referees would change the environment **without the robot having prior knowledge** of these modifications.  
This meant the graph was **not fully known** in advance and had to be explored during operation.

Key challenges:
- **Pylons (cones) on nodes**  
  - Indicate a **blocked node**.  
  - Must **not be touched or driven onto**.  
  - The robot must detect and avoid them.

- **Obstacles on lines**  
  - Placed directly on the path between two nodes.  
  - Cannot simply be bypassed or pushed away.  
  - Must be **picked up** and **placed back at exactly the same position** (±20 mm tolerance).

- **Missing lines**  
  - Some connections were removed before the run.  
  - Only lines marked with tape were drivable.  
  - Missing lines had to be detected and avoided.

The task was to find and execute the **fastest possible route** from the start node to a specified target node (A, B, or C), following all rules.

---

## 💡 Core Programming Concepts
- Development of **control software** that processes sensor input and makes movement decisions in real time.
- Integration of a **YOLO-based object detection system** to reliably identify pylons, obstacles, lines, and nodes.
- Implementation of a **Greedy navigation algorithm** that:
  - Performs a 360° scan at each node.
  - Selects the **locally optimal** path to the goal.
  - Detects and avoids dead ends.
- **Modular software structure** with:
  - **Detection** (YOLO + sensors)
  - **Navigation** (algorithm)
  - **Control** (motor handling)
- Extensive **unit testing** and **real-world trials** to ensure robustness.

---

## 🔄 Run Sequence
1. **Preparation**  
   - Select target node (A, B, or C) via switch.  
   - Place robot in the start zone (30×30 cm).

2. **Environment Analysis**  
   - Camera and sensors scan for lines, nodes, obstacles, and pylons.  
   - Missing lines are ignored.  
   - Pylons block nodes completely.  
   - Obstacles are detected and picked up.

3. **Navigation**  
   - The Greedy algorithm chooses the next best path.  
   - The robot moves node by node toward the target.

4. **Obstacle Handling**  
   - Obstacle is lifted.  
   - Robot drives onto the node.  
   - Obstacle is **placed back in the exact same position**.

5. **Goal Reached**  
   - Robot stops within a 30 cm diameter circle around the target node.  
   - A visual or acoustic signal indicates completion.

---

## 🚀 Project Goals
The programming aimed to ensure that:
- The robot could navigate **fully autonomously** from start to goal.
- Changes in the road network were **detected and reacted to dynamically**.
- Obstacles were handled correctly, strictly following the competition rules.
- **Software and hardware** worked together seamlessly.
