# 💬 Notification System in C# (OOP Practice)

## 📘 Description
This project demonstrates the use of **Dependency Inversion Principle (DIP)** in C# using **interfaces** and **dependency injection**.  
It shows how to send notifications (Email, SMS, Push) through a common interface, promoting **loose coupling** and **flexible code design**. 🚀

---

## 🛠️ Features
- Implements **Dependency Inversion Principle (DIP)**
- Uses **interfaces** to achieve loose coupling
- Demonstrates **Dependency Injection** through constructors
- Supports multiple notification types:
  - 📧 Email Notification
  - 📱 SMS Notification
  - 🔔 Push Notification

---

## 💡 Concept Overview
In this project:
- `INotification` → Interface defining the `send()` method
- `EmailNotification`, `SMSNotification`, `PushNotification` → Classes implementing the interface
- `NotificationService` → Uses dependency injection to send messages without being tightly coupled to any specific notification type

This ensures that adding a **new notification type** doesn’t require changing the existing service logic.

---

## 🧮 Example Output
email sent : Hello via Email!
email sent : Hello via SMS!
email sent : Hello via Push!


---

## 🧑‍💻 How to Run
1. Copy the code into a file named **Notification_System.cs**
2. Open the file in **Visual Studio** or **VS Code**
3. Run the program using **C# compiler** or `dotnet run`

---

## 🏷️ Project Type
C# Console Application — Object-Oriented Programming (OOP) Practice

---

## 🌟 Author
👩‍💻 **Monisha Ishwar Moger**  
📬 Passionate about learning .NET and OOP design principles
