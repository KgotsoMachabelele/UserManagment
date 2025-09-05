using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagmentAPI.Application.HelperMethods;

namespace UserManagmentAPI.Application.Interfaces
{
    public interface IBaseService<TEntity, TReadDto, TCreateDto, TUpdateDto>
       where TEntity : class
    {
        Task<IEnumerable<TReadDto>> GetAllAsync();
        Task<TReadDto?> GetAsync(int id);
        Task<TReadDto> CreateAsync(TCreateDto dto);
        Task<TReadDto?> UpdateAsync(int id, TUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
