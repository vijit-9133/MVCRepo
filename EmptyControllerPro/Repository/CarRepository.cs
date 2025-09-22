using EmptyControllerPro.Data;
using EmptyControllerPro.Interface;
using EmptyControllerPro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmptyControllerPro.Repository
{
    public class CarRepository : ICarMan<Car>
    {
        private readonly CarManContext _context;
        public CarRepository(CarManContext context, ICarMan<Manufacturer> manufacturerRepo)
        {
            _context = context;
        }

        public async Task<IEnumerable<Car>> GetAll()
        {
            IEnumerable<Car> lstCars = await _context.Cars.ToListAsync();
            return lstCars;
        }

        public async Task<Car> GetById(int id)
        {
            return await _context.Cars.FindAsync(id);
        }

        public async Task<bool> Create(Car entity)
        {
            _context.Cars.Add(entity);
            int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> Delete(Car entity)
        {
            _context.Cars.Remove(entity);
            int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
        public async Task<bool> Update(Car entity)
        {
            _context.Cars.Update(entity);
            int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}