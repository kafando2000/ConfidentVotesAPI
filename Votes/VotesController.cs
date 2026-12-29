

using Microsoft.AspNetCore.Mvc;
using ConfidentVotesAPI.Models;
using System.Reflection;
using System.Text.Json;
using ConfidentVotesAPI.Services;
using Microsoft.AspNetCore.Authorization;
using ConfidentVotesAPI.Cache;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using MassTransit.Internals.ImTools;

namespace ConfidentVotesAPI.Controllers
{
    [ApiController]

    //[Route("confidentvotesapi/[controller]")]
    [Route("confidential-votes/api/elections")]
    // the class must be public
    public class VotesController : ControllerBase
    {   
        public required IVotesHandler  _MyVotesHandler ;
        // when the controller is create the only one instance of 
        // IProductsHandler will be used or reused
        public VotesController(IVotesHandler votesHandler)
        {
            _MyVotesHandler = votesHandler;
        }
        /* ############### GET ############*/
        [HttpGet("{ElectionId:Guid}/Voters/{VoterId:Guid}/vote")]
        [Authorize] 
        [EndpointSummary("get vote by id")]
        [EndpointDescription("get a vote  by id if it exists.")]
        [ProducesResponseType(typeof(VoteResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<VoteResponseDto>> GetbyId(Guid ElectionId, Guid VoterId)
        {
            // get user id
            var userId = User.FindFirstValue(JwtRegisteredClaimNames.Jti);
            if(! Guid.TryParse(userId, out Guid OutPut))
            {
                return BadRequest("this is not a user");
            }
            var result = await _MyVotesHandler.GetByIdAsync(OutPut, ElectionId, VoterId);
            return result.IsSuccess ? Ok(result.Data) : BadRequest($"{result.Errors}");
            
        }
         /* ############### POST ############*/
       
        [HttpPost("{ElectionId:Guid}/Voters/{VoterId:Guid}/vote")]
        [Authorize]  
        [EndpointSummary("create a vote by id")]
        [EndpointDescription("create a vote if it does not exist if it exists, update operation will happen.")]
        [ProducesResponseType(typeof(VoteResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<VoteResponseDto>> Create(Guid ElectionId, Guid VoterId , VoteRequestDto newVote)
        {
            // get user id
            var userId = User.FindFirstValue(JwtRegisteredClaimNames.Jti);
            if(! Guid.TryParse(userId, out Guid OutPut))
            {
                return BadRequest("this is not a user");
            }

            var result = await _MyVotesHandler.AddAsync(OutPut, ElectionId, VoterId,newVote);
            if(!result.IsSuccess)
            {
                return BadRequest($"{result.Errors}") ;             
            }
            return Ok(result.Data);
        }
        /* ############### PUT ############*/
        [Authorize] 
        [HttpPut("{ElectionId:Guid}/Voters/{VoterId:Guid}/vote")] 
        [EndpointSummary("Update a vote by id")]
        [EndpointDescription("Update a vote given new option but will be vote creation if vote does not exist.")]
        [ProducesResponseType(typeof(AcceptedAtActionResult), StatusCodes.Status202Accepted)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<VoteResponseDto>> Update(Guid ElectionId, Guid VoterId, VoteRequestDto updatedVote)
        {

            // get user id
            var userId = User.FindFirstValue(JwtRegisteredClaimNames.Jti);
            if(! Guid.TryParse(userId, out Guid OutPut))
            {
                return BadRequest("this is not a user");
            }
           
            var result = await _MyVotesHandler.AddAsync(OutPut, ElectionId, VoterId, updatedVote);
            if(!result.IsSuccess)
            {
                return BadRequest($"{result.Errors}");  
            }
            return AcceptedAtAction(actionName:nameof(GetbyId), 
                       routeValues: new {id = result.Data?.Id}, 
                       value:updatedVote);
        }

        /* ############### DELETE ############*/
        [Authorize] 
        [HttpDelete("{ElectionId:Guid}/Voters/{VoterId:Guid}/vote")] 
        [EndpointSummary("Delete vote by id")]
        [EndpointDescription("Delete a vote given its id.")]
        [ProducesResponseType(typeof(NoContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<VoteResponseDto>> Delete(Guid ElectionId, Guid VoterId)
        {
            // get user id
            var userId = User.FindFirstValue(JwtRegisteredClaimNames.Jti);
            if(! Guid.TryParse(userId, out Guid OutPut))
            {
                return BadRequest("this is not a user");
            }
            var result = await _MyVotesHandler.RemoveAsync(OutPut, ElectionId, VoterId);
            return result.IsSuccess ? NoContent() : BadRequest(
                                                    result.Errors
                                                    );
        }
    }
}