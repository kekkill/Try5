using Api.Application.Interfaces;
using Api.Data;
using Api.Domain.Entities;
using Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Services
{
    public class PriorityService : IPriorityService
    {
        private readonly AppDbContext _dbContext;

        public PriorityService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<PriorityResponse>> GetAll()
        {
            List<PriorityItem> priorities = await _dbContext.Priorities
                .OrderBy(x => x.Level)
                .ThenBy(x => x.Name)
                .ToListAsync();

            List<PriorityResponse> result = priorities
                .Select(MapToResponse)
                .ToList();

            return result;
        }

        public async Task<PriorityResponse> Create(CreatePriorityRequest request)
        {
            string name = request.Name?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception("Priority name is required.");
            }

            bool exists = await _dbContext.Priorities
                .AnyAsync(x => x.Name.ToLower() == name.ToLower());

            if (exists)
            {
                throw new Exception("Priority with this name already exists.");
            }

            PriorityItem priority = new PriorityItem
            {
                Name = name,
                Level = request.Level
            };

            _dbContext.Priorities.Add(priority);
            await _dbContext.SaveChangesAsync();

            return MapToResponse(priority);
        }

        private PriorityResponse MapToResponse(PriorityItem priority)
        {
            return new PriorityResponse
            {
                Id = priority.Id,
                Name = priority.Name,
                Level = priority.Level
            };
        }
    }
}