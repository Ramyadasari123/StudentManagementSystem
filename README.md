# 🎓 Student Management System (Windows Forms)

## 📌 Project Overview

The **Student Management System** is a desktop application developed using **C# Windows Forms**.
It allows users to perform CRUD operations (Create, Read, Update, Delete) on student records stored in a SQL Server database.

---

## 🎯 Features

* ✅ Add new student records
* ✏️ Update existing student details
* 🔍 Search student by ID
* 📋 Retrieve and display student data
* ❌ Clear input fields
* 🔢 Auto-generate latest student ID

---

## 🛠️ Technologies Used

* 💻 C#
* 🖥️ Windows Forms
* 🗄️ SQL Server
* 🔗 ADO.NET (SqlConnection, SqlCommand, SqlDataAdapter)
* ⚙️ Stored Procedures

---

## ⚙️ How It Works

* The application connects to **SQL Server** using a connection string
* Uses **ADO.NET** to execute SQL queries and stored procedures
* Data is inserted, updated, and retrieved using **SqlCommand and parameters**
* Data is fetched using **DataSet and SqlDataAdapter**
* User interacts with the system through Windows Forms UI

---

## 🚀 How to Run the Project

1. Clone the repository:

   ```bash
   git clone https://github.com/Ramyadasari123/StudentManagementSystem.git
   ```

2. Open the project in **Visual Studio**

3. Configure database connection in:

   ```csharp
   SqlConnection con = new SqlConnection("your_connection_string");
   ```

4. Make sure SQL Server is running and database is created

5. Run the application (F5)

---

## 🧠 Key Learning

* Implemented CRUD operations using ADO.NET
* Learned database connectivity with SQL Server
* Used stored procedures for secure database operations
* Understood event-driven programming in Windows Forms

---

## 📈 Future Enhancements

* Add DataGridView for better UI
* Implement search filters and sorting
* Add validation for input fields
* Convert to web-based application

---

## 👩‍💻 Author

**Ramya Dasari**
Aspiring .NET Developer

---

## ⭐ Conclusion

This project demonstrates strong understanding of:

* Database connectivity
* CRUD operations
* ADO.NET concepts
* Windows Forms application development

👉 This application can be extended into a full-stack system with web integration.
