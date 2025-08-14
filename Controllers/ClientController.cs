using ITIG3.Data;
using ITIG3.Models;
using ITIG3.Models.View_Models;
using Microsoft.AspNetCore.Mvc;

namespace ITIG3.Controllers
{
    public class ClientController : Controller
    {
        //private readonly AppDbContext context = new AppDbContext();
        //AppDbContext who is create object of AppDbContext
        //you Want EF to create the object of AppDbContext


        private readonly AppDbContext _context;
        public ClientController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var patients = _context.Paitent.ToList();
            return View(patients);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(PatientVM patientvm)
        {
            if (ModelState.IsValid)
            {
                Patient patient = new Patient
                {
                    Name = patientvm.Name,
                    Address = patientvm.Address,
                    Age = patientvm.Age
                };

                _context.Paitent.Add(patient);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Update(int id)
        {
            var Pt = _context.Paitent.FirstOrDefault(p => p.Id == id);

            ViewBag.Patient = Pt;
            return View(Pt);
        }
        [HttpPost]
        public IActionResult Update(Patient patient)
        {
            if (ModelState.IsValid)
            {
                var pt = _context.Paitent.FirstOrDefault(p => p.Id == patient.Id);
                pt.Name = patient.Name;
                pt.Address = patient.Address;
                pt.Age = patient.Age;

                _context.SaveChanges();

            }
            return RedirectToAction("Index");

        }


        [HttpGet]
        public IActionResult Details(int id)
        {
            var patient = _context.Paitent.FirstOrDefault(s => s.Id == id);
            if (patient == null)
            {
                return NotFound("Not Found: 404");
            }
            ViewBag.Pit = patient;
            return View();
        }


        public IActionResult Delete(int id)
        {
            var patient = _context.Paitent.FirstOrDefault(s => s.Id == id);
            if (patient == null)
            {
                return NotFound("Not Found: 404");
            }
            _context.Paitent.Remove(patient);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        //Views
        //New Class
    }
}
