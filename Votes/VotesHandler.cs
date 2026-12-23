
using System.Text.Json;
using ConfidentVotesAPI.Models;
using Microsoft.AspNetCore.Mvc;
using ConfidentVotesAPI.CustomExceptionHandling;
using Serilog;
using Microsoft.EntityFrameworkCore;
using ConfidentVotesAPI;
using Microsoft.AspNetCore.Identity;

namespace ConfidentVotesAPI.Services
{
    public interface IVotesHandler
    {   
        public Task<ServiceResult<HashSet<VoteResponseDto>>> GetVotesAsync();
        public Task<ServiceResult<VoteResponseDto?>> GetVoteByIdAsync(Guid id);
        public  Task<ServiceResult<VoteResponseDto?>> addVoteAsync(VoteRequestDto Vote);
        public  Task<ServiceResult<bool>> RemoveVoteAsync(Guid id);
        public  Task<ServiceResult<VoteResponseDto?>> UpdateVoteAsync(Guid Id, VoteRequestDto Vote);
        
    }
    public class VotesHandler : IVotesHandler
    {   
        public VotesHandler(ConfidentVotesDbContext dbContext, IOptionsHandler optionsHandler, 
              IVotersHandler votersHandler )
        {
            _ServiceId = new Random().Next(5000, 6000);
            _DbContext = dbContext;
            _OptionsHandler = optionsHandler;
            _VotersHandler = votersHandler;
        }
        private readonly int _ServiceId;
        private ConfidentVotesDbContext _DbContext;
        private IOptionsHandler _OptionsHandler;
        private IVotersHandler _VotersHandler;
        // Votes list
        //private List<Vote> Votes = new List<Vote>();
        public async Task<VoteResponseDto?> GetVoteByIdAsync(Guid id)
        {
            var vote = await _DbContext.Votes
                                       .FirstOrDefaultAsync(p => p.Id == id);
            return vote?.ToResponse();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="newVote"></param>
        /// <returns></returns>
        public async Task<ServiceResult<VoteResponseDto?>> addVoteAsync(VoteRequestDto newVote)
        {   
            Dictionary<string, string[]> errors = new();
            var relatedVoter = await _VotersHandler.GetVoterByIdAsync(newVote.VoterId);
            var relatedOption = await  _OptionsHandler.GetOptionByIdAsync(newVote.OptionId);
            var existingVote = await _DbContext.Votes.AsNoTracking().FirstOrDefaultAsync(e => 
                                                                    e.VoterId == newVote.VoterId && 
            
                                                                    e.OptionId == newVote.OptionId);
            if(existingVote != null)
            {
                errors.Add("vote", ["Someone has already voted with theses data"]);
                return ServiceResult<VoteResponseDto?>.Fail(CrudResult.Conflict, errors);
            }                                                        
            if(relatedVoter == null)
            {
                errors.Add("voter", ["given Id is not related to any voter."]);
            }
            if(relatedOption == null)
            {
                errors.Add("option", ["given Id is not related to any option."]);
            }
            if(errors.Count > 0)
            {
                return ServiceResult<VoteResponseDto?>.Fail(CrudResult.Bad, errors);
            }
            // if difference between voter election and option election
            if(relatedVoter?.ElectionId != relatedOption?.ElectionId)
            {
                errors.Add("voter", ["you are not allowed to vote in this election"]);
                return ServiceResult<VoteResponseDto?>.Fail(CrudResult.NotAllowed, errors);
            }
    
            var dbVote = newVote.ToVote();
           _DbContext.Add(dbVote);
           await _DbContext.SaveChangesAsync();
           return ServiceResult<VoteResponseDto?>.Ok(dbVote.ToResponse());
        }
        // error handling hear : specific error handling
        public async Task<bool> RemoveVoteAsync(Guid id)
        {  
            bool isDeleted = false;
            var vote = await _DbContext.FindAsync<Vote>(id);
            if (vote == null)
            {
               return isDeleted;
            }
            _DbContext.Remove(vote);
            await _DbContext.SaveChangesAsync();
            return !isDeleted;
    
        }
        public async Task<VoteResponseDto?> UpdateVoteAsync(Guid id, VoteRequestDto updatedVote)
        {
            var trackedVote = await _DbContext.FindAsync<Vote>(id);
            var updatedVoteOption = await  _OptionsHandler.GetOptionByIdAsync(updatedVote.OptionId);
            if (trackedVote == null || trackedVote.VoterId != updatedVote.VoterId || updatedVoteOption == null)
            {
               return null;
            }
            var trackedVoteOption = await  _OptionsHandler.GetOptionByIdAsync(trackedVote.OptionId);
            if( trackedVoteOption == null || trackedVoteOption.ElectionId != updatedVoteOption.ElectionId)
            {
                return null;
            }
            trackedVote.OptionId = updatedVote.OptionId;
            trackedVote.Confidence = updatedVote.Confidence;
            await _DbContext.SaveChangesAsync();
            return trackedVote.ToResponse();
        }
        public async Task<ServiceResult<HashSet<VoteResponseDto>>> GetVotesAsync()
        {
            return ServiceResult<HashSet<VoteResponseDto>>
            .Ok(await _DbContext.Votes.Select(ev => ev.ToResponse()).ToHashSetAsync());
        }

    }
} 