

using Microsoft.AspNetCore.Mvc;
using ConfidentVotesAPI.Models;
using System.Reflection;
using System.Text.Json;
using ConfidentVotesAPI.Services;
using Microsoft.AspNetCore.Authorization;
using MassTransit.Internals.ImTools;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ConfidentVotesAPI.Controllers
{
    [ApiController]

    //[Route("confidentvotesapi/[controller]")]
    [Route("confidential-votes/api/elections")]
    // the class must be public
    public class VotersController : ControllerBase
    {   
        public required IVotersHandler  _MyVotersHandler ;
        // when the controller is create the only one instance of 
        // IProductsHandler will be used or reused
        public VotersController(IVotersHandler VotersHandler)
        {
            _MyVotersHandler = VotersHandler;
        }
        /* ############### GET ############*/
        [Authorize]
        [HttpGet("{ElectionId:Guid}/voters")]
        [EndpointSummary("get voters given pagination parameters.")]
        [EndpointDescription(@"get voters that belong to the current election. current 
        operation initiator must be logged-in and
        participant of the election")]
        [ProducesResponseType(typeof(HashSet<VoterResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BadRequestResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<HashSet<VoterResponseDto>>> GetByPagination(Guid ElectionId, int page = 1, int  length = 20)
        {
            var usedLength = int.Abs(length);
            if(length > 40)
            {
                usedLength = 40;
            }
          
            if(Guid.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Jti), out Guid OutPut))
            {
                return BadRequest("Can't parse user id");
            }
            var result = await _MyVotersHandler.GetByPaginationAsync(OutPut, ElectionId, usedLength, int.Abs(page));
            if (!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Ok(result.Data);
        }

        [Authorize] 
        [HttpGet("{ElectionId:Guid}/voters/{VoterId:Guid}")]
        [EndpointSummary("get a voter given their id and election id.")]
        [EndpointDescription(@"get a voter from an election, user must be logged-in,
         he must also be part of the election")]
        [ProducesResponseType(typeof(VoterResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BadRequestResult), StatusCodes.Status400BadRequest)]

        public async Task<ActionResult<VoterResponseDto>> GetbyId(Guid ElectionId, Guid VoterId)
        {
            if(Guid.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Jti), out Guid OutPut))
            {
                return BadRequest("Can't parse user id");
            }

            var result = await _MyVotersHandler.GetByIdAsync(OutPut, ElectionId, VoterId);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Ok(result.Data);
            
            
        }
        
         /* ############### POST ############*/
        [Authorize]
        [HttpPost("{ElectionId:Guid}/voters")] 
        [EndpointSummary("get a voter given their id and election id.")]
        [EndpointDescription(@"get a voter from an election, 
        this operation initiator must be logged-in,
         he must also be the election initiator")]
        [ProducesResponseType(typeof(VoterResponseDto), StatusCodes.Status202Accepted)]
        [ProducesResponseType(typeof(BadRequestResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<VoterResponseDto>> Create(Guid ElectionId, VoterRequestDto newVoter)
        {
            if(Guid.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Jti), out Guid OutPut))
            {
                return BadRequest("Can't parse user id");
            }
            var result = await _MyVotersHandler.AddAsync(OutPut, ElectionId, newVoter);
            if(!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Accepted(result.Data);
        }
        /* ############### PUT ############*/
        [Authorize]
        [HttpPut("{ElectionId:Guid}/voters/{id:Guid}")]
        [EndpointSummary("Update an existing voter")]
        [EndpointDescription(@"update an existing voter from an election,
         this operation initiator must be logged-in and be the election initiator")]
        [ProducesResponseType(typeof(VoterResponseDto), StatusCodes.Status202Accepted)]
        [ProducesResponseType(typeof(BadRequestResult), StatusCodes.Status400BadRequest)] 
        public async Task<ActionResult<VoterResponseDto>> Update(Guid ElectionId, Guid id, VoterRequestDto updatedVoter)
        {
            if(Guid.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Jti), out Guid OutPut))
            {
                return BadRequest("Can't parse user id");
            }

            var result = await _MyVotersHandler.UpdateAsync(OutPut, ElectionId, id, updatedVoter);
            if(!result.IsSuccess)
            {
                return BadRequest(result.Errors);  
            }
            return Accepted(result.Data);
        }

        /* ############### DELETE ############*/
        [Authorize]
        [HttpDelete("{ElectionId:Guid}/voters/{id:Guid}")] 
        [EndpointSummary("delete an existing voter")]
        [EndpointDescription(@"delete an existing voter from an election, 
        this operation initiator must be logged-in and be the election initiator")]
        [ProducesResponseType(typeof(AcceptedResult), StatusCodes.Status202Accepted)]
        [ProducesResponseType(typeof(BadRequestResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<VoterResponseDto>> Delete(Guid ElectionId, Guid id)
        {
            if(Guid.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Jti), out Guid OutPut))
            {
                return BadRequest("Can't parse user id");
            }
            var result = await _MyVotersHandler.RemoveAsync(OutPut, ElectionId, id);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Accepted();
        }
    }
}