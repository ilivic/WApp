using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Xml.Linq;
using WPIsert.Models;

namespace WPIsert.Controllers
{
    public class HomeController : Controller
    {
        public static List<Users> UserList {  get; set; }
        private static async Task SaveData()
        {
            using (var sw = new StreamWriter(@"Data.txt"))
            {
                foreach (var user in UserList)
                {
                    if (user.Name != "" && user.SurName != "")
                    {
                        await sw.WriteAsync(user.Name + "_" + user.SurName + "`");
                    }
                }
                sw.Close();
                sw.Dispose();
            }
        }
        private static async void addUser(string Name, string SurName)
        {
            UserList.Add(new Users()
            {
                Name = Name,
                SurName = SurName
            });
            foreach (var user in UserList)
            {
                if (user.Name == "" && user.SurName == "")
                {
                    UserList.Remove(user);
                }
            }
            await SaveData();
        }
        private static void GetUser()
        {
            UserList = new List<Users>();
            using (StreamReader reader = new StreamReader(@"Data.txt"))
            {
                var spl = reader.ReadToEnd().Split('`');

                foreach (var line in spl)
                {
                    if (line.Split('_').First() != "" && line.Split('_').Last() != "")
                    {
                        UserList.Add(new Users()
                        {
                            Name = line.Split('_').First(),
                            SurName = line.Split('_').Last(),
                        });
                    }
                }
            }
        }
        public IActionResult Index()
        {
                GetUser();
                return View();
       
        }
        public IActionResult Create(string Name, string SurName)
        {
            if (Name != "" && SurName != "")
            {
                Task.Run(() => addUser(Name, SurName));
            }
                return View();
            
        }
        public IActionResult ViewUser()
        {
         
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public class Users
        {
            public string Name { get; set; }
            public string SurName { get; set; }
        }
    }
}
