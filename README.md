# Design Patterns in C#

This repository demonstrates various design patterns implemented in C# with real-world use cases. Each folder contains a focused implementation of a pattern or a set of related patterns, along with practical scenarios to help understand how and when to use each one.

---

## 🧠 Patterns Included:

### 1. **Singleton**
- Demonstrates how to retrieve data from cache.
- Speeds up performance after the first data access.

### 2. **Sales System**
- Applies multiple patterns:
  - **Strategy**: For switching payment behavior at runtime.
  - **Simple Factory** & **Factory Method**: For creating different payment methods.
  - **Template Method**: For defining the general payment process with customizable steps.

### 3. **State Pattern**
- Explains the order lifecycle:
  - From creation, processing, shipping, to return handling.
- Transitions between states are handled using the **State Pattern**.

### 4. **Observer Pattern**
- Demonstrates usage of **delegates**.
- Implements a basic observer mechanism to notify components about changes.

### 5. **Decorator Pattern**
- Enhances request handling with multiple layers (handlers).
- Profiles the time taken per process.
- Demonstrates how to queue incoming orders.

### 6. **Builder Pattern**
- Shows how to calculate salaries using **Builder** pattern.
- Step-by-step construction of salary components.

### 7. **Command & Memento Patterns**
- Used in a product ordering system:
  - **Command**: For executing and encapsulating requests.
  - **Memento**: For implementing **Undo/Redo** functionality.
  - **MacroCommand**: For batching multiple commands.

### 8. **Chain of Responsibility**
- Models a leave request workflow:
  - From employee to manager to CEO.
- Each role either handles or passes the request.

---
Design_Pattern/
│
├── Singleton/
├── SalesSystem & Factory/
├── State_Pattern/
├── Opserver_Pattern/
├── Decorator_Pattern/
├── Builder_Pattern/
├── Command & Memento_Pattern/
├── Chain_Of_Responsibility/



## 📂 Folder Structure

---

## 🛠 Technologies Used
- C#
- .NET
- Visual Studio
- OOP Principles

---

## 📌 Notes
Each pattern is implemented with simplicity in mind and focuses on readability and practical application.

---

## 🤝 Contributing
Feel free to fork the repo, explore, and suggest improvements or new examples!

---

## 📄 License
This project is open-source and available under the MIT License.

