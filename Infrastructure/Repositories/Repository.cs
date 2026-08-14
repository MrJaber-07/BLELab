using Application.Common;
using Application.Exceptions;
using Application.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly DbContext _context;
        protected readonly ILogger _logger;
        protected readonly DbSet<T> _dbSet;

        public Repository(ApplicationDbContext context, ILogger<Repository<T>> logger)
        {
            _context = context;
            _logger = logger;
            _dbSet = _context.Set<T>();
        }
        
        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            try
            {
                return await _dbSet.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting all {typeof(T).Name}s");
                throw new BaseServiceException($"Error getting all {typeof(T).Name}s", ex, ExceptionCodes.Database);
            }
        }


        public virtual async Task<T> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _dbSet.FindAsync(id);
                if (entity == null)
                    throw new BaseServiceException($"{typeof(T).Name} not found: {id}", ExceptionCodes.ItemNotFound);
                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting {typeof(T).Name} by id: {id}");
                throw new BaseServiceException($"Error getting {typeof(T).Name} by id: {id}", ex, ExceptionCodes.Database);
            }
        }

        public virtual async Task AddAsync(T entity)
        {
            try
            {
                await _dbSet.AddAsync(entity);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error adding {typeof(T).Name}");
                throw new BaseServiceException($"Error adding {typeof(T).Name}", ex, ExceptionCodes.Database);
            }
        }

        public virtual async Task UpdateAsync(T entity)
        {
            try
            {
                _dbSet.Update(entity);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating {typeof(T).Name}");
                throw new BaseServiceException($"Error updating {typeof(T).Name}", ex, ExceptionCodes.Database);
            }
        }

        public void Remove(T entity)
        {
            _context.Set<T>().Remove(entity);
        }
        public virtual async Task DeleteAsync(int id)
        {
            try
            {
                var entity = await _dbSet.FindAsync(id);
                if (entity == null)
                    throw new BaseServiceException($"{typeof(T).Name} not found: {id}", ExceptionCodes.ItemNotFound);
                _dbSet.Remove(entity);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting {typeof(T).Name}: {id}");
                throw new BaseServiceException($"Error deleting {typeof(T).Name}: {id}", ex, ExceptionCodes.Database);
            }
        }
    }
}
