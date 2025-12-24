//AND (&&) and OR (||) logical operators

//AND
//true && true => true
//true && false => false 
//false && true => false
//false && false => false

string username, password; //username: admin //pasword: admin1234

Console.WriteLine("enter username");
username = Console.ReadLine();

Console.WriteLine("Enter the pasword:");
password = Console.ReadLine();

//OR
//true || true => true
//true || false => false 
//false || true => false
//false || false => false

if (username != "admin" || password != "admin1234") //!= NOT
{
	Console.WriteLine("Invalid user credentials");
}
else
{
	Console.WriteLine("Welcome!");
}


//if(username =="admin" &&  password == "admin1234")
//{
//	Console.WriteLine("welcome!");
//}
//else
//{
//	Console.WriteLine("Invalid user credentials");
//}