

using Microsoft.AspNetCore.Mvc;
using ConfidentVotesAPI.Models;
using System.Reflection;
using System.Text.Json;
using ConfidentVotesAPI.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace ConfidentVotesAPI.Controllers
{
    [ApiController]

    //[Route("confidentvotesapi/[controller]")]
    [Route("confidential-votes/api/elections")]
    // the class must be public
    public class ElectionsController : ControllerBase
    {   
     
        public required IElectionsHandler  _MyElectionsHandler ;

        // when the controller is create the only one instance of 
        // IProductsHandler will be used or reused
        public ElectionsController(IElectionsHandler electionsHandler)
        {
            _MyElectionsHandler = electionsHandler;
        }


        /* ############### GET ############*/
        [Authorize]
        [HttpGet("allowed")]
        [EndpointSummary("get user allowed elections")]
        [EndpointDescription("get all the elections in which the signed-in user is a voter")]
        [ProducesResponseType(typeof(HashSet<OptionResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BadRequestResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<HashSet<OptionResponseDto>>> GetUserAllowedElections()
        {
            if(!Guid.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Jti), out Guid OutPut))
            {
               return BadRequest("user data are not valid");
            }
            var result = await _MyElectionsHandler.GetAllowedForUserIdAsync(OutPut);
            //
            if (!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Ok(result.Data);
        }

        [Authorize]
        [HttpGet("initiated")]
        [EndpointSummary("get user initiated elections")]
        [EndpointDescription("get all the elections that the signed-in user has initiated")]
        [ProducesResponseType(typeof(HashSet<OptionResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BadRequestResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<HashSet<OptionResponseDto>>> GetUserInitiatedElections()
        {
            if(!Guid.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Jti), out Guid OutPut))
            {
               return BadRequest("user data are not valid") ;
            }
            var result = await _MyElectionsHandler.GetInitiatedByUserIdAsync(OutPut);
            //
            if (!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Ok(result.Data);
            
        }
        /* ############### POST ############*/
        [Authorize]
        [HttpPost] 
        [EndpointSummary("create a new election")]
        [EndpointDescription("create a new election holding signed-in user id as initiator id")]
        [ProducesResponseType(typeof(OptionResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BadRequestResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ElectionResponseDto>> Create( [FromBody] ElectionRequestDto newElection)
        {
            if(!Guid.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Jti), out Guid OutPut))
            {
               return BadRequest("user data are not valid") ;
            }
 
            var result = await _MyElectionsHandler.AddAsync(OutPut, newElection);
            if(!result.IsSuccess)
            {
                return BadRequest(result.Errors); 
            }
            return Accepted(result.Data);
        }
        /* ############### PUT ############*/
        [Authorize]
        [HttpPut("{id:Guid}")] 
        [EndpointSummary("update an existing election")]
        [EndpointDescription("update an existing election holding  signed-in user id as initiator id")]
        [ProducesResponseType(typeof(OptionResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BadRequestResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ElectionResponseDto>> Update(Guid id, ElectionRequestDto updatedElection)
        {
            if(!Guid.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Jti), out Guid OutPut))
            {
               return BadRequest("user data are not valid") ;
            }
            var result = await _MyElectionsHandler.UpdateAsync(OutPut, id, updatedElection);
            if(result.IsSuccess)
            {
                return BadRequest(result.Errors);   
            }   
            return Accepted(result.Data);
        }

        /* ############### DELETE ############*/
        [Authorize]
        [HttpDelete("{id:Guid}")] 
        [EndpointSummary("delete an existing election by id")]
        [EndpointDescription("delete an existing election holding  signed-in user id as initiator id, given its id")]
        [ProducesResponseType(typeof(OptionResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BadRequestResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ElectionResponseDto>> Delete(Guid id)
        {
            if(!Guid.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Jti), out Guid OutPut))
            {
               return BadRequest("user data are not valid") ;
            }
            var res = await _MyElectionsHandler.RemoveAsync(OutPut,id);
        
            return res.IsSuccess ? Accepted() : BadRequest(res.Errors); 
        }
    }
}