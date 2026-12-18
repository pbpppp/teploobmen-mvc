using System.Net;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Xunit;

namespace TeploobmenLib.Tests.Web;

public class WebAppTests : IClassFixture<TeploobmenWebFactory>
{
    private readonly TeploobmenWebFactory _factory;

    public WebAppTests(TeploobmenWebFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Index_FormatsDefaultsWithCommaAndRussianValidationMessages()
    {
        using var client = _factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/");
        request.Headers.AcceptLanguage.ParseAdd("en-US,en;q=0.9");

        var response = await client.SendAsync(request);
        var html = await response.Content.ReadAsStringAsync();
        var doc = Parse(html);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("2,3", ValueOf(doc, "#Input_D"));
        Assert.Equal("0,73", ValueOf(doc, "#Input_Wg"));
        Assert.Equal("1,08", ValueOf(doc, "#Input_Cg"));
        Assert.Equal("1,66", ValueOf(doc, "#Input_Gm"));
        Assert.Equal("1,49", ValueOf(doc, "#Input_Cm"));
        Assert.Contains("запятой или точкой", doc.Body?.TextContent ?? string.Empty);
        Assert.Contains("должно быть числом", AttributeOf(doc, "#Input_D", "data-val-number"));
        Assert.Equal("Поле обязательно для заполнения", AttributeOf(doc, "#Input_D", "data-val-required"));
        Assert.NotNull(doc.QuerySelector("script[src*='js/validation.js']"));
    }

    [Theory]
    [InlineData(",")]
    [InlineData(".")]
    public async Task Index_CalculatesVariant14_WithCommaOrDot(string separator)
    {
        using var client = _factory.CreateClient();
        var (response, doc) = await CalculateAsync(client, Variant14Fields(separator));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        AssertResult(doc);
    }

    [Fact]
    public async Task Index_CalculatesVariant14_WithMixedSeparators()
    {
        using var client = _factory.CreateClient();
        var fields = Variant14Fields(".");
        fields["Input.Wg"] = "0,73";
        fields["Input.Cg"] = "1.08";
        fields["Input.Gm"] = "1,66";
        fields["Input.Cm"] = "1.49";

        var (response, doc) = await CalculateAsync(client, fields);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        AssertResult(doc);
    }

    [Theory]
    [InlineData("Input.D", "abc", "Поле «Диаметр шахты D, м» должно быть числом.")]
    [InlineData("Input.D", "1,2,3", "Поле «Диаметр шахты D, м» должно быть числом.")]
    [InlineData("Input.D", "1.2.3", "Поле «Диаметр шахты D, м» должно быть числом.")]
    [InlineData("Input.D", "1e400", "Поле «Диаметр шахты D, м» должно быть числом.")]
    [InlineData("Input.D", "", "Поле «Диаметр шахты D, м» должно быть заполнено.")]
    [InlineData("Input.TMaterialIn", "", "Поле «Температура материала на входе t′, °C» должно быть заполнено.")]
    [InlineData("Input.D", "0", "Диаметр шахты должен быть от 0,1 до 50 м")]
    public async Task Index_InvalidValue_ReturnsRussianErrorWithoutResult(
        string fieldName,
        string value,
        string expectedError)
    {
        using var client = _factory.CreateClient();
        var fields = Variant14Fields(",");
        fields[fieldName] = value;

        var (response, doc) = await CalculateAsync(client, fields);
        var body = doc.Body?.TextContent ?? string.Empty;
        var error = doc.QuerySelector($"[data-valmsg-for='{fieldName}']")?.TextContent.Trim() ?? string.Empty;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(expectedError, error);
        Assert.Contains("Введите исходные данные и нажмите «Рассчитать»", body);
        Assert.DoesNotContain("Температурное поле слоя", body);
    }

    [Fact]
    public async Task Index_MissingField_IsRejected()
    {
        using var client = _factory.CreateClient();
        var fields = Variant14Fields(",");
        fields.Remove("Input.D");

        var (_, doc) = await CalculateAsync(client, fields);

        var error = doc.QuerySelector("[data-valmsg-for='Input.D']")?.TextContent.Trim();
        Assert.Equal("Поле «Диаметр шахты D, м» должно быть заполнено.", error);
        Assert.DoesNotContain("Температурное поле слоя", doc.Body?.TextContent ?? string.Empty);
    }

    [Fact]
    public async Task SaveWithCommaValues_PersistsVariantAndOpensIt()
    {
        using var client = _factory.CreateClient();
        var name = UniqueName("Вариант с запятой");

        var (_, resultDoc) = await CalculateAsync(client, Variant14Fields(","));
        AssertResult(resultDoc);

        var saveToken = TokenOf(resultDoc, "input[name='__RequestVerificationToken']");
        var fields = Variant14Fields(",");
        fields["name"] = name;
        fields["__RequestVerificationToken"] = saveToken;

        var saveResponse = await client.PostAsync("/Home/Save", new FormUrlEncodedContent(fields));
        var listHtml = await saveResponse.Content.ReadAsStringAsync();
        var listDoc = Parse(listHtml);

        Assert.Equal(HttpStatusCode.OK, saveResponse.StatusCode);
        Assert.Contains(name, listDoc.Body?.TextContent ?? string.Empty);
        Assert.Contains("Расчет «" + name + "» сохранен.", listDoc.Body?.TextContent ?? string.Empty);

        var row = RowWithText(listDoc, name);
        var openLink = row.QuerySelector("a[href*='/Home/Index/']")?.GetAttribute("href");
        Assert.False(string.IsNullOrWhiteSpace(openLink));

        var opened = await GetPageAsync(client, openLink!);
        Assert.Contains("Загружен: " + name, opened.Body?.TextContent ?? string.Empty);
        AssertResult(opened);
        Assert.Equal("2,3", ValueOf(opened, "#Input_D"));
    }

    [Fact]
    public async Task SaveWithDotValues_AcceptsDotSeparator()
    {
        using var client = _factory.CreateClient();
        var name = UniqueName("Вариант с точкой");
        var index = await GetPageAsync(client, "/");
        var fields = Variant14Fields(".");
        fields["name"] = name;
        fields["__RequestVerificationToken"] = TokenOf(index, "input[name='__RequestVerificationToken']");

        var response = await client.PostAsync("/Home/Save", new FormUrlEncodedContent(fields));
        var doc = Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(name, doc.Body?.TextContent ?? string.Empty);
        Assert.Contains("696,9", doc.Body?.TextContent ?? string.Empty);
    }

    [Fact]
    public async Task SaveWithoutName_ShowsErrorAndDoesNotPersist()
    {
        using var client = _factory.CreateClient();
        var index = await GetPageAsync(client, "/");
        var fields = Variant14Fields(",");
        fields["name"] = "   ";
        fields["__RequestVerificationToken"] = TokenOf(index, "input[name='__RequestVerificationToken']");

        var response = await client.PostAsync("/Home/Save", new FormUrlEncodedContent(fields));
        var doc = Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Введите название варианта.", doc.Body?.TextContent ?? string.Empty);
        Assert.NotNull(doc.QuerySelector("#calcForm"));
    }

    [Fact]
    public async Task RemoveSavedVariant_DeletesItFromList()
    {
        using var client = _factory.CreateClient();
        var name = UniqueName("Удаляемый вариант");
        await SaveVariantAsync(client, name, Variant14Fields(","));

        var list = await GetPageAsync(client, "/Home/List");
        var row = RowWithText(list, name);
        var href = row.QuerySelector("a[href*='/Home/Index/']")?.GetAttribute("href");
        var id = Regex.Match(href ?? string.Empty, @"/(\d+)$").Groups[1].Value;
        Assert.False(string.IsNullOrWhiteSpace(id));

        var fields = new Dictionary<string, string>
        {
            ["id"] = id,
            ["__RequestVerificationToken"] = TokenOf(list, "input[name='__RequestVerificationToken']")
        };

        var response = await client.PostAsync("/Home/Remove", new FormUrlEncodedContent(fields));
        var after = Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.DoesNotContain(name, after.Body?.TextContent ?? string.Empty);
        Assert.Contains("Вариант удален.", after.Body?.TextContent ?? string.Empty);
    }

    [Fact]
    public async Task RegisterLoginLogout_Works()
    {
        using var client = _factory.CreateClient();
        var email = $"student-{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";

        await RegisterAndLoginAsync(client, email, password);
        var list = await GetPageAsync(client, "/Home/List");
        Assert.Contains(email, list.Body?.TextContent ?? string.Empty);

        var logoutFields = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = TokenOf(list, "form[action='/Login/Logout'] input[name='__RequestVerificationToken']")
        };
        var logoutResponse = await client.PostAsync("/Login/Logout", new FormUrlEncodedContent(logoutFields));
        var loginPage = Parse(await logoutResponse.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, logoutResponse.StatusCode);
        Assert.Contains("Войти", loginPage.Body?.TextContent ?? string.Empty);
        Assert.Contains("Вход", loginPage.Body?.TextContent ?? string.Empty);
    }

