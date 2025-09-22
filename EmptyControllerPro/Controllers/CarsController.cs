using EmptyControllerPro.Interface;
using EmptyControllerPro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

public class CarsController : Controller
{
    private readonly ICarMan<Car> _context;
    private readonly ICarMan<Manufacturer> _manufacturerRepo;

    public CarsController(ICarMan<Car> carRepo, ICarMan<Manufacturer> manufacturerRepo)
    {
        _context= carRepo;
        _manufacturerRepo = manufacturerRepo;

    }

    // GET: /Cars/
    public async Task<IActionResult> Index()
    {
        var cars = await _context.GetAll();
        var manufacturer = await _manufacturerRepo.GetAll();
        ViewData["ManufacturerId"] = new SelectList(manufacturer, "ManufacturerId", "Name");
        return View(cars);
    }

    // GET: /Cars/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var manufacturer = await _manufacturerRepo.GetAll();
        ViewData["ManufacturerId"] = new SelectList(manufacturer, "ManufacturerId", "Name");
        var car = await _context.GetById(id);
        if (car == null)
        {
            return NotFound();
        }
        return View(car);
    }

    // GET: /Cars/Create
    public async Task<IActionResult>  Create()
    {
        var manufacturer = await _manufacturerRepo.GetAll();
        ViewData["ManufacturerId"] = new SelectList(manufacturer, "ManufacturerId", "Name");

        return View();
    }

    // POST: /Cars/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Car car)
    {
        if (ModelState.IsValid)
        {
            await _context.Create(car);
            return RedirectToAction(nameof(Index));
        }
        return View(car);
    }

    // GET: /Cars/Delete/5
    [HttpGet, ActionName("Delete")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var car = await _context.GetById(id.Value);
        if (car == null)
        {
            return NotFound();
        }
        return View(car);
    }

    // POST: /Cars/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var car = await _context.GetById(id);
        if (car != null)
        {
            await _context.Delete(car);
        }
        return RedirectToAction(nameof(Index));
    }
    // GET: /Cars/Edit/5 
    // ttemptign jfnvjnvj;nvvnn
    // ttemptign jfnvjnvj;nvvnn
    // ttemptign jfnvjnvj;nvvnn
    // ttemptign jfnvjnvj;nvvnn
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var car = await _context.GetById(id.Value);
        if (car == null)
        {
            return NotFound();
        }

        // Add a SelectList 
        var manufacturers = await _manufacturerRepo.GetAll();
        ViewData["ManufacturerId"] = new SelectList(manufacturers, "ManufacturerId", "Name",car.ManufacturerId);
        return View(car);
    }

    // POST: /Cars/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Car car)
    {
        if (id != car.CarId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            await _context.Update(car); // Assuming your repo has an Update method
            return RedirectToAction(nameof(Index));
        }

        // Re-add the SelectList if the model is invalid
        var manufacturers = await _manufacturerRepo.GetAll();
        ViewData["ManufacturerId"] = new SelectList(manufacturers, "ManufacturerId", "Name", car.ManufacturerId);
        return View(car);
    }
}