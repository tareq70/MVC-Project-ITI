using ITIG3.Models;
using ITIG3.Models.View_Models;
using Microsoft.AspNetCore.Mvc;
using System.Numerics;

namespace ITIG3.Controllers
{
    public class PatientController : Controller 
    {
        static List<Patient> Patients = new List<Patient> {
            new Patient { Id = 1, Name = "John Doe", Address = "123 Main St", Age = 30 }
            , new Patient { Id = 2, Name = "Jane Smith", Address = "456 Elm St", Age = 25 }
            , new Patient { Id = 3, Name = "Alice Johnson", Address = "789 Oak St", Age = 28 }

        };
        //[Route("/Patient/Index")]
        public IActionResult Index()
        {
            ViewData["Patient"] = Patients;
            return View(Patients);
        }


        [HttpGet]
        public IActionResult Create( )
        {
        
            return View("CreateVersion2");
        }

        [HttpPost]
        public IActionResult Create(PatientVM patientVM)
        {
            Patient patient = new Patient()
            {
                Id = patientVM.Id,
                Name = patientVM.Name,
                Address = patientVM.Address,
                Age = patientVM.Age
            };

           
            Patients.Add(patient);
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Update(int id)
        {
            var patient = Patients.FirstOrDefault(s => s.Id == id);
            if (patient == null)
            {
                return NotFound("Not Found: 404");
            }
            ViewBag.Doc = patient;
            return View();
        }

        [HttpPost]
        public IActionResult Update(int id, string Name, string Address, int Age )
        {
            var patient = Patients.FirstOrDefault(s => s.Id == id);
            if (patient == null)
            {
                return NotFound("Not Found: 404");
            }
            patient.Name = Name;
            patient.Address = Address;
            patient.Age = Age;
            return RedirectToAction("Index");

        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var patient = Patients.FirstOrDefault(s => s.Id == id);
            if (patient == null)
            {
                return NotFound("Not Found: 404");
            }
            ViewBag.Pit = patient;
            return View();
        }

        [HttpPost]
        public IActionResult Delete(int id) 
        {
            var Pit = Patients.FirstOrDefault(s => s.Id == id);
            if (Pit == null)
            {
                return NotFound("Not Found: 404");
            }
            TempData["Deletes"] = Pit.Name;
            Patients.Remove(Pit);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult CreatePartial()
        {
            return PartialView();
        }
        [HttpPost]
        public IActionResult CreatePartial(PatientVM patientVM)
        {
            
            Patient patient = new Patient() { Id = patientVM.Id, Name = patientVM.Name, Address = patientVM.Address ,Age =patientVM.Age };

            Patients.Add(patient);
            return RedirectToAction("ShowData");
        }

        public IActionResult IndexPartial()
        {
            ViewData["employee"] = Patients;
            return PartialView(Patients);
        }

        public IActionResult ShowData()
        {
            return View(Patients);
        }




    }
}
