string[] name = new string[100];
int[] id = new int[100];
double[] salary = new double[100];
int count = 0; // الموجود في ال array
while (true)
{
    Console.WriteLine("1- Add Employee");
    Console.WriteLine("2- View Employees");
    Console.WriteLine("3- Search Employee");
    Console.WriteLine("4- Update Salary");
    Console.WriteLine("5- Delete Employee");
    Console.WriteLine("6- Statistics");
    Console.WriteLine("7- Exit");

    Console.WriteLine("Choose your Operation");
    int choose = Convert.ToInt32(Console.ReadLine());
    switch (choose)
    {
        //Add
        case 1:
            {
                if (count < name.Length)
                {
                    Console.WriteLine("Enter Name: ");
                    name[count] = Console.ReadLine();
                    Console.WriteLine("Enter ID: ");
                    id[count] = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter Salary: ");
                    salary[count] = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Added Successfully");
                    count++;
                }
                break;
            }
        case 2:
            {
                //View
                for (int i = 0; i < count; i++)
                {
                    Console.WriteLine("ID :" + id[i]);
                    Console.WriteLine("Name :" + name[i]);
                    Console.WriteLine("Salary :" + salary[i] + "\n");
                    Console.WriteLine("------------------------------\n");
                }
                break;
            }
        case 3:
            {       //search
                Console.WriteLine("Enter ID: ");
                int search = Convert.ToInt32(Console.ReadLine());
                if (search <= count)
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (search == id[i])
                        {


                            Console.WriteLine("ID :" + id[i]);
                            Console.WriteLine("Name :" + name[i]);
                            Console.WriteLine("Salary :" + salary[i] + "\n");

                        }
                    }
                    break;
                }
                else
                {
                    Console.WriteLine("Employee Not Found");
                    break;
                }
            }
        case 4:
            //Update Salary
            {
                Console.WriteLine("Enter ID: ");
                int search = Convert.ToInt32(Console.ReadLine());
                for (int i = 0; i < count; i++)
                {
                    if (search == id[i])
                    {
                        Console.WriteLine("Enter New Salary: ");
                        salary[i] = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Added Successfully");
                    }
                }
                break;
            }
        case 5:
            //Delete Employee
            {
                Console.WriteLine("Enter ID: ");
                int search = Convert.ToInt32(Console.ReadLine());
                for (int i = 0; i < count; i++)
                {
                    if (search == id[i])
                    {
                        for (int j = i; j < count - 1; j++)
                        {
                            name[j] = name[j + 1];
                            id[j] = id[j + 1];
                            salary[j] = salary[j + 1];
                        }
                        count--;
                        break;
                    }

                }
                break;
            }
        case 6:
            //Statistics
            {
                if (count == 0)
                {
                    Console.WriteLine("No Employees");
                    break;
                }
                else
                {
                    Console.WriteLine("Total Employees : " + count);
                    double max = salary[0]; double min = salary[0]; double avg = 0; double total = 0;
                    for (int i = 0; i < count; i++)
                    {
                        if (salary[i] > max)
                        {
                            max = salary[i];
                        }
                        if (salary[i] < min)
                        {
                            min = salary[i];
                        }
                        total += salary[i];
                        avg = total / count;
                    }
                    Console.WriteLine("Highest Salary : " + max);
                    Console.WriteLine("Lowest Salary : " + min);
                    Console.WriteLine("Average Salary : " + avg);
                    Console.WriteLine("Total Salaries : " + total);
                    break;
                }
            }
        case 7:
            {
                Console.WriteLine("Exit From Program");
                return;
            }
    }
}

