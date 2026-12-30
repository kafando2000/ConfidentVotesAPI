
using System.Text.Json;
using ConfidentVotesAPI.Models;
using Microsoft.AspNetCore.Mvc;
using ConfidentVotesAPI.CustomExceptionHandling;
using Serilog;
using Microsoft.EntityFrameworkCore;
using ConfidentVotesAPI;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Distributed;
using ConfidentVotesAPI.Cache;
namespace ConfidentVotesAPI.Services
{
    /// <summary>
    /// vote operations service
    /// </summary>
    public interface IVotesHandler
    {
        /// <summary>
        /// get a vote given the voter id
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="electionId"></param>
        /// <param name="voterId"></param>
        /// <returns>return a task of ServiceResult<VoteResponseDto?> containing the async operation</returns>  
        public Task<ServiceResult<VoteResponseDto?>> GetByIdAsync(Guid userId,
                                                         Guid electionId, Guid voterId);
        /// <summary>
        /// add or update a vote 
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="electionId"></param>
        /// <param name="voterId"></param>
        /// <param name="newVote"></param>
        /// <returns>return a task of ServiceResult<VoteResponseDto?> containing the async operation</returns>
        public  Task<ServiceResult<VoteResponseDto?>> AddAsync(Guid userId,
                                                Guid electionId, Guid voterId, VoteRequestDto newVote);
        /// <summary>
        /// add an offical vote
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="electionId"></param>
        /// <param name="voterId"></param>
        /// <param name="newVote"></param>
        /// <returns>return a task of ServiceResult<VoteResponseDto?> containing the async operation</returns>
        public  Task<ServiceResult<VoteResponseDto?>> AddOfficialAsync(Guid userId,
                                            Guid electionId, Guid voterId,
                                            VoteRequestDto newVote);
        /// <summary>
        /// remove a vote given the voter id
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="electionId"></param>
        /// <param name="voterId"></param>
        /// <returns>return a task of ServiceResult<VoteResponseDto?> containing the async operation</returns>
        public  Task<ServiceResult> RemoveAsync(Guid userId, Guid electionId, Guid voterId);
    }
    /// <summary>
    /// vote operations implementation 
    /// </summary>
    public class VotesHandler : IVotesHandler
    {   
        public VotesHandler(ConfidentVotesDbContext dbContext, ICacheHandler cache)
        {
            _ServiceId = new Random().Next(1000, 8000);
            _DbContext = dbContext;
            _Cache = cache;
        }
        private readonly int _ServiceId;
        private ConfidentVotesDbContext _DbContext;
        private ICacheHandler _Cache;


        // get vote by id implementation
        public async Task<ServiceResult<VoteResponseDto?>> GetByIdAsync(
            Guid userId, Guid electionId, Guid voterId)
        {
            Dictionary<string, List<string>> errors = new();

            // find voter and check their eligibility to get this info
            var voter = await _Cache.GetDataAsync($"election:{electionId}:voter:{voterId}",
            async () => await _DbContext.Voters.AsNoTracking().FirstOrDefaultAsync(e => 
                                                                    e.Id == voterId 
                                                                    && e.ElectionId == electionId 
                                                                    && e.AppUserId == userId));

            if(voter == null)
            {
                errors.Add("voter", ["you might not be allowed to have info from that vote",
                                     "try get info from your votes"]
                            );
                return ServiceResult<VoteResponseDto?>.Fail(CrudResult.NotAllowed, errors);
            }
            else
            {
                if (!voter.HasVoted)
                {
                    errors.Add("voter", ["you have not yet voted"]
                            );
                    return ServiceResult<VoteResponseDto?>.Fail(CrudResult.NotAllowed, errors);
                }
                
            }
            // if voter found and has voted, find his vote
            var vote = await _Cache.GetDataAsync($"election:{electionId}:voter:{voterId}:vote",
            async () => await _DbContext.Votes.AsNoTracking().FirstOrDefaultAsync(e => 
            e.VoterId == voterId));
          
            return ServiceResult<VoteResponseDto?>.Ok(vote?.ToResponse());
        }

