

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ConfidentVotesAPI.Models;
using System.Reflection;
using System.Text.Json;
using ConfidentVotesAPI.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ConfidentVotesAPI.Controllers
{
    [ApiController]

    //[Route("confidentvotesapi/[controller]")]
    [Route("confidentvotes/api/elections")]
    // the class must be public
    public class OptionsController : ControllerBase
    {   
        public required IOptionsHandler  _MyOptionsHandler ;
        // when the controller is create the only one instance of 
        // IProductsHandler will be used or reused
        public OptionsController(IOptionsHandler optionsHandler)
        {
            _MyOptionsHandler = optionsHandler;
        }
        /* ############### GET ############*/
        [Authorize]
        [HttpGet("{ElectionId:Guid}/options/{OptionId:Guid}")]
        [EndpointSummary("get an option related to an election by id")]
        [EndpointDescription(@"get an option given its id and the election id to which it is related.
        Operation initiator must be logged-in and initiator of the current election specified by the 
        election id.
        ")]
        [ProducesResponseType(typeof(OptionResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(BadRequestResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<OptionResponseDto>> GetbyId(Guid ElectionId, Guid OptionId)
        {
            var userId = User.FindFirstValue(JwtRegisteredClaimNames.Jti);
            if(! Guid.TryParse(userId, out Guid OutPut))
            {
                return BadRequest("this is not a user");
            }
            var result = await _MyOptionsHandler.GetByIdAsync(OutPut, ElectionId, OptionId);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Errors);
            
        } 
         /* ############### POST ############*/
        [HttpPost("{ElectionId:Guid}/options")]
        [Authorize]
        [EndpointSummary("add a new option related to an election")]
        [EndpointDescription(@"add a new option, 
        given the election id to which it is related.
        Operation initiator must be logged-in and initiator of the current election specified by the 
        election id.
        ")]
        [ProducesResponseType(typeof(OptionResponseDto), StatusCodes.Status202Accepted)]
        [ProducesResponseType(typeof(BadRequestResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<OptionResponseDto>> Create(Guid ElectionId,
          OptionRequestDto newOption)
        {
            var userId = User.FindFirstValue(JwtRegisteredClaimNames.Jti);
            if(! Guid.TryParse(userId, out Guid OutPut))
            {
                return BadRequest("this is not a user");
            }
            var result = await _MyOptionsHandler.AddAsync(OutPut, ElectionId, newOption);
            if(!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Accepted(result.Data);
        }
        /* ############### PUT ############*/
        [Authorize]
        [HttpPut("{ElectionId:Guid}/options/{OptionId:Guid}")] 
        [EndpointSummary("update an existing option related to an election by id")]
        [EndpointDescription(@"update an existing option, 
        given its id and the election id to which it is related.
        Operation initiator must be logged-in and initiator of the current election specified by the 
        election id.
        ")]
        [ProducesResponseType(typeof(OptionResponseDto), StatusCodes.Status202Accepted)]
        [ProducesResponseType(typeof(BadRequestResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<OptionResponseDto>> Update(Guid ElectionId, 
                                                            Guid OptionId, 
                                                            OptionRequestDto updatedOption)
        {
            var userId = User.FindFirstValue(JwtRegisteredClaimNames.Jti);
            if(! Guid.TryParse(userId, out Guid OutPut))
            {
                return BadRequest("this is not a user");
            }
            var result = await _MyOptionsHandler.UpdateAsync(OutPut, ElectionId, OptionId, updatedOption);
            if(!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Accepted(result.Data);
        }

        /* ############### DELETE ############*/
        [Authorize]
        [HttpDelete("{ElectionId:Guid}/options/{OptionId:Guid}")] 
        [EndpointSummary("delete an existing option related to an election by id")]
        [EndpointDescription(@"delete an existing option, 
        given its id and the election id to which it is related.
        Operation initiator must be logged-in and initiator of the current election specified by the 
        election id.")]
        [ProducesResponseType(typeof(OptionResponseDto), StatusCodes.Status202Accepted)]
        [ProducesResponseType(typeof(BadRequestResult), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Delete(Guid ElectionId, Guid id)
        {
            var userId = User.FindFirstValue(JwtRegisteredClaimNames.Jti);
            if(! Guid.TryParse(userId, out Guid OutPut))
            {
                return BadRequest("couldn't user credentials");
            }
            var result = await _MyOptionsHandler.RemoveAsync(OutPut, ElectionId, id);
            
            return result.IsSuccess ? Accepted() : 
                                        BadRequest(result.Errors);
        }
    }
}