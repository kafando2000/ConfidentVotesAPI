
using System.Text.Json;
using ConfidentVotesAPI.Models;
using Microsoft.AspNetCore.Mvc;
using ConfidentVotesAPI.CustomExceptionHandling;
using Serilog;
using Microsoft.EntityFrameworkCore;
using ConfidentVotesAPI;
using Microsoft.VisualBasic;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using ConfidentVotesAPI.Cache;

namespace ConfidentVotesAPI.Services
{
    public interface IOptionsHandler
    {   
        /// <summary>
        /// get an option by id
        /// </summary>
        /// <param name="initiatorId"></param>
        /// <param name="electionId"></param>
        /// <param name="optionId"></param>
        /// <returns>Task of ServiceResult<OptionResponseDto?> containing the async operation</returns>
        public Task<ServiceResult<OptionResponseDto?>> GetByIdAsync(Guid initiatorId, Guid electionId, Guid optionId);
        
        /// <summary>
        /// add a new option to an election
        /// </summary>
        /// <param name="initiatorId"></param>
        /// <param name="electionId"></param>
        /// <param name="newOption"></param>
        /// <returns>Task of ServiceResult<OptionResponseDto?> containing the async operation</returns>
        public  Task<ServiceResult<OptionResponseDto?>> AddAsync(Guid initiatorId, Guid electionId, OptionRequestDto newOption);

        /// <summary>
        /// remove an existing option from an election
        /// </summary>
        /// <param name="initiatorId"></param>
        /// <param name="electionId"></param>
        /// <param name="optionId"></param>
        /// <returns>Task of ServiceResult containing the async operation</returns>
        public  Task<ServiceResult> RemoveAsync(Guid initiatorId, Guid electionId, Guid optionId);
        /// <summary>
        /// update an existing option
        /// </summary>
        /// <param name="initiatorId"></param>
        /// <param name="electionId"></param>
        /// <param name="Id"></param>
        /// <param name="newOption"></param>
        /// <returns>Task of ServiceResult<OptionResponseDto?> containing the async operation</returns>
        public  Task<ServiceResult<OptionResponseDto?>> UpdateAsync(Guid initiatorId, Guid electionId,
         Guid Id, OptionRequestDto newOption);
        
    }
    public class OptionsHandler : IOptionsHandler
    {   
        public OptionsHandler(ConfidentVotesDbContext dbContext, ICacheHandler cacheHandler)
        {
            _ServiceId = new Random().Next(201, 2000);
            _DbContext = dbContext;
            _Cache = cacheHandler;

        }
        private readonly int _ServiceId;
        private ConfidentVotesDbContext _DbContext;
        private ICacheHandler _Cache;

        // get option by id implementation
        public async Task<ServiceResult<OptionResponseDto?>> GetByIdAsync(Guid initiatorId, 
                                                                Guid electionId, Guid optionId)
        {
            Dictionary<string, List<string>> Errors = new();
            var election = await _Cache.GetDataAsync($"election:{electionId}", async () =>
                                        await _DbContext.Elections.Include(e => e.Options)
                                                        .AsNoTracking()
                                                        .FirstOrDefaultAsync(e => 
                                                        e.Id == electionId 
                                                        && e.InitiatorId == initiatorId)
                                        );
            if(election == null)
            {
                Errors.Add("election", ["you did not initiated this election",
                 "or it does not even exist"]);
                return ServiceResult<OptionResponseDto?>.Fail(CrudResult.NotFound, errors:Errors);
            }
            var option = election.Options.FirstOrDefault(e => e.Id == optionId);
            // check whether election exists
            if(option == null)
            {
                Errors.Add("option", ["option does not exist"]);
                return ServiceResult<OptionResponseDto?>.Fail(CrudResult.NotFound, errors:Errors);
            }

            return ServiceResult<OptionResponseDto?>.Ok(option.ToResponse());
        }

