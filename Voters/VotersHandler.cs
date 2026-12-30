
using System.Text.Json;
using ConfidentVotesAPI.Models;
using Microsoft.AspNetCore.Mvc;
using ConfidentVotesAPI.CustomExceptionHandling;
using Serilog;
using Microsoft.EntityFrameworkCore;
using ConfidentVotesAPI;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Query;
using ConfidentVotesAPI.Cache;
using Namotion.Reflection;

namespace ConfidentVotesAPI.Services
{
    /// <summary>
    /// voters service interface
    /// </summary>
    public interface IVotersHandler
    {       
        /// <summary>
        ///  get voters given pagination parameters, user id and election id
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="electionId"></param>
        /// <param name="paginationLength"></param>
        /// <param name="page"></param>
        /// <returns>Task of ServiceResult<HashSet<VoterResponseDto>> containing the async operation</returns>
        public Task<ServiceResult<HashSet<VoterResponseDto>>> GetByPaginationAsync(
            Guid userId, Guid electionId, 
        int paginationLength, int page);
        /// <summary>
        /// get voter by id given the userId and election id
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="electionId"></param>
        /// <param name="id"></param>
        /// <returns>Task of ServiceResult<VoterResponseDto?> containing the async operation</returns>
        public Task<ServiceResult<VoterResponseDto?>> GetByIdAsync(Guid userId, Guid electionId, Guid id);
        /// <summary>
        /// Add new voter to an election
        /// </summary>
        /// <param name="initiatorId"></param>
        /// <param name="electionId"></param>
        /// <param name="Voter"></param>
        /// <returns>Task of ServiceResult<VoterResponseDto?> containing the async operation</returns>
        public  Task<ServiceResult<VoterResponseDto?>> AddAsync(Guid initiatorId,
                                 Guid electionId, VoterRequestDto Voter);
        /// <summary>
        ///  delete a voter from an election
        /// </summary>
        /// <param name="initiatorId"></param>
        /// <param name="electionId"></param>
        /// <param name="id"></param>
        /// <returns>Task of ServiceResult containing the async operation</returns>
        public  Task<ServiceResult> RemoveAsync(Guid initiatorId, Guid electionId, Guid id);
        /// <summary>
        /// update an existing voter
        /// </summary>
        /// <param name="initiatorId"></param>
        /// <param name="electionId"></param>
        /// <param name="Id"></param>
        /// <param name="Voter"></param>
        /// <returns>Task of ServiceResult<VoterResponseDto?> containing the async operation</returns>
        public  Task<ServiceResult<VoterResponseDto?>> UpdateAsync(Guid initiatorId, Guid electionId, 
                                                         Guid Id, VoterRequestDto Voter);
        
    }
    /// <summary>
    ///  voters service implementation
    /// </summary>
    public class VotersHandler : IVotersHandler
    {   
        public VotersHandler(ConfidentVotesDbContext dbContext
              , ICacheHandler cacheHandler )
        {
            _ServiceId = new Random().Next(5000, 6000);
            _DbContext = dbContext;
            _Cache = cacheHandler;
        }
        private readonly int _ServiceId;
        private ConfidentVotesDbContext _DbContext;
        private ICacheHandler _Cache;


        // get voter of an election by pagination 
        public  async Task<ServiceResult<HashSet<VoterResponseDto>>> GetByPaginationAsync(
            Guid userId, Guid electionId, 
        int paginationLength, int page = 0)
        {
            
            Dictionary<string, List<string>> errors = new();

            var offSet = int.Max(page, 0)*paginationLength;
            var length = int.Max(1, paginationLength);

            var voters = await _DbContext.Database.SqlQuery<Voter>($"""
                SELECT * FROM voters WHERE election_id = {electionId} 
                ORDER BY id, app_user_id
                OFFSET {offSet}
                LIMIT {length};
            """).ToHashSetAsync();
            // check if current user is a voter 
            if(!voters.Any(e => e.AppUserId == userId))
            {
                errors.Add("voter", [$"you are not allowed to have info about election voters"]);
                return ServiceResult<HashSet<VoterResponseDto>>.Fail(CrudResult.NotAllowed, errors);
            }
            return  ServiceResult<HashSet<VoterResponseDto>>.Ok(voters.Select(e => e.ToResponse()).ToHashSet());
        }

        // get voter by id, implementation
        public async Task<ServiceResult<VoterResponseDto?>> GetByIdAsync(Guid userId, Guid electionId, Guid id)
        {
            Dictionary<string, List<string>> errors = new();
            // find a voter that belong to current election with id 
            var voter = await _Cache.GetDataAsync($"election:{electionId}:voter:{id}",
            async () => await _DbContext.Voters.Include(e => e.Election).AsNoTracking()
                                               .FirstOrDefaultAsync(e => 
                                                e.Id == id && e.ElectionId == electionId));
            // check whether election is found
            if(voter == null)
            {
                errors.Add("voter", [$"can't find voter with id: {id}"]);
                return ServiceResult<VoterResponseDto?>.Fail(CrudResult.NotFound, errors );
            }
        
            // voter is found but the current user is neither voter nor initiator
            if(voter.AppUserId != userId && voter.Election.InitiatorId != userId)
            {

                errors.Add("voter", [$"you are not allowed to have info about voter with id: {id}"]);
                return ServiceResult<VoterResponseDto?>.Fail(CrudResult.NotAllowed, errors ); 
            }
            
            return ServiceResult<VoterResponseDto?>.Ok(voter.ToResponse());
        }