    [Fact]
    public async Task UserVariants_AreNotVisibleOrRemovableForOtherUsers()
    {
        using var clientA = _factory.CreateClient();
        var emailA = $"owner-{Guid.NewGuid():N}@example.com";
        const string password = "Test123!";
        await RegisterAndLoginAsync(clientA, emailA, password);

        var name = UniqueName("Личный вариант");
        await SaveVariantAsync(clientA, name, Variant14Fields("."));
        var listA = await GetPageAsync(clientA, "/Home/List");
        var row = RowWithText(listA, name);
        var href = row.QuerySelector("a[href*='/Home/Index/']")?.GetAttribute("href");
        var id = Regex.Match(href ?? string.Empty, @"/(\d+)$").Groups[1].Value;
        Assert.False(string.IsNullOrWhiteSpace(id));

        using var guest = _factory.CreateClient();
        var guestList = await GetPageAsync(guest, "/Home/List");
        Assert.DoesNotContain(name, guestList.Body?.TextContent ?? string.Empty);
        var guestOpen = await GetPageAsync(guest, $"/Home/Index/{id}");
        Assert.DoesNotContain(name, guestOpen.Body?.TextContent ?? string.Empty);
        Assert.Contains("Введите исходные данные и нажмите «Рассчитать»", guestOpen.Body?.TextContent ?? string.Empty);

        using var clientB = _factory.CreateClient();
        var emailB = $"other-{Guid.NewGuid():N}@example.com";
        await RegisterAndLoginAsync(clientB, emailB, password);
        var listB = await GetPageAsync(clientB, "/Home/List");
        Assert.DoesNotContain(name, listB.Body?.TextContent ?? string.Empty);

        var removeFields = new Dictionary<string, string>
        {
            ["id"] = id,
            ["__RequestVerificationToken"] = TokenOf(listB, "input[name='__RequestVerificationToken']")
        };
        await clientB.PostAsync("/Home/Remove", new FormUrlEncodedContent(removeFields));

        var listAAgain = await GetPageAsync(clientA, "/Home/List");
        Assert.Contains(name, listAAgain.Body?.TextContent ?? string.Empty);
    }

