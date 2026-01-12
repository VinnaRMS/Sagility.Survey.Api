namespace Sagility.Survey.Api.Models
{
    using System.Collections.Generic;

    public class SaveSectionAnswerRequest
    {
        public int QuestionId { get; set; }
        public string AnswerText { get; set; }
        public int? SelectedOptionId { get; set; }
        public string SelectedOptionIds { get; set; }
        public int? Rating { get; set; }

        public SaveSectionAnswerRequest()
        {
            AnswerText = string.Empty;
            SelectedOptionIds = string.Empty;
        }
    }

    public class SaveSectionRequest
    {
        public int SectionId { get; set; }
        public List<SaveSectionAnswerRequest> Answers { get; set; }

        public SaveSectionRequest()
        {
            Answers = new List<SaveSectionAnswerRequest>();
        }
    }

    public class StartSurveyRequest
    {
        public int SurveyId { get; set; }
        public string UserId { get; set; }

        public StartSurveyRequest()
        {
            UserId = string.Empty;
        }
    }
}
