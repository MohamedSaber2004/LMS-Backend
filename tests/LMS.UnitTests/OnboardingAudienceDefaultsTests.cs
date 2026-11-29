using LMS.Application.Features.Authentication.DTOs;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Xunit;

namespace LMS.UnitTests
{
    public class OnboardingAudienceDefaultsTests
    {
        [Fact]
        public void NewOnboardingQuestion_DefaultsToLearnerAudience()
        {
            var question = new OnboardingQuestion();

            Assert.Equal(OnboardingAudience.Learner, question.Audience);
        }

        [Fact]
        public void AuthResponseDto_Defaults_DoNotRequireOnboarding()
        {
            var response = new AuthResponseDto();

            Assert.False(response.RequiresOnboarding);
            Assert.True(response.OnboardingCompleted);
            Assert.Equal(0, response.OnboardingPendingQuestions);
        }
    }
}
