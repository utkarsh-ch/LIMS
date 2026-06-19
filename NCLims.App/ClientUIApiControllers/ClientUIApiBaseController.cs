using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using NCLims.Data;

namespace NCLims.App.ClientUIApiControllers
{
    /// <summary>
    /// Base controller for Client UI API controllers that provides common functionality
    /// for extracting labId and stateId from request headers
    /// </summary>
    public abstract class ClientUIApiBaseController : ControllerBase
    {
        protected readonly NCLimsContextFactory _ctxFactory;

        protected ClientUIApiBaseController(NCLimsContextFactory ctxFactory)
        {
            _ctxFactory = ctxFactory;
        }

        /// <summary>
        /// Gets the current user's ID from the JWT claims
        /// </summary>
        protected int UserId
        {
            get
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdClaim, out var userId))
                {
                    return userId;
                }
                throw new InvalidOperationException("User ID not found in claims or invalid format");
            }
        }

        /// <summary>
        /// Gets the Lab ID from the request headers
        /// </summary>
        protected int LabId
        {
            get
            {
                if (Request.Headers.TryGetValue("X-Lab-Id", out var labIdHeader) && 
                    int.TryParse(labIdHeader, out var labId))
                {
                    return labId;
                }
                throw new InvalidOperationException("Lab ID not found in request headers or invalid format");
            }
        }

        /// <summary>
        /// Gets the State ID from the request headers
        /// </summary>
        protected int StateId
        {
            get
            {
                if (Request.Headers.TryGetValue("X-State-Id", out var stateIdHeader) && 
                    int.TryParse(stateIdHeader, out var stateId))
                {
                    return stateId;
                }
                throw new InvalidOperationException("State ID not found in request headers or invalid format");
            }
        }

        /// <summary>
        /// Tries to get the Lab ID from the request headers
        /// </summary>
        protected bool TryGetLabId(out int labId)
        {
            labId = 0;
            return Request.Headers.TryGetValue("X-Lab-Id", out var labIdHeader) && 
                   int.TryParse(labIdHeader, out labId);
        }

        /// <summary>
        /// Tries to get the State ID from the request headers
        /// </summary>
        protected bool TryGetStateId(out int stateId)
        {
            stateId = 0;
            return Request.Headers.TryGetValue("X-State-Id", out var stateIdHeader) && 
                   int.TryParse(stateIdHeader, out stateId);
        }
    }
}