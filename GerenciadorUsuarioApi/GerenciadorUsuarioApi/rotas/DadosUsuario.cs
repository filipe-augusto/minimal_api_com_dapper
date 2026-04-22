using GerenciadorUsuarioApi.servicos.interfaces;

namespace GerenciadorUsuarioApi.Rotas
{
public static class DadosUsuario
{
    public static void MapRotasDadosUsuario(this WebApplication app)
    {
        app.MapGet("/usuarios", async (IDadosUsuarios dadosUsuarios) =>
        {
            var resultado = await dadosUsuarios.ObterUsuarios();
            return TypedResults.Ok(resultado);
        });

        app.MapGet("/usuarios/{id}", async (int id, IDadosUsuarios dadosUsuarios) =>
        {
            try
            {
                var resultado = await dadosUsuarios.ObterUsuarioPorId(id);
                return Results.Ok(resultado);
            }
            catch (Exception ex)
            {
                return Results.NotFound(ex.Message);
            }
        });

        app.MapPost("/usuarios", async (Usuario usuario, IDadosUsuarios dadosUsuarios) =>
        {
            try
            {
                var resultado = await dadosUsuarios.CriarUsuario(usuario);
                return Results.Ok(resultado);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });

        app.MapPut("/usuarios/{id}", async (int id, Usuario usuario, IDadosUsuarios dadosUsuarios) =>
        {
            try
            {
                usuario.Id = id;
                var resultado = await dadosUsuarios.AtualizarUsuario(usuario);
                if (resultado)
                    return Results.Ok("Usuário atualizado com sucesso");
                else
                    return Results.BadRequest("Erro ao atualizar usuário");
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });

        app.MapDelete("/usuarios/{id}", async (int id, IDadosUsuarios dadosUsuarios) =>
        {
            try
            {
                var resultado = await dadosUsuarios.ExcluirUsuario(id);
                if (resultado)
                    return Results.Ok("Usuário excluído com sucesso");
                else
                    return Results.BadRequest("Erro ao excluir usuário");
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });
    }

}
}
