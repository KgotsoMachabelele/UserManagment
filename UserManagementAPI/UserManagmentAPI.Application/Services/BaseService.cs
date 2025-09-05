using AutoMapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UserManagmentAPI.Application.Interfaces;
using UserManagmentAPI.Domain.Interface;

namespace UserManagmentAPI.Application.Services
{
    public class BaseService<TEntity, TDto, TCreateDto, TUpdateDto>
         where TEntity : class
    {
        protected readonly IBaseRepository<TEntity> _repository;
        protected readonly IMapper _mapper;

        public BaseService(IBaseRepository<TEntity> repository, IMapper mapper)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public virtual async Task<IEnumerable<TDto>> GetAllAsync()
        {
            try
            {
                var entities = await _repository.GetAllAsync();
                return _mapper.Map<IEnumerable<TDto>>(entities);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error fetching data", ex);
            }
        }

        public virtual async Task<TDto?> GetAsync(int id)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                return entity == null ? default : _mapper.Map<TDto>(entity);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error fetching entity with ID {id}", ex);
            }
        }

        public virtual async Task<TDto> CreateAsync(TCreateDto dto)
        {
            try
            {
                var entity = _mapper.Map<TEntity>(dto);
                await _repository.AddAsync(entity);
                await _repository.SaveAsync();
                return _mapper.Map<TDto>(entity);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Error creating entity", ex);
            }
        }

        public virtual async Task<TDto?> UpdateAsync(int id, TUpdateDto dto)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null) return default;

                _mapper.Map(dto, entity);
                _repository.Update(entity);
                await _repository.SaveAsync();

                return _mapper.Map<TDto>(entity);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error updating entity with ID {id}", ex);
            }
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null) return false;

                _repository.Remove(entity);
                await _repository.SaveAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error deleting entity with ID {id}", ex);
            }
        }
    }
}