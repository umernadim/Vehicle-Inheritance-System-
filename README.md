# 🚗 Vehicle Inheritance System (C#)

## 📘 Overview

This C# console application demonstrates the use of **Object-Oriented Programming (OOP)** principles — including **Abstraction**, **Inheritance**, **Encapsulation**, and **Polymorphism** — through a simple vehicle management system.
The program defines a base abstract class called **`Vehicle`** and extends it into two specific vehicle types: **`Car`** and **`Motorcycle`**.
Each vehicle behaves differently when starting the engine and driving, showing how shared logic can be customized through inheritance.

---

## 🧠 Concepts Covered

* **Abstract Classes** – Define a blueprint for all vehicle types.
* **Inheritance** – Share common properties like `make`, `model`, `year`, and `color` across all derived classes.
* **Polymorphism** – Allow different vehicle types to respond uniquely to the same method calls (`StartEngine()` and `Drive()`).
* **Encapsulation** – Protect class data and control how it’s accessed or modified.

---

## 🏗️ Class Structure

### **Vehicle (Abstract Base Class)**

Defines shared properties (`make`, `model`, `year`, `color`) and contains:

* An **abstract method** `StartEngine()` that must be implemented by subclasses.
* A **virtual method** `Drive()` that can be overridden for custom behavior.

### **Car (Derived Class)**

* Inherits from `Vehicle`.
* Adds a `doors` property.
* Implements unique versions of `StartEngine()` and `Drive()` showing a smoother driving experience.

### **Motorcycle (Derived Class)**

* Inherits from `Vehicle`.
* Adds a `handlebars` property.
* Implements its own `StartEngine()` behavior but uses the base `Drive()` method.

---

## 🧩 Program Flow

1. A list of vehicles is created, including both a car and a motorcycle.
2. Each vehicle starts its engine and drives a given distance.
3. Demonstrates **runtime polymorphism** — each object responds according to its actual class type.

---

## 💻 Example Output

```
The car's engine starts with a low humm.
The car drives smoothly for 50 miles.

The motorcycle roars to life.
Driving 50 miles.
```

---

## 🎯 Learning Outcomes

Through this project, you will:

* Understand **abstraction** and how it defines general templates.
* See **inheritance** in action through class hierarchies.
* Practice **method overriding** for **polymorphism**.
* Apply **encapsulation** to manage object data securely.

---

## 👨‍💻 Author

**Muhammad Umer**
A passionate learner and developer exploring **C#**, **OOP**, and **software design principles** through real-world coding examples.
Committed to writing clean, modular, and maintainable code while deepening practical programming skills.

