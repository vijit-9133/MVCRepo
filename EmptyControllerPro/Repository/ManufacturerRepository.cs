using EmptyControllerPro.Data;
using EmptyControllerPro.Interface;
using EmptyControllerPro.Models;
using Microsoft.EntityFrameworkCore;


namespace EmptyControllerPro.Repository
{
    // ttemptign jfnvjnvj;nvvnn
    // ttemptign jfnvjnvj;nvvnn
    public class ManufacturerRepository : ICarMan<Manufacturer>
    {
        private readonly CarManContext _context;
        public ManufacturerRepository(CarManContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Manufacturer>> GetAll()
        {
            IEnumerable<Manufacturer> lstmanufacturers = await _context.Manufacturers.ToListAsync();
            return lstmanufacturers;
        }
        public async Task<Manufacturer> GetById(int id)
        {
            return await _context.Manufacturers.FindAsync(id);
        }
        public async Task<bool> Create(Manufacturer entity)
        {
            _context.Manufacturers.Add(entity);
            int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }


        public async Task<bool> Delete(Manufacturer entity)
        {
            _context.Manufacturers.Remove(entity);
            int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
        public async Task<bool> Update(Manufacturer entity)
        {
            _context.Manufacturers.Update(entity);
            int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0;
        }
    }
}
