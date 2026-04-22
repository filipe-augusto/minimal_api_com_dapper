using System.Data;
using GerenciadorUsuarioApi.servicos.interfaces;
using Dapper;

namespace GerenciadorUsuarioApi.servicos
{
    public class DadosUsuarios(IDbConnection conexao)  : IDadosUsuarios
    {
        public async Task<bool> AtualizarUsuario(Usuario usuario)
        {
        var query = "UPDATE apidb.usuarios SET nomeusuario = @NomeUsuario, perfilId = @PerfilId WHERE usuarioid = @usuarioId";
        var linhasAfetadas = await conexao.ExecuteAsync(query, new { usuario.NomeUsuario, usuario.PerfilId, usuario.Id });
        return linhasAfetadas > 0;
        }

        public async Task<Usuario> CriarUsuario(Usuario usuario)
        {
        var query = "INSERT INTO apidb.usuarios (nomeusuario, hashsenha, perfilid) VALUES (@nomeusuario, @hashsenha, @perfilid) RETURNING *";
        var resultado = await conexao.QueryFirstOrDefaultAsync<Usuario>(query, usuario);
        return resultado ?? throw new Exception("Erro ao adicionar usuário");
        }

        public async Task<bool> ExcluirUsuario(int id)
        {
        var query = "DELETE FROM apidb.usuarios WHERE usuarioid = @usuarioId";
        var resultado = await conexao.ExecuteAsync(query, new { id });
        return resultado > 0;
        }

        public async Task<Usuario> ObterUsuarioPorId(int id)
        {
        var query = "SELECT * FROM apidb.usuarios WHERE usuarioid = @usuarioId";
        return await conexao.QueryFirstOrDefaultAsync<Usuario>(query, new { id }) ?? 
        throw new Exception("Usuário não encontrado");
        }

        public async Task<IEnumerable<Usuario>> ObterUsuarios()
        {
        var query = "SELECT * FROM apidb.usuarios";
        var resultado = await conexao.QueryAsync<Usuario>(query);
        return resultado.ToList();
        }
    }
}