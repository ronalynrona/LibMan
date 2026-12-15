using System;
using System.Collections.Generic;

// PARENT CLASS
class Transaction
{
public int transactionID;
public double totalAmount;

public Transaction(int id)
{
transactionID = id;
totalAmount = 0;
}
}

// BORROWER CLASS
class Borrower
{
public int borrowerID;
public string fullName;

public Borrower(int id, string name)
{
borrowerID = id;
fullName = name;
}
}

// BOOK COPY CLASS
class BookCopy
{
public int copyID;
public string bookTitle;
public bool isAvailable;

public BookCopy(int id, string title)
{
copyID = id;
bookTitle = title;
isAvailable = true;
}
}

// BORROW TRANSACTION CLASS
// Inherits from Transaction
class BorrowTransaction : Transaction
{
// Attributes
public int borrowerID;
public DateTime borrowingDate;
public DateTime dueDate;
public DateTime? returnDate;
public double borrowingFee;
public string status;

// Associated Objects
public Borrower borrower;
public BookCopy bookCopy;

// Constructor
public BorrowTransaction(
int transactionID,
Borrower borrower,
BookCopy bookCopy,
DateTime borrowingDate,
DateTime dueDate
) : base(transactionID)
{
this.borrower = borrower;
this.bookCopy = bookCopy;

borrowerID = borrower.borrowerID;
this.borrowingDate = borrowingDate;
this.dueDate = dueDate;

returnDate = null;
borrowingFee = 0;
status = "Borrowed";
}

// METHOD 1: CREATE BORROWING
public static BorrowTransaction CreateBorrowing(
int transactionID,
Borrower borrower,
BookCopy bookCopy
)
{
Console.WriteLine("\n===== CREATE BORROWING =====");

if (!bookCopy.isAvailable)
{
Console.WriteLine("Book is currently unavailable!");
return null;
}

DateTime borrowDate = DateTime.Today;
DateTime due = borrowDate.AddDays(7);

BorrowTransaction transaction = new BorrowTransaction(
transactionID,
borrower,
bookCopy,
borrowDate,
due
);

bookCopy.isAvailable = false;

Console.WriteLine("\nBorrowing successfully created!");
Console.WriteLine("Transaction ID: " + transactionID);
Console.WriteLine("Borrower: " + borrower.fullName);
Console.WriteLine("Book: " + bookCopy.bookTitle);
Console.WriteLine("Borrowing Date: " + borrowDate.ToShortDateString());
Console.WriteLine("Due Date: " + due.ToShortDateString());
Console.WriteLine("Status: " + transaction.status);

return transaction;
}

// METHOD 2: PROCESS RETURN
public void ProcessReturn()
{
Console.WriteLine("\n===== PROCESS BOOK RETURN =====");

if (status == "Returned")
{
Console.WriteLine("This book has already been returned!");
return;
}

returnDate = DateTime.Today;

borrowingFee = CalculateTotal();

status = "Returned";

bookCopy.isAvailable = true;

Console.WriteLine("\nBook successfully returned!");
Console.WriteLine("Book Title: " + bookCopy.bookTitle);
Console.WriteLine("Return Date: " + returnDate.Value.ToShortDateString());
Console.WriteLine("Borrowing Fee: PHP " + borrowingFee);
Console.WriteLine("Status: " + status);
}

// METHOD 3: CALCULATE TOTAL
public double CalculateTotal()
{
double feePerDay = 5.00;

DateTime actualReturnDate = returnDate ?? DateTime.Today;

int overdueDays = (actualReturnDate.Date - dueDate.Date).Days;

if (overdueDays > 0)
{
totalAmount = overdueDays * feePerDay;
}
else
{
totalAmount = 0;
}

return totalAmount;
}

// DISPLAY TRANSACTION
public void DisplayTransaction()
{
Console.WriteLine("\n===== TRANSACTION DETAILS =====");

Console.WriteLine("Transaction ID: " + transactionID);
Console.WriteLine("Borrower ID: " + borrowerID);
Console.WriteLine("Borrower Name: " + borrower.fullName);
Console.WriteLine("Book Title: " + bookCopy.bookTitle);
Console.WriteLine("Borrowing Date: " + borrowingDate.ToShortDateString());
Console.WriteLine("Due Date: " + dueDate.ToShortDateString());

Console.WriteLine(
"Return Date: " +
(returnDate.HasValue
? returnDate.Value.ToShortDateString()
: "Not yet returned")
);

Console.WriteLine("Borrowing Fee: PHP " + borrowingFee);
Console.WriteLine("Status: " + status);
}
}

// MAIN PROGRAM
class Program
{
static void Main(string[] args)
{
List<BorrowTransaction> transactions =
new List<BorrowTransaction>();

Borrower borrower = new Borrower(101, "Juan Dela Cruz");

BookCopy book = new BookCopy(201, "Introduction to C#");

int choice;
int transactionID = 1;

do
{
Console.WriteLine("\n================================");
Console.WriteLine(" LIBRARY MANAGER");
Console.WriteLine("================================");
Console.WriteLine("1. Create Borrowing");
Console.WriteLine("2. Process Return");
Console.WriteLine("3. Calculate Total Fee");
Console.WriteLine("4. View Transactions");
Console.WriteLine("5. Exit");
Console.WriteLine("================================");

Console.Write("Enter your choice: ");

if (!int.TryParse(Console.ReadLine(), out choice))
{
Console.WriteLine("Please enter a valid number!");
choice = 0;
continue;
}

switch (choice)
{
case 1:

BorrowTransaction newTransaction =
BorrowTransaction.CreateBorrowing(
transactionID,
borrower,
book
);

if (newTransaction != null)
{
transactions.Add(newTransaction);
transactionID++;
}

break;

case 2:

if (transactions.Count == 0)
{
Console.WriteLine("No borrowing transactions found!");
break;
}

Console.Write("Enter Transaction ID: ");

if (!int.TryParse(Console.ReadLine(), out int returnID))
{
Console.WriteLine("Invalid Transaction ID!");
break;
}

BorrowTransaction returnTransaction =
transactions.Find(t => t.transactionID == returnID);

if (returnTransaction != null)
{
returnTransaction.ProcessReturn();
}
else
{
Console.WriteLine("Transaction not found!");
}

break;

case 3:

if (transactions.Count == 0)
{
Console.WriteLine("No transactions available!");
break;
}

foreach (BorrowTransaction t in transactions)
{
Console.WriteLine(
"Transaction ID: " + t.transactionID
);

Console.WriteLine(
"Total Fee: PHP " + t.CalculateTotal()
);
}

break;

case 4:

if (transactions.Count == 0)
{
Console.WriteLine("No transactions available!");
}
else
{
foreach (BorrowTransaction t in transactions)
{
t.DisplayTransaction();
}
}

break;

case 5:

Console.WriteLine("Thank you for using Library Manager!");
break;

default:

Console.WriteLine("Invalid choice!");
break;
}

} while (choice != 5);
}
}
