using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MvcDataViews.Models;

namespace MvcDataViews.Controllers
{
    public class PersonController : Controller
    {
        static List<Person> people = new List<Person>();

        // GET: PersonController
        public ActionResult Index()
        {
            return View(people);
        }

        // GET: PersonController/Details/5
        public ActionResult Details(Person p)
        {
            return View(p);
        }

        // GET: PersonController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: PersonController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Person p)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View("Create", p);
                }

                people.Add(p);

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: PersonController/Edit/5
        public ActionResult Edit(int id)
        {
            Person p = new Person();
            foreach (Person person in people)
            {
                if (person.Id == id)
                {
                    p.Name = person.Name;
                    p.Age = person.Age;
                    p.Email = person.Email;
                    p.Phone = person.Phone;
                    p.Id = person.Id;
                }
            }

            return View(p); ;
        }

        // POST: PersonController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Person p)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View("Edit", p);
                }

                foreach (Person person in people)
                {
                    if (person.Id == p.Id)
                    {
                        person.Name = p.Name;
                        person.Age = p.Age;
                        person.Email = p.Email;
                        person.Phone = p.Phone;
                        person.Id = p.Id;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PersonController/Delete/5
        public ActionResult Delete(int id)
        {
            Person p = new Person();
            foreach (Person person in people)
            {
                if (person.Id == id)
                {
                    p.Name = person.Name;
                    p.Age = person.Age;
                    p.Email = person.Email;
                    p.Phone = person.Phone;
                    p.Id = person.Id;

                    return View(p);
                }
            }

            return RedirectToAction("Index");
        }

        // POST: PersonController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(Person p)
        {
            try
            {
                foreach (Person person in people)
                {
                    if (person.Id == p.Id)
                    {
                        people.Remove(person);
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
