using Microsoft.EntityFrameworkCore;
using School.DAL;
using School.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.BLL
{
    public class classservice
    {
        private readonly classrepository _classrepository;

        public classservice(SchoolContext context)
        {
            _classrepository = new classrepository(context);
        }

        public async Task<List<Class>> GetAll()
        {
            return await _classrepository.GetAll();
        }

        public async Task<bool> Add(Class c)
        {
            return await _classrepository.Add(c);
        }

        public async Task<bool> Update(Class c)
        {
            return await _classrepository.Update(c);
        }

        public async Task<bool> Delete(int id)
        {
            return await _classrepository.Delete(id);
        }

        public async Task<List<Class>> SearchClass(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                return await _classrepository.GetAll();
            }

            try
            {
                var classes = await _classrepository.GetAll();
                return classes.Where(c => c.ClassName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                                          c.SchoolYear?.Contains(keyword, StringComparison.OrdinalIgnoreCase) == true).ToList();
            }
            catch (Exception ex)
            {
                return new List<Class>();
            }
        }

        public async Task<bool> DeleteClassWithTransaction(int id)
        {
            return await _classrepository.DeleteWithTransaction(id);
        }
    }
}
