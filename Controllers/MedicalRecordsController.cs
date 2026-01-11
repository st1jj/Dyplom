using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SDOPL.Core.Application.MedicalRecords.Commands;
using SDOPL.Core.Application.MedicalRecords.Queries;
using SDOPL.Core.Domain.Dto;

namespace SDOPL.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MedicalRecordsController : ControllerBase
    {
        private readonly CreateMedicalRecordCommandHandler _createHandler;
        private readonly AddScanCommandHandler _scanHandler;
        private readonly AddDocumentCommandHandler _docHandler;
        private readonly GetMedicalRecordQueryHandler _getHandler;

        public MedicalRecordsController(
            CreateMedicalRecordCommandHandler createHandler,
            AddScanCommandHandler scanHandler,
            AddDocumentCommandHandler docHandler,
            GetMedicalRecordQueryHandler getHandler)
        {
            _createHandler = createHandler;
            _scanHandler = scanHandler;
            _docHandler = docHandler;
            _getHandler = getHandler;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMedicalRecordCommand command)
        {
            await _createHandler.Handle(command);
            return Ok();
        }

        [HttpPost("{id}/scan")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddScan(Guid id, [FromForm] AddScanRequest request)
        {
            using var ms = new MemoryStream();
            await request.File.CopyToAsync(ms);
            var data = ms.ToArray();

            await _scanHandler.Handle(new AddScanCommand(id, request.File.FileName, data));

            return Ok();
        }

        [HttpPost("{id}/document")]
        public async Task<IActionResult> AddDocument(Guid id, [FromBody] AddDocumentCommand command)
        {
            await _docHandler.Handle(command with { MedicalRecordId = id });
            return Ok();
        }

        [HttpGet("{patientId}")]
        public async Task<IActionResult> Get(Guid patientId)
        {
            var record = await _getHandler.Handle(new GetMedicalRecordQuery(patientId));
            return Ok(record);
        }
    }
}
