
using System.Text.Json;
using ConfidentVotesAPI.Models;
using Microsoft.AspNetCore.Mvc;
using ConfidentVotesAPI.CustomExceptionHandling;
using Serilog;
using Microsoft.EntityFrameworkCore;
using ConfidentVotesAPI;
using Microsoft.AspNetCore.Identity;
using ConfidentVotesAPI.Cache;
using MassTransit.Internals.ImTools;

namespace ConfidentVotesAPI.Services
{
    public interface IElectionsHandler
    { 
        /// <summary>
        /// get the elections initiated by a user, by user id
        /// </summary>
        /// <param name="userId">user id</param>
        /// <returns>Task of ServiceResult<HashSet<ElectionResponseDto>> containing the async operation</returns>  
        public Task<ServiceResult<HashSet<ElectionResponseDto>>> GetInitiatedByUserIdAsync(Guid userId);
        /// <summary>
        /// get the elections that a user is allowed to vote in, by user id
        /// </summary>
        /// <param name="userId">user id</param>
        /// <returns>Task of ServiceResult<HashSet<ElectionResponseDto>> containing the async operation</returns>
        public Task<ServiceResult<HashSet<ElectionResponseDto>>> GetAllowedForUserIdAsync(Guid userId);
        /// <summary>
        /// add an election 
        /// </summary>
        /// <param name="election"> new election to add</param>
        /// <param name="userId"></param>
        /// <returns>Task of ServiceResult<ElectionResponseDto?> containing the async operation</returns>
        public  Task<ServiceResult<ElectionResponseDto?>> AddAsync(Guid userId, ElectionRequestDto election);
        /// <summary>
        /// remove an election by id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        /// <returns>Task of ServiceResult containing the async operation</returns>
        public  Task<ServiceResult> RemoveAsync(Guid userId, Guid id);
        /// <summary>
        /// update an existing election
        /// </summary>
        /// <param name="id">election id</param>
        /// <param name="userId"></param>
        /// <param name="election">new data for updating</param>
        /// <returns>Task of ServiceResult<ElectionResponseDto?> containing the async operation</returns>
        public  Task<ServiceResult<ElectionResponseDto?>> UpdateAsync(Guid userId, Guid id, ElectionRequestDto election);
        
    }
    public class ElectionsHandler : IElectionsHandler
    {   
        public ElectionsHandler(ConfidentVotesDbContext dbContext, ICacheHandler cacheHandler)
        {
            _ServiceId = new Random().Next(201, 2000);
            _DbContext = dbContext;
            _Cache = cacheHandler;
        }
        private readonly int _ServiceId;
        private ConfidentVotesDbContext _DbContext;
        private ICacheHandler _Cache;


        // get the elections initiated by a user, by user id implementation
        public async Task<ServiceResult<HashSet<ElectionResponseDto>>> GetInitiatedByUserIdAsync(Guid userId)
        {
            var elections =  await _DbContext.Elections.Include(e => e.Options).AsNoTracking()
                          .Where(e => e.InitiatorId == userId)
                          .Select(e => e.ToResponse()).ToHashSetAsync();
            if( elections == null)
            {
                return ServiceResult<HashSet<ElectionResponseDto>>.Fail(CrudResult.Bad,
                 errors: new Dictionary<string, List<string>>{["user elections"] 
                 = ["can't find elections related to this User Id"]});
            }
            return  ServiceResult<HashSet<ElectionResponseDto>>.Ok(elections);
        }
        // get the elections that a user is allowed to vote in, by user id implementation
        public async Task<ServiceResult<HashSet<ElectionResponseDto>>> GetAllowedForUserIdAsync(Guid userId)
        {
            var elections =  _DbContext.Elections.Include(e => e.Options)
                                        .Where(e => e.Voters.Any(e => e.AppUserId == userId));

            return ServiceResult<HashSet<ElectionResponseDto>>.
            Ok(elections.Select(e => e.ToResponse()).ToHashSet());
        }


        // add election implementation
        public async Task<ServiceResult<ElectionResponseDto?>> AddAsync(Guid userId, ElectionRequestDto newElection)
        {  
            Dictionary<string, List<string>> errors = new();
            if(userId != newElection.InitiatorId)
            {
                errors.Add("election", ["election initiator id must be the same as the user id performing that operation."]);
                return ServiceResult<ElectionResponseDto?>.Fail(CrudResult.Bad, errors); 
            }
            
            if( newElection.ElectionEnd <= newElection.ElectionStart)
            {
                errors.Add("date issue", ["election end must be greater than election start date"]);
                return ServiceResult<ElectionResponseDto?>.Fail(CrudResult.Bad, errors);
            }
            var dbelection = newElection.ToElection();
           _DbContext.Add(dbelection);
           await _DbContext.SaveChangesAsync();
           await _Cache.SetDataAsync($"election:{dbelection.Id}", dbelection);
           return ServiceResult<ElectionResponseDto?>.Ok(dbelection.ToResponse());
        }


        // remove an election by id implementation
        public async Task<ServiceResult> RemoveAsync(Guid userId, Guid id)
        {  
            Dictionary<string, List<string>> errors = new();

            var numberOfRows = await _DbContext.Database.ExecuteSqlAsync($"""
            DELETE FROM elections WHERE id = {id} AND initiator_id = {userId};
            """);
            if(numberOfRows < 1)
            {
                errors.Add("election", ["election might not be found"]);
                return ServiceResult.Fail(CrudResult.InternalError, errors);
            }
            
            return ServiceResult.Ok();
        }


        // update an existing election implementation
        public async Task<ServiceResult<ElectionResponseDto?>> UpdateAsync(Guid userId,
         Guid id, ElectionRequestDto updatedElection)
        {
            var trackedElection = await _DbContext.FindAsync<Election>(id);
            if (trackedElection == null ||
             updatedElection.InitiatorId != trackedElection.InitiatorId ||
             updatedElection.ElectionEnd == updatedElection.ElectionStart 
             )
            {
               return ServiceResult<ElectionResponseDto?>
               .Fail(CrudResult.Bad,
                new Dictionary<string, List<string>>{["election"]=["There are  incorrect data, check data correctness"]});
            }
            trackedElection.ElectionEnd = updatedElection.ElectionEnd;
            trackedElection.ElectionStart = updatedElection.ElectionStart;
            trackedElection.Name = updatedElection.Name;
            trackedElection.Description = updatedElection.Description;
            await _DbContext.SaveChangesAsync();
            return ServiceResult<ElectionResponseDto?>.Ok(trackedElection.ToResponse());
        }

    }
}