    private static Dictionary<string, string> Variant14Fields(string separator)
    {
        string N(string value) => value.Replace('.', separator[0]);

        return new Dictionary<string, string>
        {
            ["Input.H0"] = "4",
            ["Input.D"] = N("2.3"),
            ["Input.TMaterialIn"] = "10",
            ["Input.Gm"] = N("1.66"),
            ["Input.Cm"] = N("1.49"),
            ["Input.TGasIn"] = "700",
            ["Input.Wg"] = N("0.73"),
            ["Input.Cg"] = N("1.08"),
            ["Input.AlphaV"] = "2430"
        };
    }

    private static async Task<(HttpResponseMessage Response, IDocument Doc)> CalculateAsync(
        HttpClient client,
        Dictionary<string, string> fields)
    {
        var index = await GetPageAsync(client, "/");
        fields["__RequestVerificationToken"] = TokenOf(index, "input[name='__RequestVerificationToken']");
        var response = await client.PostAsync("/", new FormUrlEncodedContent(fields));
        var html = await response.Content.ReadAsStringAsync();
        return (response, Parse(html));
    }

    private static async Task SaveVariantAsync(
        HttpClient client,
        string name,
        Dictionary<string, string> fields)
    {
        var page = await GetPageAsync(client, "/");
        fields["name"] = name;
        fields["__RequestVerificationToken"] = TokenOf(page, "input[name='__RequestVerificationToken']");
        var response = await client.PostAsync("/Home/Save", new FormUrlEncodedContent(fields));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static async Task RegisterAndLoginAsync(HttpClient client, string email, string password)
    {
        var registerPage = await GetPageAsync(client, "/Login/Register");
        var registerFields = new Dictionary<string, string>
        {
            ["Email"] = email,
            ["Password"] = password,
            ["__RequestVerificationToken"] = TokenOf(registerPage, "input[name='__RequestVerificationToken']")
        };
        var registerResponse = await client.PostAsync("/Login/Register", new FormUrlEncodedContent(registerFields));
        var loginPage = Parse(await registerResponse.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

        var loginFields = new Dictionary<string, string>
        {
            ["Email"] = email,
            ["Password"] = password,
            ["__RequestVerificationToken"] = TokenOf(loginPage, "input[name='__RequestVerificationToken']")
        };
        var loginResponse = await client.PostAsync("/Login", new FormUrlEncodedContent(loginFields));
        var listPage = Parse(await loginResponse.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        Assert.Contains(email, listPage.Body?.TextContent ?? string.Empty);
    }

    private static async Task<IDocument> GetPageAsync(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return Parse(await response.Content.ReadAsStringAsync());
    }

    private static IDocument Parse(string html) => new HtmlParser().ParseDocument(html);

    private static string ValueOf(IDocument doc, string selector) =>
        doc.QuerySelector(selector)?.GetAttribute("value") ?? string.Empty;

    private static string AttributeOf(IDocument doc, string selector, string attribute) =>
        doc.QuerySelector(selector)?.GetAttribute(attribute) ?? string.Empty;

    private static string TokenOf(IDocument doc, string selector)
    {
        var token = doc.QuerySelector(selector)?.GetAttribute("value");
        Assert.False(string.IsNullOrWhiteSpace(token));
        return token!;
    }

    private static IElement RowWithText(IDocument doc, string text) =>
        doc.QuerySelectorAll("tr").First(row => (row.TextContent ?? string.Empty).Contains(text));

    private static string UniqueName(string prefix) => $"{prefix} {Guid.NewGuid():N}";

    private static void AssertResult(IDocument doc)
    {
        Assert.Null(doc.QuerySelector(".validation-summary-errors"));
        Assert.Empty(doc.QuerySelectorAll(".field-validation-error"));
        var text = doc.Body?.TextContent ?? string.Empty;
        Assert.Contains("Температурное поле слоя", text);
        Assert.Contains("696,9", text);
        Assert.Contains("181,4", text);
        Assert.Contains("1699", text);
    }
}