        // add an option to election, implementation
        public async Task<ServiceResult<OptionResponseDto?>> AddAsync(Guid initiatorId, 
                                                            Guid electionId, OptionRequestDto newOption)
        {  
            Dictionary<string, List<string>> Errors = new(); 
            // check that election id on both sides match
            if(electionId != newOption.ElectionId)
            {
                Errors.Add("election", ["option ElectionId should belong to the given election id"]);
                return ServiceResult<OptionResponseDto?>.Fail(CrudResult.Bad, errors:Errors);
            }
            // get initiator election
            var election = await _Cache.GetDataAsync($"election:{electionId}", async () =>
                                        await _DbContext.Elections.Include(e => e.Options)
                                                        .AsNoTracking()
                                                        .FirstOrDefaultAsync(e => 
                                                        e.Id == electionId 
                                                        && e.InitiatorId == initiatorId)
                                        );
            if(election == null)
            {
                Errors.Add("election", ["you did not initiated this election",
                 "or it does not even exist"]);
                return ServiceResult<OptionResponseDto?>.Fail(CrudResult.NotFound, errors:Errors);
            }
            
            var dbOption =  newOption.ToOption();
            // execute the add operation in the database
            var numberOfrows = await _DbContext.Database.ExecuteSqlAsync($"""
                                INSERT INTO options(id, title, election_id)
                                VALUES ({dbOption.Id}, {dbOption.Title}, {dbOption.ElectionId})
                                ON CONFLICT (election_id, title) 
                                DO NOTHING;
                             """);
            if(numberOfrows < 1)
            {
                Errors.Add("option", [$"conflict on option title : {dbOption.Title}, it already exists."]);
                return ServiceResult<OptionResponseDto?>.Fail(CrudResult.Conflict, errors:Errors); 
            }
            return ServiceResult<OptionResponseDto?>.Ok(dbOption.ToResponse());
        }


        // delete option, implementation
        public async Task<ServiceResult> RemoveAsync(Guid initiatorId, 
                    Guid electionId, Guid optionId)
        {  
            Dictionary<string, List<string>> Errors = new(); 

            // get initiator election
            var election = await _Cache.GetDataAsync($"election:{electionId}", async () =>
                                        await _DbContext.Elections.Include(e => e.Options)
                                                        .AsNoTracking()
                                                        .FirstOrDefaultAsync(e => 
                                                        e.Id == electionId 
                                                        && e.InitiatorId == initiatorId)
                                        );
            if(election == null)
            {
                Errors.Add("election", ["you did not initiated this election",
                 "or it does not even exist"]);
                return ServiceResult.Fail(CrudResult.NotFound, errors:Errors);
            }

            var numberOfrows = await _DbContext.Database.ExecuteSqlAsync($"""
            DELETE FROM options WHERE id = {optionId} AND election_id = {electionId};
            """);
            // check if option is found
            if (numberOfrows < 1)
            {
                Errors.Add("option",[$"no option found with id: {optionId}."]);
                return ServiceResult.Fail(CrudResult.NotFound, Errors);
            }
            // remove cached data if it exists
            await _Cache.RemoveDataAsync($"election:{electionId}:option:{optionId}");
            return ServiceResult.Ok();
    
        }

        
        // update option implementation
        public async Task<ServiceResult<OptionResponseDto?>> UpdateAsync(
            Guid initiatorId, Guid electionId, Guid optionId, OptionRequestDto updatedOption)
        {
            Dictionary<string, List<string>> Errors = new(); 
            // check if related election exists
            if(electionId != updatedOption.ElectionId)
            {
                Errors.Add("election", ["option ElectionId should belong to the given election id"]);
                return ServiceResult<OptionResponseDto?>.Fail(CrudResult.Bad, errors:Errors);
            }
            var election = await _Cache.GetDataAsync($"election:{electionId}", async () =>
                                        await _DbContext.Elections.Include(e => e.Options)
                                                        .AsNoTracking()
                                                        .FirstOrDefaultAsync(e => 
                                                        e.Id == electionId 
                                                        && e.InitiatorId == initiatorId)
                                        );
            // check whether the election exist
            if(election == null)
            {
                Errors.Add("election", ["you did not initiated this election",
                 "or it does not even exist"]);
                return ServiceResult<OptionResponseDto?>.Fail(CrudResult.NotFound, errors:Errors);
            }
            
            var option = election.Options.FirstOrDefault(e => e.Id == optionId);
            // check whether election exists
            if(option == null)
            {
                Errors.Add("option", ["option does not exist"]);
                return ServiceResult<OptionResponseDto?>.Fail(CrudResult.NotFound, errors:Errors);
            }
            // execute update
            var numberOfrows = await _DbContext.Database.ExecuteSqlAsync($"""
                                UPDATE options SET title = {updatedOption.Title}
                                WHERE id = {optionId} ON CONFLICT (election_id, title) DO NOTHING;
                             """);
            // if no row is affected
            if(numberOfrows < 1)
            {
                Errors.Add("option", ["Internal error occured.", "Or a conflict occurred."]);
                return ServiceResult<OptionResponseDto?>.Fail(CrudResult.InternalError, errors:Errors);
            }
            option.Title = updatedOption.Title;
            return  ServiceResult<OptionResponseDto?>.Ok(option.ToResponse());
        }
    }
}