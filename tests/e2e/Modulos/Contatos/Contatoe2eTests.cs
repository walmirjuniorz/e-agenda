using Microsoft.Playwright;
using Tarefae2eTests.Compartilhado;

namespace Tarefae2eTests.Modulos.Contatos;

[TestClass]
public sealed class Contatoe2eTests : e2eTestsBase
{
    [TestMethod]
    public async Task Deve_Cadastrar_Contato_Corretamente()
    {
        // Arranjo
        await CriarUsuarioAsync();

        await page.GotoAsync($"{baseUrl}/Contato/Cadastrar");

        // Ação
        await page.GetByLabel("Nome").FillAsync("Junin Testes");
        await page.GetByLabel("E-mail").FillAsync("junin.testes@gmail.com");
        await page.GetByLabel("Telefone").FillAsync("(49) 99903-0102");

        await page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" }).ClickAsync();

        // Após redirecionamento do cadastro para listagem
        ILocator card = page.Locator(".card").Filter(new() { HasText = "Junin Testes" });

        // Asserção

        await Assertions.Expect(card).ToBeVisibleAsync();
        await Assertions.Expect(card.Locator(".card-title")).ToHaveTextAsync("Junin Testes");
        await Assertions.Expect(card.GetByText("junin.testes@gmail.com", new() { Exact = true })).ToBeVisibleAsync();
        await Assertions.Expect(card.GetByText("(49) 99903-0102", new() { Exact = true })).ToBeVisibleAsync();

    }
    [TestMethod]
    public async Task Deve_Editar_Contato_Corretamente()
    {
        // Arranjo
        await CriarUsuarioAsync();

        await page.GotoAsync($"{baseUrl}/Contato/Cadastrar");

        await page.GetByLabel("Nome").FillAsync("Junin Testes");
        await page.GetByLabel("E-mail").FillAsync("junin.testes@gmail.com");
        await page.GetByLabel("Telefone").FillAsync("(49) 99903-0102");

        await page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" }).ClickAsync();

        // Após redirecionamento do cadastro para listagem
        ILocator card = page.Locator(".card").Filter(new() { HasText = "Junin Testes" });

        await card.GetByRole(AriaRole.Link, new() { Name = "Editar", Exact = true }).ClickAsync();

        // Ação
        await page.GetByLabel("Nome").FillAsync("Jason e Lucia");
        await page.GetByLabel("E-mail").FillAsync("jason.lucia@gmail.com");
        await page.GetByLabel("Telefone").FillAsync("(49) 99909-9221");

        await page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" }).ClickAsync();

        ILocator cardEditado = page.Locator(".card").Filter(new() { HasText = "Jason e Lucia" });

        // Asserção
        await Assertions.Expect(cardEditado).ToBeVisibleAsync();
        await Assertions.Expect(cardEditado.Locator(".card-title")).ToHaveTextAsync("Jason e Lucia");
        await Assertions.Expect(cardEditado.GetByText("jason.lucia@gmail.com", new() { Exact = true })).ToBeVisibleAsync();
        await Assertions.Expect(cardEditado.GetByText("(49) 99909-9221", new() { Exact = true })).ToBeVisibleAsync();
        await Assertions.Expect(card).ToHaveCountAsync(0);

    }
    [TestMethod]
    public async Task Deve_Excluir_Contato_Corretamente()
    {
        // Arranjo
        await CriarUsuarioAsync();

        await page.GotoAsync($"{baseUrl}/Contato/Cadastrar");

        await page.GetByLabel("Nome").FillAsync("Junin Testes");
        await page.GetByLabel("E-mail").FillAsync("junin.testes@gmail.com");
        await page.GetByLabel("Telefone").FillAsync("(49) 99903-0102");

        await page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" }).ClickAsync();

        // Após redirecionamento do cadastro para listagem
        ILocator card = page.Locator(".card").Filter(new() { HasText = "Junin Testes" });

        await card.GetByRole(AriaRole.Link, new() { Name = "Excluir", Exact = true }).ClickAsync();

        // Ação
        await page.GetByRole(AriaRole.Button, new() { Name = "Confirmar", Exact = true }).ClickAsync();

        // Asserção
        await Assertions.Expect(card).ToHaveCountAsync(0);
        await Assertions.Expect(page.GetByRole(AriaRole.Alert))
            .ToHaveTextAsync("Nenhum contato cadastrado.");
    }
}
