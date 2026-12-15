using System;
using System.Collections.Generic;

// BOOK CLASS
class Book
{
public int bookID;
public string bookTitle;
public int categoryID;

public Book(int id, string title, int catID)
{
bookID = id;
bookTitle = title;
categoryID = catID;
}
}

// CATEGORY CLASS
class Category
{
// Attributes
public int categoryID;
public string categoryName;
public string description;

// Constructor
public Category(int id, string name, string desc)
{
categoryID = id;
categoryName = name;
description = desc;
}

// METHOD 1: ADD CATEGORY
public static void AddCategory(List<Category> categories)
{
Console.WriteLine("\n===== ADD CATEGORY =====");

Console.Write("Enter Category ID: ");
int id = Convert.ToInt32(Console.ReadLine());

// Check duplicate ID
if (categories.Exists(c => c.categoryID == id))
{
Console.WriteLine("Category ID already exists!");
return;
}

Console.Write("Enter Category Name: ");
string name = Console.ReadLine();

Console.Write("Enter Description: ");
string desc = Console.ReadLine();

Category newCategory = new Category(id, name, desc);

categories.Add(newCategory);

Console.WriteLine("\nCategory successfully added!");
}

// METHOD 2: UPDATE CATEGORY
public static void UpdateCategory(List<Category> categories)
{
Console.WriteLine("\n===== UPDATE CATEGORY =====");

Console.Write("Enter Category ID: ");
int id = Convert.ToInt32(Console.ReadLine());

Category category = categories.Find(
c => c.categoryID == id
);

if (category != null)
{
Console.Write("Enter New Category Name: ");
category.categoryName = Console.ReadLine();

Console.Write("Enter New Description: ");
category.description = Console.ReadLine();

Console.WriteLine("\nCategory successfully updated!");
}
else
{
Console.WriteLine("Category not found!");
}
}

// METHOD 3: DELETE CATEGORY
public static void DeleteCategory(
List<Category> categories,
List<Book> books)
{
Console.WriteLine("\n===== DELETE CATEGORY =====");

Console.Write("Enter Category ID: ");
int id = Convert.ToInt32(Console.ReadLine());

Category category = categories.Find(
c => c.categoryID == id
);

if (category != null)
{
bool hasBooks = books.Exists(
b => b.categoryID == id
);

if (hasBooks)
{
Console.WriteLine(
"Cannot delete! This category is associated with existing books."
);
return;
}

categories.Remove(category);

Console.WriteLine("\nCategory successfully deleted!");
}
else
{
Console.WriteLine("Category not found!");
}
}

// METHOD 4: DISPLAY CATEGORIES
public static void ViewCategories(List<Category> categories)
{
Console.WriteLine("\n===== CATEGORY LIST =====");

if (categories.Count == 0)
{
Console.WriteLine("No categories available.");
return;
}

foreach (Category category in categories)
{
Console.WriteLine("----------------------------");
Console.WriteLine("Category ID: " + category.categoryID);
Console.WriteLine("Category Name: " + category.categoryName);
Console.WriteLine("Description: " + category.description);
}
}
}

// MAIN PROGRAM
class Program
{
static void Main(string[] args)
{
List<Category> categories = new List<Category>();
List<Book> books = new List<Book>();

int choice;

do
{
Console.WriteLine("\n================================");
Console.WriteLine(" LIBRARY MANAGER");
Console.WriteLine("================================");
Console.WriteLine("1. Add Category");
Console.WriteLine("2. Update Category");
Console.WriteLine("3. Delete Category");
Console.WriteLine("4. View Categories");
Console.WriteLine("5. Exit");
Console.WriteLine("================================");

Console.Write("Enter your choice: ");

if (!int.TryParse(Console.ReadLine(), out choice))
{
Console.WriteLine("Invalid input! Please enter a number.");
choice = 0;
continue;
}

switch (choice)
{
case 1:
Category.AddCategory(categories);
break;

case 2:
Category.UpdateCategory(categories);
break;

case 3:
Category.DeleteCategory(categories, books);
break;

case 4:
Category.ViewCategories(categories);
break;

case 5:
Console.WriteLine(
"\nThank you for using Library Manager!"
);
break;

default:
Console.WriteLine("Invalid choice! Please try again.");
break;
}

} while (choice != 5);
}
}
