using System;
using System.Collections.Generic;

class Borrower
{
// Borrower Attributes
public int borrowerID;
public string fullName;
public string contactNumber;
public string address;

// Constructor
public Borrower(int id, string name, string contact, string addr)
{
borrowerID = id;
fullName = name;
contactNumber = contact;
address = addr;
}

// Register Borrower
public static Borrower RegisterBorrower()
{
Console.WriteLine("\n===== REGISTER BORROWER =====");

Console.Write("Enter Borrower ID: ");
int id = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter Full Name: ");
string name = Console.ReadLine();

Console.Write("Enter Contact Number: ");
string contact = Console.ReadLine();

Console.Write("Enter Address: ");
string address = Console.ReadLine();

Console.WriteLine("\nBorrower successfully registered!");

return new Borrower(id, name, contact, address);
}

// Update Borrower
public void UpdateBorrower()
{
Console.WriteLine("\n===== UPDATE BORROWER =====");

Console.Write("Enter New Full Name: ");
fullName = Console.ReadLine();

Console.Write("Enter New Contact Number: ");
contactNumber = Console.ReadLine();

Console.Write("Enter New Address: ");
address = Console.ReadLine();

Console.WriteLine("\nBorrower information successfully updated!");
}

// Display Borrower Information
public void DisplayBorrower()
{
Console.WriteLine("\n===== BORROWER INFORMATION =====");
Console.WriteLine("Borrower ID: " + borrowerID);
Console.WriteLine("Full Name: " + fullName);
Console.WriteLine("Contact Number: " + contactNumber);
Console.WriteLine("Address: " + address);
}

// View Borrowing History
public void ViewBorrowingHistory(List<BorrowTransaction> transactions)
{
Console.WriteLine("\n===== BORROWING HISTORY =====");

bool found = false;

foreach (BorrowTransaction transaction in transactions)
{
if (transaction.borrowerID == borrowerID)
{
Console.WriteLine("Book Title: " + transaction.bookTitle);
Console.WriteLine("Borrow Date: " + transaction.borrowDate);
Console.WriteLine("Return Date: " + transaction.returnDate);
Console.WriteLine("---------------------------");

found = true;
}
}

if (!found)
{
Console.WriteLine("No borrowing history found.");
}
}
}

// Borrow Transaction Class
class BorrowTransaction
{
public int transactionID;
public int borrowerID;
public string bookTitle;
public string borrowDate;
public string returnDate;

public BorrowTransaction(int transID, int bID, string title,
string borrow, string returnD)
{
transactionID = transID;
borrowerID = bID;
bookTitle = title;
borrowDate = borrow;
returnDate = returnD;
}
}

// Main Program
class Program
{
static void Main(string[] args)
{
List<Borrower> borrowers = new List<Borrower>();
List<BorrowTransaction> transactions =
new List<BorrowTransaction>();

int choice;

do
{
Console.WriteLine("\n================================");
Console.WriteLine(" LIBRARY MANAGER");
Console.WriteLine("================================");
Console.WriteLine("1. Register Borrower");
Console.WriteLine("2. Update Borrower");
Console.WriteLine("3. View Borrower Information");
Console.WriteLine("4. Add Borrowing Transaction");
Console.WriteLine("5. View Borrowing History");
Console.WriteLine("6. Exit");
Console.WriteLine("================================");

Console.Write("Enter your choice: ");
choice = Convert.ToInt32(Console.ReadLine());

switch (choice)
{
case 1:
Borrower newBorrower = Borrower.RegisterBorrower();
borrowers.Add(newBorrower);
break;

case 2:
Console.Write("Enter Borrower ID: ");
int updateID = Convert.ToInt32(Console.ReadLine());

Borrower updateBorrower = borrowers.Find(
b => b.borrowerID == updateID);

if (updateBorrower != null)
{
updateBorrower.UpdateBorrower();
}
else
{
Console.WriteLine("Borrower not found!");
}
break;

case 3:
Console.Write("Enter Borrower ID: ");
int viewID = Convert.ToInt32(Console.ReadLine());

Borrower viewBorrower = borrowers.Find(
b => b.borrowerID == viewID);

if (viewBorrower != null)
{
viewBorrower.DisplayBorrower();
}
else
{
Console.WriteLine("Borrower not found!");
}
break;

case 4:
Console.WriteLine("\n===== ADD BORROWING TRANSACTION =====");

Console.Write("Enter Transaction ID: ");
int transID = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter Borrower ID: ");
int borrowerID = Convert.ToInt32(Console.ReadLine());

Borrower borrower = borrowers.Find(
b => b.borrowerID == borrowerID);

if (borrower == null)
{
Console.WriteLine("Borrower not found!");
break;
}

Console.Write("Enter Book Title: ");
string title = Console.ReadLine();

Console.Write("Enter Borrow Date: ");
string borrowDate = Console.ReadLine();

Console.Write("Enter Return Date: ");
string returnDate = Console.ReadLine();

transactions.Add(new BorrowTransaction(
transID, borrowerID, title,
borrowDate, returnDate));

Console.WriteLine(
"\nBorrowing transaction successfully added!");
break;

case 5:
Console.Write("Enter Borrower ID: ");
int historyID = Convert.ToInt32(Console.ReadLine());

Borrower historyBorrower = borrowers.Find(
b => b.borrowerID == historyID);

if (historyBorrower != null)
{
historyBorrower.ViewBorrowingHistory(transactions);
}
else
{
Console.WriteLine("Borrower not found!");
}
break;

case 6:
Console.WriteLine("\nThank you for using Library Manager!");
break;

default:
Console.WriteLine("Invalid choice! Please try again.");
break;
}

} while (choice != 6);
}
}
