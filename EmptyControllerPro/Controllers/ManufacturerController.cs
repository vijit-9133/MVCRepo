using EmptyControllerPro.Interface;
using EmptyControllerPro.Models;
using Microsoft.AspNetCore.Mvc;

public class ManufacturerController : Controller
{
    private readonly ICarMan<Manufacturer> _repo;

    public ManufacturerController(ICarMan<Manufacturer> repo)
    {
        _repo = repo;
    }

    // GET: /Manufacturer/
    public async Task<IActionResult> Index()
    {
        var manufacturers = await _repo.GetAll();
        return View(manufacturers);
    }

    // GET: /Manufacturer/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var manufacturer = await _repo.GetById(id);
        if (manufacturer == null)
        {
            return NotFound();
        }
        return View(manufacturer);
    }

    // GET: /Manufacturer/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Manufacturer/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Manufacturer manufacturer) 
    {
        if (ModelState.IsValid)
        {
            await _repo.Create(manufacturer);
            return RedirectToAction(nameof(Index));
        }
        return View(manufacturer);
    }

    // GET: /Manufacturer/Delete/5
    //public async Task<IActionResult> Delete(int id)
    //{
    //    var manufacturer = await _repo.GetById(id);
    //    if (manufacturer == null)
    //    {
    //        return NotFound();
    //    }
    //    return View(manufacturer);

    //}
    [HttpGet, ActionName("Delete")]
    public async Task<IActionResult> Delete(int? id)
    {
        // Check if an ID was provided. If not, the request is invalid.
        if (id == null)
        {
            return NotFound();
        }

        var manufacturer = await _repo.GetById(id.Value);
        if (manufacturer == null)
        {
            // If the manufacturer is not found, return a 404 Not Found result.
            return NotFound();
        }
        // Pass the manufacturer object to the Delete view for confirmation.
        return View(manufacturer);
    }

    // POST: /Manufacturer/Delete/5
    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var manufacturer = await _repo.GetById(id);
        if (manufacturer != null)
        {
            await _repo.Delete(manufacturer);
        }
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var manufacturer = await _repo.GetById(id.Value);
        if (manufacturer == null)
        {
            return NotFound();
        }
        return View(manufacturer);
    }

    // POST: /Manufacturer/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Manufacturer manufacturer)
    {
        if (id != manufacturer.ManufacturerId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            await _repo.Update(manufacturer);
            return RedirectToAction(nameof(Index));
        }
        return View(manufacturer);
    }
}
        //private readonly CarManContext _context;
        //public ManufacturerController(CarManContext context)
        //{
        //    _context = context;
        //}  

        //public async Task<IActionResult> Index()

        //{
        //    IEnumerable<Manufacturer> lstmanufacturers = _context.Manufacturers.ToList();
        //    return View(lstmanufacturers);
        //}
        //public IActionResult Details(int id)
        //{
        //    var manufacturer = _context.Manufacturers.FirstOrDefault(m => m.ManufacturerId == id);
        //    return View(manufacturer);
        //}
        //[HttpGet]
        //public IActionResult Create()
        //{
        //    return View();
        //}
        //[HttpPost]
        //public IActionResult Create(Manufacturer manufacturer)
        //{

        //    _context.Manufacturers.Add(manufacturer);
        //    _context.SaveChanges();
        //    return RedirectToAction("Index");

        //}
        //[HttpGet]
        //public IActionResult Edit(int id)
        //{
        //    var manufacturer = _context.Manufacturers.FirstOrDefault(m => m.ManufacturerId == id);
        //    return View(manufacturer);
        //}
        //[HttpPost]
        //public IActionResult Edit(int id,Manufacturer newman)
        //{
        //    Manufacturer? currentmanufacturer = _context.Manufacturers.FirstOrDefault(m => m.ManufacturerId == id);
        //    currentmanufacturer.Name = newman.Name;
        //    currentmanufacturer.Country = newman.Country;
        //    _context.SaveChanges();
        //    return RedirectToAction("Index");
        //}
        //public IActionResult Delete(int id)
        //{
        //    var manufacturer = _context.Manufacturers.FirstOrDefault(m => m.ManufacturerId == id);
        //    _context.Manufacturers.Remove(manufacturer);
        //    _context.SaveChanges();
        //    return RedirectToAction("Index");
        //}

//    }    
    
//}