        // add vote implementation
        public async Task<ServiceResult<VoteResponseDto?>> AddAsync(Guid userId, Guid electionId, 
                                                                        Guid voterId, 
                                                                        VoteRequestDto newVote)
        {   
            Dictionary<string, List<string>> errors = new();
            var rowsNumber = 0;

            /// find election from cache or db
            var currentElection = await _Cache.GetDataAsync($"election:{electionId}",
            async () => await _DbContext.Elections.AsNoTracking().FirstOrDefaultAsync(e => e.Id == electionId));

            /// check if the given election exist
            if(currentElection == null)
            {
                errors.Add("election", ["Election does not exist"]);
                return ServiceResult<VoteResponseDto?>
                                    .Fail(CrudResult.NotFound,
                                            errors: errors);
            }
            else
            {   
                /// election has not  started yet
                if(currentElection.ElectionStart > DateTimeOffset.Now)
                {
                    errors.Add("election", ["You can't vote, election has not yet started"]);
                    return ServiceResult<VoteResponseDto?>.Fail(CrudResult.NotAllowed, errors: errors);
                }
                /// election ended
                if (currentElection.ElectionEnd < DateTimeOffset.Now)
                {
                    errors.Add("election",["You can't vote, election has ended"]);
                    return ServiceResult<VoteResponseDto?>.Fail(CrudResult.NotAllowed, errors: errors);
                }
            }
            // get current option and make user it is part of current election
            var currentOption = await _Cache.GetDataAsync($"election:{electionId}:option:{newVote.OptionId}",
            async () => await _DbContext.Options.AsNoTracking()
                                        .FirstOrDefaultAsync(
                                            e => e.Id == newVote.OptionId
                                            && e.ElectionId == electionId));
            // check whether aoption exist
            if(currentOption == null)
            {
                errors.Add("option", ["bad option, can't find that option"]);
                return ServiceResult<VoteResponseDto?>.Fail(CrudResult.NotFound, errors: errors);
            }
            else
            {
                if(currentOption.ElectionId != electionId)
                {
                    errors.Add("option", ["bad option, option is not related to current election"]);
                    return ServiceResult<VoteResponseDto?>.Fail(CrudResult.Bad, errors: errors);
                }
            }
            // get voter
            var currentVoter = await _Cache.GetDataAsync($"election:{electionId}:voter:{voterId}",
            async () => await _DbContext.Voters.AsNoTracking().FirstOrDefaultAsync(e =>
                                                                     e.Id == voterId &&
                                                                     e.AppUserId == userId &&
                                                                     e.ElectionId == electionId));
            // no voter related to the id
            if(currentVoter == null)
            {
                errors.Add("voter",["Bad data, check whether you've given correct data",
                                     "you might not be allowed to vote here"]
                            );
                return ServiceResult<VoteResponseDto?>.Fail(CrudResult.NotAllowed, errors: errors);
            }
            
            // insert the vote if okay 
            var vote = newVote.ToVote();
            rowsNumber = await _DbContext.Database.ExecuteSqlAsync($"""
            INSERT INTO votes (id, confidence, voter_id, option_id, voted_on)
            VALUES ({vote.Id}, {vote.Confidence}, {vote.VoterId}, {vote.OptionId},
            {vote.VotedOn}) ON CONFLICT (voter_id) 
            DO UPDATE SET option_id = EXCLUDED.option_id;
            """);
            // check if no row is affected
            if(rowsNumber < 1)
            {
                errors.Add("internal error", [" something went wrong but no explicit error found"]);
                return ServiceResult<VoteResponseDto?>.Fail(CrudResult.InternalError, errors: errors);
            }
            return ServiceResult<VoteResponseDto?>.Ok(vote.ToResponse());
        }


        // remove vote given voter id implementation
        public async Task<ServiceResult> RemoveAsync(Guid userId, Guid electionId, Guid VoterId)
        {  
            Dictionary<string, List<string>> errors = new();

            // get current voter 
            var voter = _DbContext.Database.SqlQuery<Voter>($"""
            SELECT * FROM voters WHERE id = {VoterId} AND 
            election_id = {electionId} AND app_user_id = {userId};
            """);

            // check if voter with those credentials does not exist
            if(voter == null)
            {
                errors.Add("voter", ["you can't delete that vote",
                                     "you might not belong to this election",
                                     "you might have entered incorrect data"]);

                return ServiceResult.Fail(CrudResult.NotAllowed, errors);
            }
            // voter is found correct
            var rowsNumber = await _DbContext.Database.ExecuteSqlAsync($"""
                DELETE FROM votes WHERE voter_id = {VoterId};
             """);
             // check how many rows where affected
            if (rowsNumber < 1)
            {
               errors.Add("vote", ["you has not yet voted", "or an internal error occured"]);
               return ServiceResult.Fail(CrudResult.InternalError, errors);
            }
            return ServiceResult.Ok();
        }


        // add official vote implementation
        public  async Task<ServiceResult<VoteResponseDto?>> AddOfficialAsync(Guid userId, Guid electionId,
         Guid VoterId, VoteRequestDto newVote)
        {
            // need implementation later
            return ServiceResult<VoteResponseDto?>.Ok(newVote.ToVote().ToResponse());
        }

    }
} 