using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.Identity.Client;
using System.Reflection.Metadata;
using VisionAcademyproject.DAL;
using VisionAcademyproject.Models;

public class Program
{
    private static object context;

    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("*Vision Academy*");
        while (true)
        {
            Console.WriteLine("1. Create");
            Console.WriteLine("2. Read");
            Console.WriteLine("3. Update");
            Console.WriteLine("4. Delete");
            Console.WriteLine("0. Exit\n");
            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateMenuShow();
                    break;
                case "2":
                    ReadMenuShow();
                    break;
                case "3":
                    UpdateMenuShow();
                    break;
                case "4":
                    DeleteMenuShow();
                    break;
                case "0":
                    Console.WriteLine("exiting...");
                    return;
                default:
                    Console.WriteLine("Incorrect choice. 1-4 or 0 for exit");
                    break;
            }
        }
    }

    private static void DeleteMenuShow()
    {
        throw new NotImplementedException();
    }

    #region MenuShows Sections
    public static void CreateMenuShow()
    {

        Console.WriteLine("Create in which table?");
        Console.WriteLine( @"1) Regitrations
            2)Contacts
            3)Courses
            4)Blogs
            5)Infos");

        Console.WriteLine("0 - Exit");
        Console.Write("Choice: ");
        string choice = Console.ReadLine();
        Console.WriteLine();

        switch (choice)
        {
            case "1":
                Console.Write("Name: ");
                string rn = Console.ReadLine();
                Console.WriteLine("Surname: ");
                string rs= Console.ReadLine();
                Console.Write("Email: ");
                string re = Console.ReadLine();
                Console.Write("PhoneNumber: ");
                string rp = Console.ReadLine();
                Console.Write("LanguageLevel: ");
                string rl = Console.ReadLine();
                Console.WriteLine("Group: ");
                string rg = Console.ReadLine();
                Console.WriteLine("Status: ");
                string rst = Console.ReadLine();

                Add(new Registration
                {
                    Name = rn,
                    Surname = rs,
                    Email=re,
                    PhoneNumber = rp,
                    LanguageLevel=rl,
                    Group=rg,
                    Status=rst,
                }
                );
                break;

            case "2":
                Console.WriteLine("Mobile: ");
                string cm = Console.ReadLine();
                Console.WriteLine("Email: ");
                string ce = Console.ReadLine();
                Console.WriteLine("Address: ");
                string ca = Console.ReadLine();

                Add(new Contact
                {
                    Mobile = cm,
                    Email = ce,
                    Address = ca,
                });
                break;

                case "3":
                Console.WriteLine("CourseName: ");
                string con= Console.ReadLine();
                Console.WriteLine("Course_COntact:  ");
                string coco= Console.ReadLine();
                Console.WriteLine("Advantages: ");
                string coa= Console.ReadLine();
                Console.WriteLine("Price: ");
                decimal pr = decimal.Parse(Console.ReadLine());

                Add(new Course
                {
                    Name = con,
                    Course_content = coco,
                    Advantages = coa,
                    Price = pr,
                }); break;




            case "4":
                Console.WriteLine("Name: ");
                string bn= Console.ReadLine();
                Console.WriteLine("Description: ");
                string bd= Console.ReadLine();


                Add(new Blog 
                { 
                    Name=bn,
                    Description=bd,
                }
                ); break;

                case "5":
                Console.WriteLine("About: ");
                string a= Console.ReadLine();

                Add(new Info
                {
                    about = a,
                });break;

            default:
                Console.WriteLine("Incorrect choice");
                break;
        }
    }

    public static void ReadMenuShow()
    {
        Console.WriteLine("Which table do you want to READ?");
        Console.WriteLine(@"1)Regitrations
            2)Contacts
            3)Courses
            4)Blogs
            5)Infos");

        Console.WriteLine("0 - Exit");
        Console.Write("Choice: ");
        string choice = Console.ReadLine();
        Console.WriteLine();

        switch(choice) 
        {
            case "1":
                GetAllRegistrations();
                break;
                case "2":
                GetAllContacts();
                break;
                case "3":
                GetAllCourses();
                break;
                case "4":
                GetAllBlogs();
                break;
                case "5":
                GetAllInfos();
                break;
            case "0":
                return;

            default:
                Console.WriteLine("Incorrect choice.");
                break;
        }
    }

    public static void UpdateMenuShow()
    {
        Console.WriteLine("Which table do you want to UPDATE?");
        Console.WriteLine(@"1)Regitrations
            2)Contacts
            3)Courses
            4)Blogs
            5)Infos");
        
        Console.WriteLine("0 - Exit");
        Console.Write("Choice: ");
        string choice = Console.ReadLine();
        Console.WriteLine();

        switch(choice) 
        {
            case "1":
                Console.Write("Id: ");
                int urid = int.Parse(Console.ReadLine());
                Console.Write("Name: ");
                string rn = Console.ReadLine();
                Console.WriteLine("Surname: ");
                string rs = Console.ReadLine();
                Console.Write("Email: ");
                string re = Console.ReadLine();
                Console.Write("PhoneNumber: ");
                string rp = Console.ReadLine();
                Console.Write("LanguageLevel: ");
                string rl = Console.ReadLine();
                Console.WriteLine("Group: ");
                string rg = Console.ReadLine();
                Console.WriteLine("Status: ");
                string rst = Console.ReadLine();
                UpdateRegistration(urid, rn,rs, re, rp, rl, rg,rst, DateTime.Now, true);


                break;
                
            
            case "2":

                Console.Write("Id: ");
                int umid = int.Parse(Console.ReadLine());
                Console.WriteLine("Mobile: ");
                string cm = Console.ReadLine();
                Console.WriteLine("Email: ");
                string ce = Console.ReadLine();
                Console.WriteLine("Address: ");
                string ca = Console.ReadLine();

                UpdateContact(umid, cm, ce, ca, DateTime.Now);

                break;
                
            case "3":
                Console.Write("Id: ");
                int ucoid = int.Parse(Console.ReadLine());
                Console.WriteLine("CourseName: ");
                string con = Console.ReadLine();
                Console.WriteLine("Course_COntact:  ");
                string coco = Console.ReadLine();
                Console.WriteLine("Advantages: ");
                string coa = Console.ReadLine();
                Console.WriteLine("Price: ");
                decimal pr = decimal.Parse(Console.ReadLine());

                UpdateCourse(ucoid, con, coco, coa, pr );
                break;
                
            case "4":
                Console.Write("Id: ");
                int ubid = int.Parse(Console.ReadLine());
                Console.WriteLine("Name: ");
                string bn = Console.ReadLine();
                Console.WriteLine("Description: ");
                string bd = Console.ReadLine();

                UpdateBlog(ubid, bn, bd, DateTime.Now);
                break;
               
            case "5":
                Console.Write("Id: ");
                int uiid = int.Parse(Console.ReadLine());
                Console.WriteLine("About: ");
                string a = Console.ReadLine();

                UpdateInfo(uiid, a);
                break;


            case "0":
                return;

            default:
                Console.WriteLine("Incorrect choice.");
                break;

        }
    }



    public static void DeleteMenuShow(int id)
    {
        Console.WriteLine("DELETE from which table?");
        Console.WriteLine(@"1)Regitrations
            2)Contacts
            3)Courses
            4)Blogs
            5)Infos");

        Console.WriteLine("0 - Exit");
        Console.Write("Choice: ");
        string choice = Console.ReadLine();
        Console.WriteLine();

        switch (choice)
        {
            case "1": DeleteRegistration(id); break;
            case "2": DeleteContact(id); break;
            case "3": DeleteCourse(id); break;
            case "4": DeleteBlog(id); break;
            case "5": DeleteInfo(id); break;
            case "0": return;

            default: Console.WriteLine("Incorrect choice."); break;
        }

    }
    #endregion


    #region Create
    // Method to add a new registration entry to the database
    public static void Add(Registration registration)
    {
        using (MyAppContext context = new MyAppContext())
        {
            Registration registration1 = context.Registrations.FirstOrDefault(r => r.Email == registration.Email && r.PhoneNumber == registration.PhoneNumber);
            try
            {
                if (registration1 != null)
                {
                    throw new Exception("This registration Email or Phone Number already exists.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            context.Registrations.Add(registration);
            context.SaveChanges();
        }
    }

    // Method to add a new Contact entry to the database

    public static void Add(Contact contact)
    {
        using (MyAppContext context = new MyAppContext())
        {
            Contact contactMessage1 = context.Contacts.FirstOrDefault(c => c.Email == contact.Email);
            try
            {
                if (contactMessage1 != null)
                {
                    throw new Exception("This ContactMessage Email already exists.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            context.Contacts.Add(contact);
            context.SaveChanges();
        }
    }

    // Method to add a new course entry to the database

    public static void Add(Course course)
    {
        using (MyAppContext context = new MyAppContext())
        {
            Course course1 = context.Courses.FirstOrDefault(c => c.Name == course.Name);
            try
            {
                if (course1 != null)
                {
                    throw new Exception("This course title already exists.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            context.Courses.Add(course);
            context.SaveChanges();
        }
    }

    // Method to add a new blog entry to the database
    public static void Add(Blog blog)
    {
        using (MyAppContext context = new MyAppContext())
        {
            Blog blog1 = context.Blogs.FirstOrDefault(b => b.Name == blog.Name);
            try
            {
                if (blog1 != null)
                {
                    throw new Exception("This blog title already exists.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            context.Blogs.Add(blog);
            context.SaveChanges();
        }
    }

    // Method to add a new Info entry to the database

    public static void Add(Info info)
    {
        using (MyAppContext context = new MyAppContext())
        {
            Info info1 = context.infos.FirstOrDefault(i => i.about == info.about);
            try
            {
                if (info1 != null)
                {
                    throw new Exception("This slider title already exists.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            context.infos.Add(info);
            context.SaveChanges();
        }
    }
    #endregion

    #region Read
    public static void GetAllRegistrations()
    {
        using (MyAppContext context = new MyAppContext())
        {
            try
            {
                if (context.Registrations.Count() == 0)
                {
                    throw new Exception("No registrations found in the database.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            foreach (Registration registration in context.Registrations)
            {
                Console.WriteLine(@$"Id: {registration.Id}, 
                                     Name: {registration.Name},
                                     SurnameName: {registration.Surname},
                                     Email: {registration.Email}, 
                                     PhoneNumber: {registration.PhoneNumber},
                                     Level: {registration.LanguageLevel},
                                     Group: {registration.Group},
                                     Status: {registration.Status}");
            }
        }
    }



    public static void GetAllContacts()
    {
        using (MyAppContext context = new MyAppContext())
        {
            try
            {
                if (context.Contacts.Count() == 0)
                {
                    throw new Exception("No contactmessages found in the database.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            foreach (Contact contact in context.Contacts)
            {
                Console.WriteLine(@$"Id: {contact.Id}, 
                                     Mobile: {contact.Mobile}, 
                                     Email: {contact.Email}, 
                                     Address: {contact.Address}"); 
                                     
            }
        }
    }


    public static void GetAllCourses()
    {
        using (MyAppContext context = new MyAppContext())
        {
            try
            {
                if (context.Courses.Count() == 0)
                {
                    throw new Exception("No course found in the database.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            foreach (Course course in context.Courses)
            {
                Console.WriteLine(@$"Id: {course.Id}, 
                                     Name: {course.Name}, 
                                     Course_content: {course.Course_content}, 
                                     Advantages: {course.Advantages}, 
                                     Price: {course.Price}");
            }
        }
    }


    public static void GetAllBlogs()
    {
        using (MyAppContext context = new MyAppContext())
        {
            try
            {
                if (context.Blogs.Count() == 0)
                {
                    throw new Exception("No blogs found in the database.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            foreach (Blog blog in context.Blogs)
            {
                Console.WriteLine(@$"Id: {blog.Id}, 
                                     Name: {blog.Name},  
                                     Description: {blog.Description}");
            }
        }
    }


    public static void GetAllInfos()
    {
        using (MyAppContext context = new MyAppContext())
        {
            try
            {
                if (context.infos.Count() == 0)
                {
                    throw new Exception("No infos found in the database.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            foreach (Info info in context.infos)
            {
                Console.WriteLine(@$"Id: {info.Id}, 
                                     About: {info.about}");
            }
        }

    }

    #endregion


    #region Update
    public static void UpdateRegistration(int Id, string name, string surname, string email, string phoneNumber, string language_level, string group,string status, DateTime now, bool v)
    {
        using (MyAppContext context = new MyAppContext())
        {
            Registration? registration = context.Registrations.Find(Id);
            if (registration != null)
            {
                registration.Name = name;
                registration.Surname = surname;
                registration.Email = email;
                registration.PhoneNumber = phoneNumber;
                registration.LanguageLevel=language_level;
                registration.Group = group;
                registration.Status = status;
                context.SaveChanges();
            }
            else
            {
                Console.WriteLine("Registration not found.");
            }
        }
    }


    public static void UpdateContact(int? Id, string mobile, string email, string address, DateTime now)
    {
        using (MyAppContext context = new MyAppContext())
        {
            Contact contact = context.Contacts.Find(Id);
            if (contact != null)
            {
                contact.Mobile = mobile;
                contact.Email = email;
                contact.Address = address;
                context.SaveChanges();
            }
            else
            {
                Console.WriteLine("ContactMessage not found.");
            }
        }
    }



    public static void UpdateCourse(int? Id, string name, string course_content, string advantages, decimal price)
    {
        using (MyAppContext context = new MyAppContext())
        {
            Course? course = context.Courses.Find(Id);
            if (course != null)
            {
                course.Name = name ;
                course.Course_content = course_content;
                course.Advantages = advantages;
                course.Price = price;
                context.SaveChanges();
            }
            else
            {
                Console.WriteLine("Course not found.");
            }
        }
    }

    public static void UpdateBlog(int? Id, string name, string description, DateTime now)
    {
        using (MyAppContext context = new MyAppContext())
        {
            Blog? blog = context.Blogs.Find(Id);
            if (blog != null)
            {
                blog.Name = name;
                blog.Description = description;
                context.SaveChanges();
            }
            else
            {
                Console.WriteLine("Blog not found.");
            }
        }
    }

    public static void UpdateInfo(int? Id, string about) 
    {
        using (MyAppContext context = new MyAppContext())
        {
            Info ? info = context.infos.Find(Id);
            if (info != null)
            {
                info.about = about;
                context.SaveChanges();
            }
            else
            {
                Console.WriteLine("Blog not found.");
            }
        }
    }


    #endregion



    #region Delete

    public static void DeleteRegistration(int Id)
    {
        using (MyAppContext context = new MyAppContext())
        {
            Registration? registration = context.Registrations.Find(Id);
            if (registration != null)
            {
                context.Registrations.Remove(registration);
                context.SaveChanges();
            }
            else
            {
                Console.WriteLine("Registration not found.");
            }
        }
    }

    public static void DeleteContact(int Id)
    {
        using (MyAppContext context = new MyAppContext())
        {
            Contact? contact = context.Contacts.Find(Id);
            if (contact != null)
            {
                context.Contacts.Remove(contact);
                context.SaveChanges();
            }
            else
            {
                Console.WriteLine("ContactMessage not found.");
            }
        }
    }


    public static void DeleteCourse(int Id)
    {
        using (MyAppContext context = new MyAppContext())
        {
            Course? course = context.Courses.Find(Id);
            if (course != null)
            {
                context.Courses.Remove(course);
                context.SaveChanges();
            }
            else
            {
                Console.WriteLine("Course not found.");
            }
        }
    }


    public static void DeleteBlog(int Id)
    {
        using (MyAppContext context = new MyAppContext())
        {
            Blog? blog = context.Blogs.Find(Id);
            if (blog != null)
            {
                context.Blogs.Remove(blog);
                context.SaveChanges();
            }
            else
            {
                Console.WriteLine("Blog not found.");
            }
        }
    }


    public static void DeleteInfo(int Id)
    {
        using (MyAppContext context = new MyAppContext())
        {
            Info? info = context.infos.Find(Id);
            if (info != null)
            {
                context.infos.Remove(info);
                context.SaveChanges();
            }
            else
            {
                Console.WriteLine("Blog not found.");
            }
        }
    }

    #endregion
}