        // add new voter to an election, implementation
        public async Task<ServiceResult<VoterResponseDto?>> AddAsync(Guid initiatorId,
                                 Guid electionId, VoterRequestDto newVoter)
        {  
            Dictionary<string, List<string>> errors = new(); 
            var election = await _Cache.GetDataAsync($"election:{electionId}",  () => 
             _DbContext.Elections.AsNoTracking().FirstOrDefaultAsync(
                                                    e => e.Id == electionId 
                                                    && e.InitiatorId == initiatorId));
            // check if user initiated election is found
            if(election == null)
            {
                errors.Add("election", [$@"you have not initiated an election
                  having both id : {electionId}
                  and initiator_id : {initiatorId}"]);
                return ServiceResult<VoterResponseDto?>.Fail(CrudResult.NotFound, errors );  
            }
            if(election.ElectionEnd < DateTimeOffset.UtcNow)
            {
                errors.Add("election", [$@"election with id : {electionId} has ended"]);
                return ServiceResult<VoterResponseDto?>.Fail(CrudResult.NotAllowed, errors);
            }
            var voter = newVoter.ToVoter();
            var rowsNumber = await _DbContext.Database.ExecuteSqlAsync($"""
            INSERT INTO voters (id, weight, election_id, app_user_id, has_voted)
            VALUES ({voter.Id}, {voter.Weight}, {voter.ElectionId}, {voter.AppUserId}, {voter.HasVoted})
            ON CONFLICT (election_id, app_user_id) DO NOTHING;
            """);
            //
            if(rowsNumber < 1)
            {
                errors.Add("voter", ["internal error or conflict of data: tuple (election_id, app_user_id) must be  unique"]);
                return ServiceResult<VoterResponseDto?>.Fail(CrudResult.Conflict, errors);
            }
            return ServiceResult<VoterResponseDto?>.Ok(voter.ToResponse());
            
        }

        // remove an existing voter, implementation
        public async Task<ServiceResult> RemoveAsync(Guid initiatorId, Guid electionId, Guid id)
        {  
            Dictionary<string, List<string>> errors = new();
            
            var election = await _Cache.GetDataAsync($"election:{electionId}",  () => 
             _DbContext.Elections.AsNoTracking().FirstOrDefaultAsync(
                                                    e => e.Id == electionId 
                                                    && e.InitiatorId == initiatorId));
            // check if user initiated election is found
            if(election == null)
            {
                errors.Add("election", [$@"you have not initiated an election
                  having both id : {electionId}
                  and initiator_id : {initiatorId}"]);
                return ServiceResult.Fail(CrudResult.NotFound, errors );  
            }
            var rowsNumber = await _DbContext.Database.ExecuteSqlAsync($"""
            DELETE FROM voters WHERE id = {id} AND election_id = {electionId};
            """);
            
            if(rowsNumber < 1)
            {
                errors.Add("voter", ["internal error"] );
                return ServiceResult.Fail(CrudResult.InternalError, errors);
            }
            // remove cached data if exist
            await _Cache.RemoveDataAsync($"election:{electionId}:voter:{id}");
            return ServiceResult.Ok();
    
        }
        // update an existing voter, implementation
        public async Task<ServiceResult<VoterResponseDto?>> UpdateAsync(Guid initiatorId, Guid electionId, 
                                                         Guid id, VoterRequestDto updatedVoter)
        {
            Dictionary<string, List<string>> errors = new();
            if(electionId != updatedVoter.ElectionId)
            {
                errors.Add("voter", [$@"Incorrect data: voter election id must
                 be the same as the current election"]);
            }
            var voter = await _Cache.GetDataAsync($"election:{electionId}:voter:{id}",
            async () => await _DbContext.Voters.Include(e => e.Election).AsNoTracking()
                                               .FirstOrDefaultAsync(e => 
                                                e.Id == id && e.ElectionId == electionId));
            
            if(voter == null)
            {
                errors.Add("voter", [$"can't find voter with id: {id}"]);
                return ServiceResult<VoterResponseDto?>.Fail(CrudResult.NotFound, errors );
            }
            // if voter exist but current operation initiator is not the election initiator
            if(voter.Election.InitiatorId != initiatorId)
            {
                errors.Add("voter", [$"your are not allowed to change this voter"]);
                return ServiceResult<VoterResponseDto?>.Fail(CrudResult.NotAllowed, errors );
            }
            var rowsNumber = await _DbContext.Database.ExecuteSqlAsync($"""
            UPDATE  voters SET weight = {updatedVoter.Weight} WHERE id = {id} AND election_id = {electionId};
            """);
            if(rowsNumber < 1)
            {
                errors.Add("voter", ["can't update voter, an internal error occurred"] );
                return ServiceResult<VoterResponseDto?>.Fail(CrudResult.InternalError, errors);
            }
            return ServiceResult<VoterResponseDto?>.Ok(voter.ToResponse());
        }

    }
}