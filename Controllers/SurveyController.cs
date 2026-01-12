namespace Sagility.Survey.Api.Controllers
{
    using System.Collections.Generic;
    using Microsoft.AspNetCore.Mvc;
    using Sagility.Survey.Api.Models;
    using Sagility.Survey.Application.Contracts;
    using Sagility.Survey.Domain.Entities;

    [ApiController]
    [Route("api/[controller]")]
    public class SurveyController : ControllerBase
    {
        private readonly ISurveyRepository _repository;

        public SurveyController(ISurveyRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// 1) Get All survey Questions
        /// </summary>
        /// <param name="surveyId"></param>
        /// <returns></returns>
        [HttpGet("{surveyId:int}")]
        public IActionResult GetSurveyDefinition(int surveyId)
        {
            var survey = _repository.GetSurveyDefinition(surveyId);
            if (survey == null)
            {
                return NotFound(new { Message = "Survey not found or inactive." });
            }

            return Ok(survey);
        }

        // 2) Start survey (create SurveyResponse)
        // POST: api/survey/start
        [HttpPost("start")]
        public IActionResult StartSurvey([FromBody] StartSurveyRequest request)
        {
            if (request == null || request.SurveyId <= 0)
            {
                return BadRequest(new { Message = "Invalid SurveyId." });
            }

            var responseId = _repository.StartSurveyResponse(request.SurveyId, request.UserId);
            if (responseId <= 0)
            {
                return StatusCode(500, new { Message = "Unable to start survey." });
            }

            return Ok(new { ResponseId = responseId });
        }

        // 3) Get a section for a given response + sectionOrder
        // GET: api/survey/responses/{responseId}/sections/{sectionOrder}
        [HttpGet("responses/{responseId:long}/sections/{sectionOrder:int}")]
        public IActionResult GetSectionForResponse(long responseId, int sectionOrder)
        {
            var section = _repository.GetSectionForResponse(responseId, sectionOrder);
            if (section == null)
            {
                return NotFound(new { Message = "Section not found for given response and order." });
            }

            return Ok(section);
        }

        // 4) Save section responses
        // POST: api/survey/responses/{responseId}/sections
        [HttpPost("responses/{responseId:long}/sections")]
        public IActionResult SaveSectionResponses(long responseId, [FromBody] SaveSectionRequest request)
        {
            if (request == null || request.SectionId <= 0)
            {
                return BadRequest(new { Message = "Invalid SectionId or payload." });
            }

            var answers = new List<SaveSectionAnswer>();
            if (request.Answers != null)
            {
                for (int i = 0; i < request.Answers.Count; i++)
                {
                    var a = request.Answers[i];
                    var answer = new SaveSectionAnswer
                    {
                        QuestionId = a.QuestionId,
                        AnswerText = a.AnswerText,
                        SelectedOptionId = a.SelectedOptionId,
                        SelectedOptionIds = a.SelectedOptionIds,
                        Rating = a.Rating
                    };
                    answers.Add(answer);
                }
            }

            var result = _repository.SaveSectionResponses(responseId, request.SectionId, answers);

            if (!result.Ok)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        // 5) Get progress
        // GET: api/survey/responses/{responseId}/progress
        [HttpGet("responses/{responseId:long}/progress")]
        public IActionResult GetProgress(long responseId)
        {
            var progress = _repository.GetSurveyProgress(responseId);
            return Ok(progress);
        }

        // 6) Complete survey
        // POST: api/survey/responses/{responseId}/complete
        [HttpPost("responses/{responseId:long}/complete")]
        public IActionResult Complete(long responseId)
        {
            _repository.CompleteSurveyResponse(responseId);
            return Ok(new { Ok = true, Message = "Survey marked as completed." });
        }
    }
}
