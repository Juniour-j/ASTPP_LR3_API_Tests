using ApiTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reqnroll;

namespace ApiTests.StepDefinitions
{
    
    [Binding]
    public class CommonStepDefinitions
    {
        private readonly ScenarioState _state;

        public CommonStepDefinitions(ScenarioState state)
        {
            _state = state;
        }

        [Then("the response status code is {int}")]
        public void ThenTheResponseStatusCodeIs(int expected)
        {
            var response = _state.RequireLastResponse();

            Assert.AreEqual(expected, response.StatusCode,
                "Очікувався код " + expected + ", отримано " + response.StatusCode +
                ". Відповідь: " + response.Describe());
        }

       
        [Then("the response status code is in the client error range")]
        public void ThenTheResponseStatusCodeIsInTheClientErrorRange()
        {
            var response = _state.RequireLastResponse();

            Assert.IsTrue(response.StatusCode >= 400 && response.StatusCode <= 499,
                "Очікувався код помилки клієнта з діапазону 400–499, отримано " +
                response.StatusCode + ". Відповідь: " + response.Describe());
        }

        [Then("the response is in JSON format")]
        public void ThenTheResponseIsInJsonFormat()
        {
            var response = _state.RequireLastResponse();
            var contentType = response.ContentType ?? string.Empty; // coalescing
            var bodyLength = response.Content == null ? 0 : response.Content.Length;

            Assert.IsTrue(contentType.ToLowerInvariant().Contains("json"),
                "Очікувався Content-Type із json, отримано \"" + contentType +
                "\"; розмір тіла " + bodyLength + " символів. Відповідь: " + response.Describe());
        }
    }
}
