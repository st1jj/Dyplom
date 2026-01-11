using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SDOPL.Core.Application.Patients.Commands;
using SDOPL.Core.Application.Patients.Queries;
using System.Security.Claims;

namespace SDOPL.Controllers
{
    
        [Authorize]
        [ApiController]
        [Route("api/[controller]")]
        public class PatientsController : ControllerBase
        {
            private readonly UpdateContactCommandHandler _updateContactHandler;
            private readonly GetPatientHistoryQueryHandler _historyHandler;
            private readonly GetPatientPrescriptionsQueryHandler _prescriptionsHandler;
            private readonly GetPatientReferralsQueryHandler _referralsHandler;
            private readonly GetPatientRecommendationsQueryHandler _recommendationsHandler;
            private readonly GetChildrenQueryHandler _childrenHandler;

            public PatientsController(
                UpdateContactCommandHandler updateContactHandler,
                GetPatientHistoryQueryHandler historyHandler,
                GetPatientPrescriptionsQueryHandler prescriptionsHandler,
                GetPatientReferralsQueryHandler referralsHandler,
                GetPatientRecommendationsQueryHandler recommendationsHandler,
                GetChildrenQueryHandler childrenHandler)
            {
                _updateContactHandler = updateContactHandler;
                _historyHandler = historyHandler;
                _prescriptionsHandler = prescriptionsHandler;
                _referralsHandler = referralsHandler;
                _recommendationsHandler = recommendationsHandler;
                _childrenHandler = childrenHandler;
            }

            [HttpGet("visits")]
            public async Task<IActionResult> GetVisits()
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var visits = await _historyHandler.Handle(new GetPatientHistoryQuery(userId));
                return Ok(visits);
            }

            [HttpGet("prescriptions")]
            public async Task<IActionResult> GetPrescriptions()
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var prescriptions = await _prescriptionsHandler.Handle(new GetPatientPrescriptionsQuery(userId));
                return Ok(prescriptions);
            }

            [HttpGet("referrals")]
            public async Task<IActionResult> GetReferrals()
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var referrals = await _referralsHandler.Handle(new GetPatientReferralsQuery(userId));
                return Ok(referrals);
            }

            [HttpGet("recommendations")]
            public async Task<IActionResult> GetRecommendations()
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var recommendations = await _recommendationsHandler.Handle(new GetPatientRecommendationsQuery(userId));
                return Ok(recommendations);
            }

            [HttpPut("contact")]
            public async Task<IActionResult> UpdateContact([FromBody] UpdateContactCommand command)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                await _updateContactHandler.Handle(command, userId);
                return Ok();
            }

            [HttpGet("children")]
            public async Task<IActionResult> GetChildren()
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var children = await _childrenHandler.Handle(new GetChildrenQuery(userId));
                return Ok(children);
            }
        }
    }

