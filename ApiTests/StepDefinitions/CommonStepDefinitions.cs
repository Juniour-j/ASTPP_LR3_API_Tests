using ApiTests.Support;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reqnroll;

namespace ApiTests.StepDefinitions
{
    /// <summary>
    /// Кроки, спільні для обох завдань: перевірки самої відповіді HTTP.
    ///
    /// Вони працюють лише з полями останньої відповіді й нічого не знають
    /// ні про бронювання, ні про книги. Тому один і той самий крок
    /// «the response status code is 200» використовують сценарії обох
    /// файлів, і правило перевірки описане в проєкті один раз.
    /// </summary>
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

        /// <summary>
        /// Перевірка «відхилено з вини клієнта».
        ///
        /// Використовується там, де вимога каже лише «некоректні дані мають
        /// бути відхилені», а конкретного коду документація не обіцяє. Клас
        /// 4xx означає саме це. Такий крок не вимагає від сервісу більше,
        /// ніж вимагає вимога, і тому не впаде, якщо сервіс колись замінить
        /// 422 на 400.
        /// </summary>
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
            var contentType = response.ContentType ?? string.Empty;
            var bodyLength = response.Content == null ? 0 : response.Content.Length;

            Assert.IsTrue(contentType.ToLowerInvariant().Contains("json"),
                "Очікувався Content-Type із json, отримано \"" + contentType +
                "\"; розмір тіла " + bodyLength + " символів. Відповідь: " + response.Describe());
        }
    }
}
