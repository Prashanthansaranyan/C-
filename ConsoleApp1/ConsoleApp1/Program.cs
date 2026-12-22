using System;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;
//Console.WriteLine("Enter your first name:");
//string firstName = Console.ReadLine();

//Console.WriteLine("Enter your last name:");
//string lastName = Console.ReadLine();

//Console.WriteLine("****************");
//Console.WriteLine("my info");  
//Console.WriteLine("****************");
//Console.WriteLine("firstName:" +firstName);
//Console.WriteLine("lastName:"+lastName);
//Console.WriteLine($"firstName: {13+3}");
//Console.WriteLine($"lastName: {10-2}");
//Console.WriteLine("****************");

//Console.OutputEncoding = Encoding.UTF8;



//Console.WriteLine("உங்கள் முதல் பெயரை உள்ளிடுங்கள்:");
// string firstName = Console.ReadLine();

//Console.WriteLine("உங்கள் கடைசி பெயரை உள்ளிடவும்:");
// string lastName = Console.ReadLine();

// Console.WriteLine("****************");
// Console.WriteLine("என் தகவல்கள்");
// Console.WriteLine("****************");
// Console.WriteLine("முதல் பெயர்" + firstName);
// Console.WriteLine("கடைசிப் பெயர்" + lastName);
// Console.WriteLine("****************");


Console.Write("\n");
Console.Write("My Profile\n");
Console.Write("\n");
Console.Write("Enter Your FirstName: ");
string firstName = Console.ReadLine();
Console.Write("Enter Your LastName: ");
string lastName = Console.ReadLine();
Console.Write("Enter your Date of Birth: ");
DateTime dob = DateTime.Parse(Console.ReadLine());
Console.Write("Enter your Address: ");
string address = Console.ReadLine();
Console.Write("Enter your Telephone Number: ");
string tp = Console.ReadLine();
Console.Write("Enter gender: ");
string gender = Console.ReadLine();
Console.Write("Enter your NIC number: ");
string nic = Console.ReadLine(); 

Console.WriteLine("");
Console.WriteLine("Show My Details");
Console.WriteLine($"first name is: {firstName}");
Console.WriteLine($"last name is: {lastName}");
Console.WriteLine($"date of birth is: {dob}");
Console.WriteLine($"address is: {address}"); 
Console.WriteLine($"telephone number is: {tp}");
Console.WriteLine($"gender is: {gender}");
Console.WriteLine($"NIC number is: {nic}");
Console.WriteLine("");
Console.WriteLine($"SUM: {1 + 3}");
Console.Write("**************************\n");